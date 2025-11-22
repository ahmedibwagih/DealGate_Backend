
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Core.Entities;
using Core.Repositories.Base;
using Core.Repositories;
using Infrastructure.Repositories;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.CodeAnalysis;
using System.Text.RegularExpressions;




public static class Generator
{


    public static string MAin = @"D:\DealGate_BackEnd/";
    public static string entitiesPath = MAin + @"Core\Entities";
    public static string GetRepositoriesStr(string beforeText,string middle,string afterText,bool flg)
    {
        string result ="";
        foreach (var file in Directory.GetFiles(entitiesPath, "*.cs"))
        {
            var className = Path.GetFileNameWithoutExtension(file);
            string className2 = className;
            if (flg)
                className2 = className2.Substring(0, 1).ToLower() + className2.Substring(1);
            if (middle != "")
            result +=@"
"+ beforeText + className + middle + className2 + afterText + @"
";
            else
                result += @"
" + beforeText + className2 +  afterText + @"
";

        }

        return result;
    }
    public static void GenerateRepositories()
    {
        
        string outputPath = MAin + @"Infrastructure\Repositories";
        string IoutputPath = MAin + @"Core\Repositories";

        foreach (var file in Directory.GetFiles(entitiesPath, "*.cs"))
        {
            var className = Path.GetFileNameWithoutExtension(file);

            if (!File.Exists(outputPath+$"\\{className}Repository.cs"))
                File.WriteAllText(
                Path.Combine(outputPath, $"{className}Repository.cs"),
                $@"
using Core.Entities;
using Core.Repositories;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System;
using System.Threading.Tasks;
using System.Linq;
using System.Linq.Dynamic.Core;
using Core.DTOs;
namespace Infrastructure.Repositories
{{
    public class {className}Repository : BaseRepository<{className}>, I{className}Repository
    {{
        public {className}Repository(DBContext context) : base(context)
        {{

        }}
    }}
}}");

            if (!File.Exists(IoutputPath+ $"\\I{className}Repository.cs"))
                File.WriteAllText(
                Path.Combine(IoutputPath, $"I{className}Repository.cs"),
                $@"
using Core.Entities;
using Core.Repositories.Base;
namespace Core.Repositories
                    {{
public interface I{className}Repository : IRepository<{className}>
{{
}}
                    }}");
        }
    }

    public static void GenerateServices()
    {

        string outputPath = MAin + @"Application\Services\AutoService";
        string IoutputPath = MAin + @"Application.Core\Services\AutoIService";

        foreach (var file in Directory.GetFiles(entitiesPath, "*.cs"))
        {
            var className = Path.GetFileNameWithoutExtension(file);

            if (!File.Exists(outputPath + $"\\{className}Service.cs"))
                File.WriteAllText(
                Path.Combine(outputPath, $"{className}Service.cs"),
                $@"
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.IO;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using Application.Core.DTOs;
using Application.Core.DTOs.Sec;
//using Application.Core.Services.LookUps;
using Application.Mapper;
using Core;
using Core.DTOs;
using Core.Entities;
using Core.Other;
using Core.UnitOfWork;
using Microsoft.AspNetCore.Http;
using Microsoft.IdentityModel.Tokens;
using Application.Core.Services;


namespace Application.Services
{{
    public class {className}Service : BaseService<{className}, {className}Dto, {className}Dto, {className}Dto, {className}Dto>, I{className}Service
    {{

       
        private readonly AppSettings AppSettings;
        private readonly IUnitOfWork UnitOfWork;
        public {className}Service(IUnitOfWork unitOfWork, AppSettings appSettings, IHttpContextAccessor _httpContextAccessor) : base(unitOfWork, _httpContextAccessor)
        {{
            this.AppSettings = appSettings;
            this.UnitOfWork = unitOfWork;
           
        }}
}}
}}");

            if (!File.Exists(IoutputPath + $"\\I{className}Service.cs"))
                File.WriteAllText(
                Path.Combine(IoutputPath, $"I{className}Service.cs"),
                $@"
using Application.Core.DTOs;
using Application.Core.DTOs.Sec;
using Core.DTOs;
using Core.Entities;

namespace Application.Core.Services
{{
    public interface I{className}Service : IService<{className}, {className}Dto, {className}Dto, {className}Dto, {className}Dto>
    {{
    }}
}}");
        }
    }



    public static void GenerateDtos(string DtoAddName)
    {

            string sourceFolder = MAin + @"Core\Entities";
            string destinationFolder = MAin + @"Application.Core\DTOs\AutoDto";

            // Ensure destination folder exists
            if (!Directory.Exists(destinationFolder))
                Directory.CreateDirectory(destinationFolder);

            foreach (string filePath in Directory.GetFiles(sourceFolder, "*.cs"))
            {
                string originalFileName = Path.GetFileNameWithoutExtension(filePath);   // e.g. Customer
                string newClassName = originalFileName + DtoAddName;                         // Change rule here
                string newFilePath = Path.Combine(destinationFolder, newClassName + ".cs");

            if (File.Exists(newFilePath))
                continue;
                // Read file content
                string content = File.ReadAllText(filePath);

                // Replace class name using regex
                content = "using Core.DTOs;\r\n   "  +Regex.Replace(
                    content,
                    $@"\bclass\s+{originalFileName}\b",
                    $@"class {newClassName} : EntityDto"
                );

            content = Regex.Replace(
                  content,
                  $@"Core.Entities",
                  $"Application.Core.DTOs"
              );

            content = Regex.Replace(
        content,
        $@"public long Id {{ get; set; }}",
        $""
    );
            // Save file with new name and updated content
            File.WriteAllText(newFilePath, content);

                Console.WriteLine($"Created: {newClassName}.cs with updated class name.");
            }

            Console.WriteLine("Done!");
        



    }

    public static void RegenerateUnitoFWork()
    {
        string mainfilePath = MAin + @"Infrastructure\\UnitOfWork\\UnitOfWork.cs";
        FileInfo f = new FileInfo(mainfilePath);
        f.CopyTo("temp_uow",true);

        string filePath = "temp_uow";
        string startMarker = "//##StartRepo##//"; string endMarker = "//##EndRepo##//"; 
        string newText = GetRepositoriesStr("public I", "Repository ", " { get; }",false);
        RegenerateFile(filePath,  startMarker,  endMarker,  newText);

         startMarker = "//##StartParams##//";  endMarker = "//##EndParams##//";
         newText = GetRepositoriesStr(", I", "Repository  ", " ",true);
        RegenerateFile(filePath, startMarker, endMarker, newText);

        startMarker = "//##StartAssingn##//"; endMarker = "//##EndAssingn##//";
        newText = GetRepositoriesStr(" ", " =   ", " ;", true);
        RegenerateFile(filePath, startMarker, endMarker, newText);

        


        //For interface
        string IfilePath = MAin + @"Core\\UnitOfWork\\IUnitOfWork.cs";
        string IstartMarker = "//##StartRepo##//"; string IendMarker = "//##EndRepo##//";
        string InewText = GetRepositoriesStr("I", "Repository ", " { get; }", false);
        RegenerateFile(IfilePath, IstartMarker, IendMarker, InewText);

        //For DependencyInjection
        string DfilePath = MAin + @"Infrastructure\\DependencyInjection.cs";
        string DstartMarker = "//##StartRepo##//"; string DendMarker = "//##EndRepo##//";
        string DnewText = GetRepositoriesStr("services.AddScoped(typeof(I", "Repository), typeof(", "Repository));", false);
        RegenerateFile(DfilePath, DstartMarker, DendMarker, DnewText);

        //unitofwork
        File.WriteAllText(mainfilePath, File.ReadAllText(filePath));

    }


    public static void GenerateMapping()
    {
        string filePath =MAin + @"Application\Mapper\MappingProfile.cs";
        string startMarker = "//##StartMapping##//"; string endMarker = "//##EndMapping##//";
        string newText = GetRepositoriesStr("CreateMap<", "Dto,  ", " >();", false);
        RegenerateFile(filePath, startMarker, endMarker, newText);

    }

    public static void RegenerateFile(string filePath, string startMarker, string endMarker, string newText)
    {
        try
        {
            // Read the entire file content
            string content = File.ReadAllText(filePath);

            // Find the positions of start and end markers
            int startIndex = content.IndexOf(startMarker);
            int endIndex = content.IndexOf(endMarker);

            if (startIndex == -1)
            {
                Console.WriteLine("Start marker not found!");
                return;
            }

            if (endIndex == -1)
            {
                Console.WriteLine("End marker not found!");
                return;
            }

            if (endIndex <= startIndex)
            {
                Console.WriteLine("End marker appears before start marker!");
                return;
            }

            // Calculate the position to start deletion (after start marker)
            int deleteStartIndex = startIndex + startMarker.Length;

            // Delete content between markers and insert new text
            string newContent = content.Remove(deleteStartIndex, endIndex - deleteStartIndex);
            newContent = newContent.Insert(deleteStartIndex, newText);

            // Write back to file
            File.WriteAllText(filePath, newContent);

            Console.WriteLine("Text between markers replaced successfully!");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }



}












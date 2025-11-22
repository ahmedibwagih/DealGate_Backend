//using System;
//using System.Collections.Generic;
//using System.Data;
//using System.Globalization;
//using System.IdentityModel.Tokens.Jwt;
//using System.IO;
//using System.Linq;
//using System.Security.Claims;
//using System.Security.Cryptography;
//using System.Text;
//using System.Threading.Tasks;
//using System.Web;
//using Application.Core.DTOs;
//using Application.Core.DTOs.Sec;
////using Application.Core.Services.LookUps;
//using Application.Mapper;
//using Core;
//using Core.DTOs;
//using Core.Entities;
//using Core.Other;
//using Core.UnitOfWork;
//using Microsoft.AspNetCore.Http;
//using Microsoft.IdentityModel.Tokens;


//namespace Application.Services.LookUps
//{
//    public class SecurityService : BaseService<WfUsers, SecUserDto, SecUserCreateDto, SecUserDto, SecUserDto>, ISecurityService
//    {

       
//        private readonly AppSettings AppSettings;
//        private readonly IUnitOfWork UnitOfWork;
//        public SecurityService(IUnitOfWork unitOfWork, AppSettings appSettings, IHttpContextAccessor _httpContextAccessor) : base(unitOfWork, _httpContextAccessor)
//        {
//            this.AppSettings = appSettings;
//            this.UnitOfWork = unitOfWork;
           
//        }

//        //public override async Task<ExBankDto> GetById(long id)
//        //{
//        //    var response = await base.GetById(id);
//        //    return response;
//        //}

//        //User Creation validation
//        protected async  Task<bool> ValidUser(WfUsers entity, SecUserCreateDto dto)
//        {
//            if ((await UnitOfWork.WfUsers.GetAsync("UserCode == \"" + dto.UserCode + "\"")).ToList().Count() > 0)
//                throw new ExchangeException(" the User Code exists ");

//            if ((await UnitOfWork.WfUsers.GetAsync("LoginName == \"" + dto.LoginName + "\"")).ToList().Count() > 0)
//                throw new ExchangeException(" the Login Name  exists ");



//            if ((await UnitOfWork.WfUsers.GetAsync("UserId == \"" + entity.UserId + "\"")).ToList().Count() > 0)
//                throw new ExchangeException(" the User Id  exists ");


//            return true;
//        }

//        protected async Task<string> GetUserId(string LoginName)
//        {

//            try
//            {
//                var user = (await UnitOfWork.WfUsers.GetAsync("LoginName == \"" + ExchangeEncrypt.Encryp( LoginName )+ "\"")).FirstOrDefault();
//                return user.UserId.ToString();
//            }
//            catch (System.Exception ex)
//            {

//                throw new ExchangeException(ex.Message);
//            }


//        }


//        public async Task<bool> SetSeeNotifcation(int userid)
//        {
//            var user = (await UnitOfWork.WfUsers.GetByIdAsync(userid));
//           // user.LastNotifcationDate = DateTime.Now;
//           await this.UnitOfWork.CompleteAsync();
//            return true;
//        }


//        public async Task<ExchangeResponse<SecUserDto>> GetUserData(int userid)
//        {

//            try
//            {
//                var user = (await UnitOfWork.WfUsers.GetByIdAsync(userid));
//                var userDto = Mapper.MapperObject.Mapper.Map<SecUserDto>(user);
              

              
//                return new ExchangeResponse<SecUserDto> { Status = ResponseEnum.Ok, Result = userDto };
//            }
//            catch (System.Exception ex)
//            {

//                throw new ExchangeException(ex.Message);
//            }


//        }

//        public  async Task<ExchangeResponse<SecUserDto>> CreateNewUser(SecUserCreateDto input,int userid)
//        {


//            try
//            {
              

               

//                input.Password = HttpUtility.UrlEncode(input.Password);
//                var entity = Mapper.MapperObject.Mapper.Map<WfUsers>(input);

//                //var seq = (await UnitOfWork.WfUsers.GetAllAsync());//
//                //if (seq.Count > 0)
//                //    entity.UserId = seq.Max(a => a.UserId) + 1;
//                //else
//                //    entity.UserId = 1;

//                //if (entity.BranchId == 0)
//                //    entity.BranchId = null;
//                entity.Enabled = true;

//                UnitOfWork.BeginTran();

//                var newEntity = await Repository.AddAsync(entity);

//                await UnitOfWork.CompleteAsync();

//                await OnCreated(newEntity, input);

           
                       

//                await UnitOfWork.CompleteAsync();
//                UnitOfWork.CommitTran();

//                var response = Mapper.MapperObject.Mapper.Map<SecUserDto>(newEntity);
//                return new ExchangeResponse<SecUserDto> { Status = ResponseEnum.Ok, Result = response }; 
//            }
//            catch (System.Exception ex)
//            {

//                throw new ExchangeException("User login exsits before");
//            }
//        }


//        public  async Task<PagingResultDto<SecUserDto>> GetUserAllPaging(PagingInputDto pagingInputDto)
//        {
//            pagingInputDto.PageSize = 1000;
//            var result = await UnitOfWork.WfUsers.GetAllPagingAsync(pagingInputDto);
//            var list = Mapper.MapperObject.Mapper.Map<IList<SecUserDto>>(result.Item1);
//            list = list.Where(a => a.Enabled == true).ToList();
//            if (pagingInputDto.Filter != null)
//            {
//                pagingInputDto.Filter = pagingInputDto.Filter.Trim();
//                list = list.Where(a => (a.UserId.ToString().Contains(pagingInputDto.Filter) 
//                || a.PermissionTypeName.Contains(pagingInputDto.Filter)
//                || a.UserCode.Contains(pagingInputDto.Filter)
//                || a.UserNameAr.Contains(pagingInputDto.Filter)
//                || a.UserNameEn.Contains(pagingInputDto.Filter))
//                ).ToList();
//            }
//            var response = new PagingResultDto<SecUserDto>
//            {
//                Result = list,
//                Total = 1
//            };

//            return response;
//        }

//        //string plaintext = item["CustId"].ToString() + "|" + item["AppId"].ToString() + "|" + item["From"].ToString() + "|" + item["To"].ToString() + "|" + item["MaxUsers"].ToString() + "|" + item["MaxAccountingentries"].ToString();
//        //item["ActivationKey"] = Encrypt(plaintext, "!@#$%^&*()");
//        public async Task<ExchangeResponse<string>> GenerateJwtTokenAsync(SecUserLoginDto input)
//        {
//            string[] WorkSheetData= new string[0] ;
//            string[] MacAddressesData = new string[0];
//            DataTable Dt_WorkSheetData = new DataTable();
//            Dt_WorkSheetData.Namespace = "WorkSheetData";
//            Dt_WorkSheetData.TableName = "WorkSheetData";
//            Dt_WorkSheetData.Columns.Add("day");
//            Dt_WorkSheetData.Columns.Add("from");
//            Dt_WorkSheetData.Columns.Add("to");
//            Dt_WorkSheetData.Columns.Add("isoff");
    

      

            

//            string cond = "LoginName == \"" + ExchangeEncrypt.Encryp(input.LoginName) + "\"" + " && Password == \"" + ExchangeEncrypt.Encryp(input.Password) + "\"";
//            if ((await UnitOfWork.WfUsers.GetAsync(cond)).Where(a=>a.Enabled == true).ToList().Count() <= 0)
//            {
//                input.Password = HttpUtility.UrlDecode(input.Password);
//                cond = "LoginName == \"" + ExchangeEncrypt.Encryp(input.LoginName) + "\"" + " && Password == \"" + ExchangeEncrypt.Encryp(input.Password) + "\"";
//                if ((await UnitOfWork.WfUsers.GetAsync(cond)).ToList().Where(a => a.Enabled == true).Count() <= 0)
//                    return new ExchangeResponse<string> { Status = ResponseEnum.Fail, Notes = "invalid user name and password" };
//            }
            

//            string secretKey = "P@$$w0rdP@$$w0rdP@$$w0rdP@$$w0rd";
//            string issuer = "Exchange";
//            string audience = "Exchange";

//            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
//            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

//            var claims = new[]
//            {
//             new Claim("LoginName", input.LoginName.ToString()),
//              new Claim("UserId",(await GetUserId( input.LoginName.ToString()))),
//             new Claim(JwtRegisteredClaimNames.Aud, audience)
//            };

//            var token = new JwtSecurityToken(
//                issuer: issuer,
//                audience: audience,
//                claims: claims,
//                expires: DateTime.UtcNow.AddHours(1),
//                signingCredentials: credentials
//            );


//             return new ExchangeResponse<string> { Status = ResponseEnum.Ok, Result =new JwtSecurityTokenHandler().WriteToken(token)  }; 
//        }





//        public virtual async Task<ExchangeResponse<string>> UpdateImageProfile(int currentUserId, string imagePath)
//        {
//            try
//            {
              
//                string cond =  " UserID == " + currentUserId.ToString();
//                if ((await UnitOfWork.WfUsers.GetAsync(cond)).ToList().Count() <= 0)
//                    return new ExchangeResponse<string> { Status = ResponseEnum.Fail, Result = "invalid user id and password" };// ;

//                var user = (await UnitOfWork.WfUsers.GetByIdAsync(currentUserId));
//                user.ImagePath = imagePath;
//                return new ExchangeResponse<string> { Status = ResponseEnum.Ok, Result = (await UnitOfWork.CompleteAsync()).ToString() };
//            }
//            catch (System.Exception ex)
//            {

//                throw new ExchangeException(ex.Message);
//            }
//        }
//        public async Task<ExchangeResponse<List<SecUserDto>>> GetUsers()
//        {
//            //List<ExBranchDto>
//            try
//            {
//                var users = (await UnitOfWork.WfUsers.GetAllAsync()).ToList();
//                var usersDto = Mapper.MapperObject.Mapper.Map<List<SecUserDto>>(users);
//                return new ExchangeResponse<List<SecUserDto>> { Status = ResponseEnum.Ok, Result = usersDto };
//            }
//            catch (System.Exception ex)
//            {

//                throw new ExchangeException(ex.Message);
//            }

//        }


//        public async Task<ExchangeResponse<List<SecUserDto>>> GetUsersForWorkFlow(int RequestTypeId)
//        {
//            //List<ExBranchDto>
//            try
//            {
//                var users = (await UnitOfWork.WfUsers.GetAllAsync()).ToList();
//                var usersDto = Mapper.MapperObject.Mapper.Map<List<SecUserDto>>(users);
//                if (RequestTypeId == 5 || RequestTypeId == 6)
//                {
//                    usersDto.Add(new SecUserDto() { UserNameAr = "مسئول الخزينه من", UserNameEn = "", UserId = 9999990 });
//                    usersDto.Add(new SecUserDto() { UserNameAr = "مسئول الخزينه الي", UserNameEn = "", UserId = 9999991 });
//                    usersDto.Add(new SecUserDto() { UserNameAr = "مدير الفرع من", UserNameEn = "", UserId = 9999992 });
//                    usersDto.Add(new SecUserDto() { UserNameAr = "مدير الفرع الي", UserNameEn = "", UserId = 9999993 });
//                }
//                return new ExchangeResponse<List<SecUserDto>> { Status = ResponseEnum.Ok, Result = usersDto };
//            }
//            catch (System.Exception ex)
//            {

//                throw new ExchangeException(ex.Message);
//            }

//        }


//        public async Task<ExchangeResponse<string>> ChangePassword(int userid,string oldPassword,string newPassword)
//        {
//            try
//            {
//                oldPassword = HttpUtility.UrlEncode(oldPassword);
//                newPassword = HttpUtility.UrlEncode(newPassword);
//                string cond = "Password == \"" + ExchangeEncrypt.Encryp(oldPassword) + "\"" + " && UserID == " + userid.ToString();
//                if ((await UnitOfWork.WfUsers.GetAsync(cond)).ToList().Count() <= 0)
//                    return new ExchangeResponse<string> { Status = ResponseEnum.Fail, Result = "invalid user id and password" } ;// ;

//                var user = (await UnitOfWork.WfUsers.GetByIdAsync(userid));
//                user.Password = ExchangeEncrypt.Encryp(newPassword);
//                return   new ExchangeResponse<string> { Status = ResponseEnum.Ok, Result = (await UnitOfWork.CompleteAsync()).ToString() }; 
//            }
//            catch (System.Exception ex)
//            {

//                throw new ExchangeException(ex.Message);
//            }
//        }


//        public static string Decrypt(string encryptedText, string password)
//        {
//            byte[] cipherTextWithSalt = Convert.FromBase64String(encryptedText);

//            using (Aes aes = Aes.Create())
//            {
//                // Extract the salt (first 16 bytes)
//                byte[] salt = new byte[16];
//                Array.Copy(cipherTextWithSalt, 0, salt, 0, salt.Length);

//                // Derive key and IV from the password
//                using (var keyDerivationFunction = new Rfc2898DeriveBytes(password, salt, 100000, HashAlgorithmName.SHA256))
//                {
//                    aes.Key = keyDerivationFunction.GetBytes(32); // AES-256 key
//                    aes.IV = keyDerivationFunction.GetBytes(16);  // AES IV
//                }

//                aes.Mode = CipherMode.CBC;
//                aes.Padding = PaddingMode.PKCS7;

//                using (var ms = new MemoryStream())
//                {
//                    // Write only the ciphertext (excluding salt) to memory stream
//                    ms.Write(cipherTextWithSalt, salt.Length, cipherTextWithSalt.Length - salt.Length);

//                    ms.Position = 0;
//                    using (var cryptoStream = new CryptoStream(ms, aes.CreateDecryptor(), CryptoStreamMode.Read))
//                    {
//                        using (var sr = new StreamReader(cryptoStream, Encoding.UTF8))
//                        {
//                            return sr.ReadToEnd();
//                        }
//                    }
//                }
//            }
//        }





//    }
//}

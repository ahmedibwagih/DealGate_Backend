//using System.Security.Claims;
//using System.Threading.Tasks;
//using System.Web;
//using Application.Core.DTOs;
//using Application.Core.DTOs.Sec;
//using Application.Core.Services;
////using Application.Core.Services.LookUps;
//using Application.Services;
////using Application.Services.LookUps;
//using Core;
//using Core.DTOs;
//using Core.Entities;
//using Core.Other;
//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;
//using Newtonsoft.Json;

//namespace Api.Controllers
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class SecurityController : ControllerBase
//    {
//        private readonly ISecurityService SecUserService;

//        // private readonly IHttpContextAccessor _httpContextAccessor;
         

//        public SecurityController(ISecurityService secUserService//, IHttpContextAccessor httpContextAccessor
//                                                             )
//        {
//            this.SecUserService = secUserService;
    
//            //_httpContextAccessor = httpContextAccessor;
//        }

//        [HttpPost]
//        [ProducesResponseType(StatusCodes.Status200OK)]
//        [Route("[action]")]
//        public async Task<bool> SetSeeNotifcation(int userid)
//        {
//            return await SecUserService.SetSeeNotifcation(userid);
//        }



//        [HttpPost]
//        [ProducesResponseType(StatusCodes.Status200OK)]
//        [Route("[action]")]
//        public async Task<ExchangeResponse<SecUserDto>> CreateUser([FromBody] SecUserCreateDto input)
//        {
//           // var CurrentUserId = int.Parse(User.Claims.FirstOrDefault(c => c.Type == "UserId").Value.ToString());
//            return await SecUserService.CreateNewUser(input, 0);
//        }


//        [HttpPost]
//        [Route("[action]")]
//        public Task<ExchangeResponse<string>> Login(SecUserLoginDto input)
//        {
//            input.Password = HttpUtility.UrlEncode(input.Password);
//            var token = SecUserService.GenerateJwtTokenAsync(input);
//            return  token;
//        }


//        [HttpPost]
//        [Route("[action]")]
//        public Task<ExchangeResponse<string>> ChangePassword(int userId, string newPassword, string oldPassword)
//        {
//            var result = SecUserService.ChangePassword(userId, oldPassword, newPassword);
//            return result;
//        }

//        [HttpPost]
//        [Route("[action]")]
//        public Task<ExchangeResponse<string>> UpdateImageProfile(string imagePath, int userId)
//        {
//            var result = SecUserService.UpdateImageProfile(userId, imagePath);
//            return result;
//        }

//        //[HttpPost]
//        //[Route("[action]")]
//        //public Task<ExchangeResponse<List<SecUserDto>>> GetUsers()
//        //{
//        //    var result = SecUserService.GetUsers();
//        //    return result;
//        //}


//        // [Authorize]
//        [HttpGet]
//        [ProducesResponseType(StatusCodes.Status200OK)]
//        [Route("[action]")]
//        public async Task<PagingResultDto<SecUserDto>> GetUsers([FromQuery] PagingInputDto pagingInputDto)
//        {
//            return await SecUserService.GetUserAllPaging(pagingInputDto);
//        }
      


//        [HttpPost]
//        [ProducesResponseType(StatusCodes.Status200OK)]
//        [Route("[action]")]
//        public async Task UpdateUser([FromBody] SecUserDto input)
//        {
//            await SecUserService.Update(input);
//        }







//        [HttpPost]
//        [Route("[action]")]
//        public Task<ExchangeResponse<SecUserDto>> GetCurrentUserData()
//        {
//            var CurrentUserId = User.Claims.FirstOrDefault(c => c.Type == "UserId").Value;

//            var result = SecUserService.GetUserData(int.Parse(CurrentUserId.ToString()));

//           // _httpContextAccessor.HttpContext.Session.SetString("CurrentUser", JsonConvert.SerializeObject(result.Result.Result));
//            return result;
//        }


        




//    }
//}

using APIProjectNew_Core.Interface.IServices;
using APIProjectNew_Model.Model;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Data;

namespace APIProjectNew.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : Controller
    {
        private readonly IUserLoginService _userloginService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        BasicResponse _basicResponse = new BasicResponse();
        private readonly SaveUpdateRequestLog _saveUpdateRequestLog;
        public LoginController(IUserLoginService userloginService, IHttpContextAccessor httpContextAccessor, SaveUpdateRequestLog saveUpdateRequestLog)
        {
            _userloginService = userloginService;
            _httpContextAccessor = httpContextAccessor;
            _saveUpdateRequestLog = saveUpdateRequestLog;
        }

        [HttpPost("Login")]
        public async Task<IActionResult> UserLogin([FromBody] LoginModel loginModel)
        {
            string requestJson = JsonConvert.SerializeObject(loginModel);
            try
            {
                if (ModelState.IsValid)
                {
                    if (string.IsNullOrEmpty(loginModel.MobileNumber) || loginModel.MobileNumber.Length != 10 || !loginModel.MobileNumber.All(char.IsDigit))
                    {
                        return BadRequest(new BasicResponse
                        {
                            ResponseCode = "400",
                            Message = "Mobile Number Not valied",
                            Status = "ERR",
                            data = "Mobile Number must be exactly 10 digits (0-9 only)"
                        });

                    }

                    await _saveUpdateRequestLog.ApiRequestLog("APP-login Request Hit", requestJson ?? "", 0);
                    DataTable result = await _userloginService.GetUserLogin("Login", 0, loginModel.MobileNumber, loginModel.Username, loginModel.UserType);
                    if (result != null && result.Rows.Count > 0)
                    {
                        var Result = await _userloginService.SaveUserDetails("Register", 0, loginModel.MobileNumber, loginModel.Username, loginModel.UserType);
                        return Ok(new BasicResponse
                        {
                            ResponseCode = "200",
                            Message = "Login Successful",
                            Status = "Success",
                            data = "Otp Send Successfuly"
                        });
                    }
                    else
                    {
                        return Ok(new BasicResponse
                        {
                            ResponseCode = "200",
                            Message = "Login Successful",
                            Status = "Success",
                            data = "Otp Send Successfuly"
                        });
                    }

                }
                else
                {
                    return BadRequest(new BasicResponse
                    {
                        ResponseCode = "400",
                        Message = "Invalid model state",
                        Status = "Failed",
                        data = "Model state is not valid"
                    });
                }
            }

            catch (Exception ex)
            {
                await _saveUpdateRequestLog.ApiRequestLog(requestJson ?? "", ex.ToString(), 0);
                return BadRequest(new BasicResponse
                {
                    ResponseCode = "501",
                    Message = "Exception",
                    Status = "Failed",
                    data = ex.Message

                });

            }
        }
    }
}

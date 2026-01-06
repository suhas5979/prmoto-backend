using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using PaynowAPI.BusinessService.Common;
using PaynowAPI.BusinessService.Interfaces;
using PaynowAPI.BusinessService.Interfaces.Flights;
using PaynowAPI.Objects.BBPS.Request;
using PaynowAPI.Objects.Model;
using PaynowAPI.Objects.Request.PmsReq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using PaynowAPI.Objects.Entities.Flight;
using PaynowAPI.Objects.Response.FlightsRes;
using PaynowAPI.BusinessService.Interfaces.Pms;
using PaynowAPI.Objects.Response.PmsRes;
using static PaynowAPI.BusinessService.Common.UtilFunction;
using PaynowAPI.BusinessService.Interfaces.Sales;
using PaynowAPI.Objects.Request.SalesReq;
using PaynowAPI.Objects.Response.SalesRes;
using static PaynowAPI.Objects.Response.SalesRes.SalesLeaveSubmitResponse;
using static PaynowAPI.Objects.Response.SalesRes.SalesProfileUpdateResponse;
using static PaynowAPI.Objects.Response.SalesRes.InsertSalesTrackResponse;
using PaynowAPI.Objects.Response.PaymentRes;
using PaynowAPI.Objects.Request.PaymentReq;
using PaynowAPI.Objects.Response.NotificationRes;
using PaynowAPI.Objects.Request.NotificationReq;
using PaynowAPI.Objects.Request.Email;
using PaynowAPI.Objects.Response.Email;
using PaynowAPI.Objects.Request.Whatsapp;
using PaynowAPI.Objects.Response.Whatsapp;
using PaynowAPI.Objects.Request.User;
using PaynowAPI.Objects.Response.User;
using PaynowAPI.Objects.Response.Entitlement;

namespace PaynowAPI.Controllers.Email
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        public readonly IUser _UserServices;
        string controllerName = string.Empty;
        string IpAddress = string.Empty;
        private IHttpContextAccessor _accessor;
        private readonly IOptions<ConfigKeys> _configKeys;

        public UtilFunction utilFunction = new UtilFunction();
        public UserController(IUser UserServices, IHttpContextAccessor accessor, IOptions<ConfigKeys> configKeys)
        {
            this._UserServices = UserServices;
            this._accessor = accessor;
            this._configKeys = configKeys;
        }


        [HttpPost]
        [Route("userLogin")]
        public async Task<IActionResult> userLogin(UserLoginRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "02", ResponseMessage = "Failed", Response = null };
            try
            {
                if (ModelState.IsValid)
                {

                    string authHeader = Request.Headers["Authorization"];
                    IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                    var authObj = await _UserServices.authorization(authHeader, IpAddress);

                    if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                    {
                        response.ResponseCode = "401";
                        response.ResponseMessage = authObj.First().Id.Split("|")[1];
                        return Ok(response);
                    }

                    var clientId = authObj.First().Id.Split("|")[2];


                    IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                    controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
                    long? userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                    userId = 2;
                    Random random = new Random();
                    int randomNumber = random.Next(100000, 999999);
                    string otp = randomNumber.ToString();
                    if (req.step == "1")
                    {
                        req.otp = otp;
                        string[] vars = { req.otp, "Password" };
                        SmsConfig smsConfig = new SmsConfig
                        {
                            AIRTEL_BASIC_AUTH = this._configKeys.Value.AIRTEL_BASIC_AUTH,
                            AIRTEL_CUSTOMER_ID = this._configKeys.Value.AIRTEL_CUSTOMER_ID,
                            AIRTEL_ENTITY_ID = this._configKeys.Value.AIRTEL_ENTITY_ID,
                            AIRTEL_MESSAGE_TYPE = this._configKeys.Value.AIRTEL_MESSAGE_TYPE,
                            AIRTEL_SMS_URL = this._configKeys.Value.AIRTEL_SMS_URL,
                            AIRTEL_SOURCE_ADDRESS = this._configKeys.Value.AIRTEL_SOURCE_ADDRESS
                        };
                        utilFunction.sendSMSAirtel(req.mobile, "1107165702209392825", smsConfig, vars);
                    }

                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "payment validateOtp" + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                    var adminLoginObj = await _UserServices.userLogin(req.mobile, req.password, req.step, IpAddress, req.otp, req.latitude, req.longitude);
                    
                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "payment validateOtp" + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(adminLoginObj));

                    if (adminLoginObj.Count() > 0)
                    {
                        var adminLoginObj1 = adminLoginObj.ToList().First();
                        if (adminLoginObj1.Id == "Y")
                        {
                            response.ResponseCode = "00";
                            response.ResponseMessage = adminLoginObj1.Message;
                            response.Response = adminLoginObj1;

                        }
                        else
                        {
                            response.ResponseCode = "01";
                            response.ResponseMessage = adminLoginObj1.Message;
                        }
                    }
                    return Ok(response);
                }
                return BadRequest();
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Exception sendOtp " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.Message));
                response.ResponseMessage = ex.Message;
                return Ok(response);
            }
        }

        [HttpPost]
        [Route("v1/userLogin")]
        public async Task<IActionResult> userLoginV1(UserLoginRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "02", ResponseMessage = "Failed", Response = null };
            try
            {
                if (ModelState.IsValid)
                {

                    string authHeader = Request.Headers["Authorization"];
                    IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                    var authObj = await _UserServices.authorization(authHeader, IpAddress);

                    if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                    {
                        response.ResponseCode = "401";
                        response.ResponseMessage = authObj.First().Id.Split("|")[1];
                        return Ok(response);
                    }

                    var clientId = authObj.First().Id.Split("|")[2];


                    IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                    controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
                    long? userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                    userId = 2;
                    Random random = new Random();
                    int randomNumber = random.Next(100000, 999999);
                    string otp = randomNumber.ToString();
                    string ClientId = Request.Headers["Client-Id"];

                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " USER LOGIN" + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));

                    if (req.step == "1")
                    {
                        req.otp = otp;
                        var adminLoginObj = await _UserServices.userLoginV1(req.mobile, req.password, req.step, IpAddress, req.otp, req.latitude, req.longitude);


                        if (adminLoginObj.Count() > 0)
                        {
                            var adminLoginObj1 = adminLoginObj.ToList().First();
                            if (adminLoginObj1.Id == "Y")
                            {
                                req.otp = otp;
                                if (ClientId == "isancharr")
                                {
                                    string requestUrl = @"https://msg.ociotechnology.com/app/smsapi/index.php?key=367C1A854F2F7C&campaign=0&routeid=61&type=text&contacts=" + req.mobile + "&senderid=ZPMETA&msg=Your one-time code for login is " + req.otp + ". Team Support ZEPMETA&template_id=1707172553669379779";
                                    UtilFunction utilFunction = new UtilFunction();

                                    utilFunction.PostMethod(requestUrl, "", "");
                                }
                                else
                                {
                                    string[] vars = { otp, "Password" };
                                    SmsConfig smsConfig = new SmsConfig
                                    {
                                        AIRTEL_BASIC_AUTH = this._configKeys.Value.AIRTEL_BASIC_AUTH,
                                        AIRTEL_CUSTOMER_ID = this._configKeys.Value.AIRTEL_CUSTOMER_ID,
                                        AIRTEL_ENTITY_ID = this._configKeys.Value.AIRTEL_ENTITY_ID,
                                        AIRTEL_MESSAGE_TYPE = this._configKeys.Value.AIRTEL_MESSAGE_TYPE,
                                        AIRTEL_SMS_URL = this._configKeys.Value.AIRTEL_SMS_URL,
                                        AIRTEL_SOURCE_ADDRESS = this._configKeys.Value.AIRTEL_SOURCE_ADDRESS
                                    };
                                    utilFunction.sendSMSAirtel(req.mobile, "1107165702209392825", smsConfig, vars);
                                }


                                response.ResponseCode = "00";
                                response.ResponseMessage = adminLoginObj1.Message;
                                response.Response = adminLoginObj1;

                            }
                            else
                            {
                                response.ResponseCode = "01";
                                response.ResponseMessage = adminLoginObj1.Message;
                            }
                        }

                    }
                    else
                    {
                        var adminLoginObj = await _UserServices.userLoginV1(req.mobile, req.password, req.step, IpAddress, req.otp, req.latitude, req.longitude);

                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " USER LOGIN" + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(adminLoginObj));

                        if (adminLoginObj.Count() > 0)
                        {
                            var adminLoginObj1 = adminLoginObj.ToList().First();
                            if (adminLoginObj1.Id == "Y")
                            {
                                response.ResponseCode = "00";
                                response.ResponseMessage = adminLoginObj1.Message;
                                response.Response = adminLoginObj1;

                            }
                            else
                            {
                                response.ResponseCode = "01";
                                response.ResponseMessage = adminLoginObj1.Message;
                            }
                        }
                    }


                    return Ok(response);
                }
                return BadRequest();
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "EXCEPTION USER LOGIN " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.Message));
                response.ResponseMessage = ex.Message;
                return Ok(response);
            }
        }

        [HttpPost]
        [Route("v2.0/userLogin")]
        public async Task<IActionResult> userLoginV2(UserLoginV2Request req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "02", ResponseMessage = "Failed", Response = null };
            try
            {
                if (ModelState.IsValid)
                {

                    string authHeader = Request.Headers["Authorization"];
                    IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                    var authObj = await _UserServices.authorization(authHeader, IpAddress);

                    if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                    {
                        response.ResponseCode = "401";
                        response.ResponseMessage = authObj.First().Id.Split("|")[1];
                        return Ok(response);
                    }

                    var clientId = authObj.First().Id.Split("|")[2];


                    IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                    controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
                    long? userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                    userId = 2;
                    Random random = new Random();
                    int randomNumber = random.Next(100000, 999999);
                    string otp = randomNumber.ToString();
                    string ClientId = Request.Headers["Client-Id"];

                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " USER LOGIN" + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                    var step = "4";
                    if (step == "1")
                    {
                        // req.otp = otp;
                        var adminLoginObj = await _UserServices.userLoginV1(req.mobile, req.password, step, IpAddress, otp, req.latitude, req.longitude);


                        if (adminLoginObj.Count() > 0)
                        {
                            var adminLoginObj1 = adminLoginObj.ToList().First();
                            if (adminLoginObj1.Id == "Y")
                            {
                                // req.otp = otp;
                                if (ClientId == "isancharr")
                                {
                                    string requestUrl = @"https://msg.ociotechnology.com/app/smsapi/index.php?key=367C1A854F2F7C&campaign=0&routeid=61&type=text&contacts=" + req.mobile + "&senderid=ZPMETA&msg=Your one-time code for login is " + otp + ". Team Support ZEPMETA&template_id=1707172553669379779";
                                    UtilFunction utilFunction = new UtilFunction();

                                    utilFunction.PostMethod(requestUrl, "", "");
                                }
                                else
                                {
                                    string[] vars = { otp, "Password" };
                                    SmsConfig smsConfig = new SmsConfig
                                    {
                                        AIRTEL_BASIC_AUTH = this._configKeys.Value.AIRTEL_BASIC_AUTH,
                                        AIRTEL_CUSTOMER_ID = this._configKeys.Value.AIRTEL_CUSTOMER_ID,
                                        AIRTEL_ENTITY_ID = this._configKeys.Value.AIRTEL_ENTITY_ID,
                                        AIRTEL_MESSAGE_TYPE = this._configKeys.Value.AIRTEL_MESSAGE_TYPE,
                                        AIRTEL_SMS_URL = this._configKeys.Value.AIRTEL_SMS_URL,
                                        AIRTEL_SOURCE_ADDRESS = this._configKeys.Value.AIRTEL_SOURCE_ADDRESS
                                    };
                                    utilFunction.sendSMSAirtel(req.mobile, "1107165702209392825", smsConfig, vars);
                                }


                                response.ResponseCode = "00";
                                response.ResponseMessage = adminLoginObj1.Message;
                                response.Response = adminLoginObj1;

                            }
                            else
                            {
                                response.ResponseCode = "01";
                                response.ResponseMessage = adminLoginObj1.Message;
                            }
                        }

                    }
                    else
                    {
                        var adminLoginObj = await _UserServices.userLoginV1(req.mobile, req.password, step, IpAddress, otp, req.latitude, req.longitude);

                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " USER LOGIN" + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(adminLoginObj));

                        if (adminLoginObj.Count() > 0)
                        {
                            var adminLoginObj1 = adminLoginObj.ToList().First();
                            if (adminLoginObj1.Id == "Y")
                            {
                                response.ResponseCode = "00";
                                response.ResponseMessage = adminLoginObj1.Message;
                                response.Response = adminLoginObj1;

                            }
                            else
                            {
                                response.ResponseCode = "01";
                                response.ResponseMessage = adminLoginObj1.Message;
                            }
                        }
                    }


                    return Ok(response);
                }
                return BadRequest();
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "EXCEPTION USER LOGIN " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.Message));
                response.ResponseMessage = ex.Message;
                return Ok(response);
            }
        }


        [HttpPost]
        [Route("v1.0/forgetPassword")]
        public async Task<IActionResult> forgetPasswordV1(ForgetPasswordStep3V1Request req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "02", ResponseMessage = "Failed", Response = null };
            try
            {
                if (ModelState.IsValid)
                {

                    string authHeader = Request.Headers["Authorization"];
                    IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                    var authObj = await _UserServices.authorization(authHeader, IpAddress);

                    if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                    {
                        response.ResponseCode = "401";
                        response.ResponseMessage = authObj.First().Id.Split("|")[1];
                        return Ok(response);
                    }

                    var clientId = authObj.First().Id.Split("|")[2];


                    IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                    controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
                    long? userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                    userId = 2;
                    Random random = new Random();
                    int randomNumber = random.Next(100000, 999999);
                    string otp = randomNumber.ToString();
                    string ClientId = Request.Headers["Client-Id"];

                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "payment validateOtp" + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));

                    var adminLoginObj = await _UserServices.forgetPasswordV1(req.mobile, req.newPassword, req.otp , req.step);


                    if (adminLoginObj.Count() > 0)
                    {
                        var adminLoginObj1 = adminLoginObj.ToList().First();
                        if (adminLoginObj1.Id == "Y")
                        {

                            if (req.step == "1")
                            {
                                otp = adminLoginObj1.Extra;

                                if (ClientId == "isancharr")
                                {
                                    string requestUrl = @"https://msg.ociotechnology.com/app/smsapi/index.php?key=367C1A854F2F7C&campaign=0&routeid=61&type=text&contacts=" + req.mobile + "&senderid=ZPMETA&msg=Your one-time code for login is " + otp + ". Team Support ZEPMETA&template_id=1707172553669379779";
                                    UtilFunction utilFunction = new UtilFunction();

                                    utilFunction.PostMethod(requestUrl, "", "");
                                }
                                else
                                {
                                    string[] vars = { otp, "Password" };
                                    SmsConfig smsConfig = new SmsConfig
                                    {
                                        AIRTEL_BASIC_AUTH = this._configKeys.Value.AIRTEL_BASIC_AUTH,
                                        AIRTEL_CUSTOMER_ID = this._configKeys.Value.AIRTEL_CUSTOMER_ID,
                                        AIRTEL_ENTITY_ID = this._configKeys.Value.AIRTEL_ENTITY_ID,
                                        AIRTEL_MESSAGE_TYPE = this._configKeys.Value.AIRTEL_MESSAGE_TYPE,
                                        AIRTEL_SMS_URL = this._configKeys.Value.AIRTEL_SMS_URL,
                                        AIRTEL_SOURCE_ADDRESS = this._configKeys.Value.AIRTEL_SOURCE_ADDRESS
                                    };
                                    utilFunction.sendSMSAirtel(req.mobile, "1107165702209392825", smsConfig, vars);
                                }

                                adminLoginObj1.Extra = "";
                            }


                            response.ResponseCode = "00";
                            response.ResponseMessage = adminLoginObj1.Message;
                            response.Response = adminLoginObj1;

                        }
                        else
                        {
                            response.ResponseCode = "01";
                            response.ResponseMessage = adminLoginObj1.Message;
                        }
                    }


                    return Ok(response);
                }
                return BadRequest();
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Exception sendOtp " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.Message));
                response.ResponseMessage = ex.Message;
                return Ok(response);
            }
        }

        [HttpPost]
        [Route("v1.0/resetPassword")]
        public async Task<IActionResult> resetPasswordV1(ResetPasswordV1Request req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "02", ResponseMessage = "Failed", Response = null };
            try
            {
                if (ModelState.IsValid)
                {

                    string authHeader = Request.Headers["Authorization"];
                    IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                    var authObj = await _UserServices.authorization(authHeader, IpAddress);

                    if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                    {
                        response.ResponseCode = "401";
                        response.ResponseMessage = authObj.First().Id.Split("|")[1];
                        return Ok(response);
                    }

                    var clientId = authObj.First().Id.Split("|")[2];


                    IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                    controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
                    long? userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                    userId = 2;
                    Random random = new Random();
                    int randomNumber = random.Next(100000, 999999);
                    string otp = randomNumber.ToString();
                    string ClientId = Request.Headers["Client-Id"];

                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "payment validateOtp" + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));

                    var adminLoginObj = await _UserServices.forgetPasswordV1(req.mobile, req.newPassword, req.oldPassword, "4");


                    if (adminLoginObj.Count() > 0)
                    {
                        var adminLoginObj1 = adminLoginObj.ToList().First();
                        if (adminLoginObj1.Id == "Y")
                        {
                            response.ResponseCode = "00";
                            response.ResponseMessage = adminLoginObj1.Message;
                            response.Response = adminLoginObj1;

                        }
                        else
                        {
                            response.ResponseCode = "01";
                            response.ResponseMessage = adminLoginObj1.Message;
                        }
                    }


                    return Ok(response);
                }
                return BadRequest();
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Exception sendOtp " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.Message));
                response.ResponseMessage = ex.Message;
                return Ok(response);
            }
        }

        [HttpPost]
        [Route("ssoLogin")]
        public async Task<IActionResult> ssoLogin(SSOLoginRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Login Failed", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
            try
            {
                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var userName = User.Identity?.Name;


                UtilFunction utilFunction = new UtilFunction();

                var requestUrl = "https://auth.remittpe.com/api/Auth/oAuth";
                var tokens = new List<string>();
                tokens.Add(req.token);
                var reqBody = new SSOVerifyTokenRequest
                {
                    product = req.product,
                    tokens = tokens
                };

                String jsonPayload = JsonConvert.SerializeObject(reqBody);

                string jsonResponse = utilFunction.PostMethod2(requestUrl, "", jsonPayload);

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " SP RESPONSE ssoLogin " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(jsonResponse));



                var apiResponse = JsonConvert.DeserializeObject<SSOVerifyTokenResponse>(jsonResponse);

                if(apiResponse.Status == "00")
                {
                    var profile = apiResponse.Data[0];

                    string[] parameters = { profile.parentAccountId, req.token, profile.user_phone, profile.user_email, "", profile.user_name, profile.country_code, profile.parentAccountId };


                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " SP RESPONSE SP PARAMS " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(parameters));



                    var spResObj = await _UserServices.ssoLogin(profile, req.token);

                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " SP RESPONSE ssoLogin " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(spResObj));


                    if (spResObj.Count() > 0)
                    {
                        var spResObj1 = spResObj.First();

                        if (spResObj1.Id.Contains("Y"))
                        {
                            var message = spResObj1.Id.Split("|")[1] + " SUCCESS";
                            response.ResponseCode = "00";
                            response.ResponseMessage = message;
                            response.Response = spResObj1;
                        }
                    }
                }

                return Ok(response);
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " EXCEPTION ssoLogin " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok();
        }

        [HttpPost]
        [Route("inviteUser")]
        public async Task<IActionResult> inviteUser(InviteUserRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "User Invitation Failed", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
            try
            {

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _UserServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];


                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var userName = User.Identity?.Name;

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " INVITE USER REQUEST " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));

                var spResObj = await _UserServices.inviteUser(req);

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.First();

                    if(spResObj1.Id == "Y")
                    {
                        var requestUrl = _configKeys.Value.SENDGRID_SEND_EMAIL_URL;
                        var sendGridToken = _configKeys.Value.SENDGRID_SEND_EMAIL_TOKEN;

                        var utilFunction = new UtilFunction();
                        string subject = "Invitation From ANLOOK";
                        string body = "Hi " + req.username + ", I’d like to invite you to keep track of the work we do together via the anlook. login username : " + req.mobile +" password : " + req.mobile;
                        var apiResponse = utilFunction.sendEmailSendGrid(requestUrl, sendGridToken, req.email, subject, body);

                        response.ResponseCode = "00";
   
                    }
                    response.ResponseMessage = spResObj1.Message;
                    response.Response = spResObj1;
                }

                return Ok(response);
            }
            catch (Exception ex)
            {
                response.ResponseMessage = ex.Message;

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " EXCEPTION INVITE USER " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok(response);
        }

        [HttpPost]
        [Route("v1.0/getUserAccounts")]
        public async Task<IActionResult> getUserAccountsV1(GetUserAccountsRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "User Invitation Failed", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
            try
            {

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _UserServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];


                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var userName = User.Identity?.Name;

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " GET USER ROLES REQUEST " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));

                var spResObj = await _UserServices.getUserAccountsV1(req.mobile);

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.ToList();

                    response.ResponseCode = "00";
                    response.ResponseMessage = "Accounts Fetched Successfully";
                    response.Response = spResObj1;

                }

                return Ok(response);
            }
            catch (Exception ex)
            {
                response.ResponseMessage = ex.Message;

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " EXCEPTION GET USER ROLES " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok(response);
        }

        [HttpPost]
        [Route("v1.0/switchUserAccount")]
        public async Task<IActionResult> switchUserAccountV1(SwitchUserAccountRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Login Failed", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
            try
            {

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _UserServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];
                var spResObj = await _UserServices.switchUserAccountV1(req.mobile,req.accountId);

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " SP RESPONSE ssoLogin " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(spResObj));


                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.First();

                    if (spResObj1.Id.Contains("Y"))
                    {
                        var message = spResObj1.Id.Split("|")[1] + " SUCCESS";
                        response.ResponseCode = "00";
                        response.ResponseMessage = message;
                        response.Response = spResObj1;
                    }
                }

                return Ok(response);
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " EXCEPTION ssoLogin " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok();
        }

        [HttpPost]
        [Route("getUserRoles")]
        public async Task<IActionResult> getUserRoles(GetUserRolesRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "User Invitation Failed", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
            try
            {

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _UserServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];


                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var userName = User.Identity?.Name;

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " GET USER ROLES REQUEST " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));

                var spResObj = await _UserServices.getUserRoles(req);

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.ToList();

                    response.ResponseCode = "00";
                    response.ResponseMessage = "Role Fetched Successfully";
                    response.Response = spResObj1;

                }

                return Ok(response);
            }
            catch (Exception ex)
            {
                response.ResponseMessage = ex.Message;

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " EXCEPTION GET USER ROLES " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok(response);
        }


        [HttpPost]
        [Route("getAllUserList")]
        public async Task<IActionResult> getAllUserList(GetAllUserListRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Data Not Found", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
            try
            {

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _UserServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];


                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var userName = User.Identity?.Name;

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " GET USERS REQUEST " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));

                var spResObj = await _UserServices.getAllUserList(req);

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.ToList();

                    response.ResponseCode = "00";
                    response.ResponseMessage = "Users Fetched Successfully";
                    response.Response = spResObj1;

                }

                return Ok(response);
            }
            catch (Exception ex)
            {
                response.ResponseMessage = ex.Message;

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " EXCEPTION GET USERS " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok(response);
        }


        [HttpPost]
        [Route("saveLeadMessage")]
        public async Task<IActionResult> saveLeadMessage(InsertLeadMessageRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Failed", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
            try
            {

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _UserServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];


                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var userName = User.Identity?.Name;

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " LEAD MESSAGE SAVE REQUEST " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));

                var spResObj = await _UserServices.insertLeadMessage(req);

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.First();

                    if (spResObj1.Id == "Y")
                    {
                        response.ResponseCode = "00";
                    }

                    response.ResponseMessage = spResObj1.Message;
                    response.Response = spResObj1;

                }

                return Ok(response);
            }
            catch (Exception ex)
            {
                response.ResponseMessage = ex.Message;

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " LEAD MESSAGE SAVE EXCEPTION " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok(response);
        }


        [HttpPost]
        [Route("getUserAccess")]
        public async Task<IActionResult> getUserAccess(GetUserAccessRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Failed", Response = new List<GetPricingPlansItem>() };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
            try
            {
                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var userName = User.Identity?.Name;


                var spResObj = await _UserServices.getUserAccess(req);

                if (spResObj.Count() > 0)
                {
                    var spResObjList = spResObj.ToList();

                    var services = new List<GetUserAccessMenuItem>();
                    var groupedList = spResObjList.GroupBy(m => m.menu_title)
                    .Select(g => new GetUserAccessMenuItem
                    {
                        id = g.First().id,
                        menu_icon = g.First().menu_icon,
                        menu_title = g.First().menu_title,
                        menu_url = g.First().menu_url,
                        submenus = g.Select(m => new GetUserAccessSubmenuItem
                        {
                            id = m.id,
                            submenu_icon = m.submenu_icon,
                            submenu_status = m.submenu_status,
                            submenu_title = m.submenu_title ,
                            submenu_url = m.submenu_url

                        }).ToList()
                    }).ToList();

                    response.ResponseCode = "00";
                    response.ResponseMessage = "Plans Fetched Successfully";
                    response.Response = groupedList;
                }

                return Ok(response);
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "EXCEPTION getUserAccess " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                response.ResponseMessage = ex.Message;
            }
            return Ok(response);
        }

        [HttpPost]
        [Route("changeUserStatus")]
        public async Task<IActionResult> changeUserStatus(ChangeUserStatusRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "User status change Failed", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
            try
            {

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _UserServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];


                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var userName = User.Identity?.Name;

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " CHANGE USER STATUS REQUEST " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));

                var spResObj = await _UserServices.changeUserStatus(req);

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.First();

                    if (spResObj1.Id == "Y")
                    {
                        response.ResponseCode = "00";

                    }
                    response.ResponseMessage = spResObj1.Message;
                    response.Response = spResObj1;
                }

                return Ok(response);
            }
            catch (Exception ex)
            {
                response.ResponseMessage = ex.Message;

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " CHANGE USER STATUS EXCEPTION " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok(response);
        }

        [HttpPost]
        [Route("deleteUser")]
        public async Task<IActionResult> deleteUser(DeleteUserRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "User Deletion Failed", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
            try
            {

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _UserServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];


                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var userName = User.Identity?.Name;

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " DELETE USER REQUEST " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));

                var spResObj = await _UserServices.deleteUser(req);

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.First();

                    if (spResObj1.Id == "Y")
                    {
                        response.ResponseCode = "00";

                    }
                    response.ResponseMessage = spResObj1.Message;
                    response.Response = spResObj1;
                }

                return Ok(response);
            }
            catch (Exception ex)
            {
                response.ResponseMessage = ex.Message;

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " DELETE USER EXCEPTION " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok(response);
        }

        [HttpPost]
        [Route("editOrganizationInfo")]
        public async Task<IActionResult> editOrganizationInfo(UpdateOrganizationInfoRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Organization Info Edit Failed", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
            try
            {


                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var userName = User.Identity?.Name;

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " DELETE USER REQUEST " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));

                var spResObj = await _UserServices.editOrganizationInfo(req.userid,req.organizationName,req.gst,req.pan_no,req.brand_image , req.pament_gateway);

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.First();

                    if (spResObj1.Id == "Y")
                    {
                        response.ResponseCode = "00";

                    }
                    response.ResponseMessage = spResObj1.Message;
                    response.Response = spResObj1;
                }

                return Ok(response);
            }
            catch (Exception ex)
            {
                response.ResponseMessage = ex.Message;

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " DELETE USER EXCEPTION " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok(response);
        }

        [HttpPost]
        [Route("getOrganizationDetails")]
        public async Task<IActionResult> getOrganizationDetails(GetDeliveryPersonsRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Organization Details Not Failed", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
            try
            {

                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var userName = User.Identity?.Name;

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " DELETE USER REQUEST " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));

                var spResObj = await _UserServices.getOrganizationDetails(req.userid);

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.ToList();
                    response.ResponseCode = "00";
                    response.ResponseMessage = "SUCCESS";
                    response.Response = spResObj1[0];
                }

                return Ok(response);
            }
            catch (Exception ex)
            {
                response.ResponseMessage = ex.Message;

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " DELETE USER EXCEPTION " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok(response);
        }

        [HttpPost]
        [Route("getDeliveryPersons")]
        public async Task<IActionResult> getDeliveryPersons(GetDeliveryPersonsRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Person Not Failed", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
            try
            {



                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var userName = User.Identity?.Name;

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " DELETE USER REQUEST " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));

                var spResObj = await _UserServices.getDeliveryPersons(req.userid);

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.ToList();
                    response.ResponseCode = "00";
                    response.ResponseMessage = "SUCCESS";
                    response.Response = spResObj1;
                }

                return Ok(response);
            }
            catch (Exception ex)
            {
                response.ResponseMessage = ex.Message;

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " DELETE USER EXCEPTION " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok(response);
        }

        [HttpPost]
        [Route("addDeliveryPersons")]
        public async Task<IActionResult> addDeliveryPersons(AddDeliveryPersonsRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Delivery Person Not Added", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
            try
            {



                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var userName = User.Identity?.Name;

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " DELETE USER REQUEST " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));

                var spResObj = await _UserServices.addDeliveryPersons(req.userid,req.contactName,req.contactNumber,req.location);

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.First();

                    if (spResObj1.Id == "Y")
                    {
                        response.ResponseCode = "00";

                    }
                    response.ResponseMessage = spResObj1.Message;
                    response.Response = spResObj1;
                }

                return Ok(response);
            }
            catch (Exception ex)
            {
                response.ResponseMessage = ex.Message;

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " DELETE USER EXCEPTION " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok(response);
        }

        [HttpPost]
        [Route("blockWhatsappUser")]
        public async Task<IActionResult> blockWhatsappUser(BlockWhatsappUserRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Delivery Person Not Added", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
            try
            {



                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var userName = User.Identity?.Name;

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " DELETE USER REQUEST " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));

                var spResObj = await _UserServices.blockWhatsappUser(req.userid, req.mobile,req.name);

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.First();

                    if (spResObj1.Id == "Y")
                    {
                        response.ResponseCode = "00";

                    }
                    response.ResponseMessage = spResObj1.Message;
                    response.Response = spResObj1;
                }

                return Ok(response);
            }
            catch (Exception ex)
            {
                response.ResponseMessage = ex.Message;

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " DELETE USER EXCEPTION " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok(response);
        }

        [HttpPost]
        [Route("unblockWhatsappUser")]
        public async Task<IActionResult> unblockWhatsappUser(UnBlockWhatsappUserRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Delivery Person Not Added", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
            try
            {



                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var userName = User.Identity?.Name;

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " DELETE USER REQUEST " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));

                var spResObj = await _UserServices.unBlockWhatsappUser(req.userid, req.mobile);

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.First();

                    if (spResObj1.Id == "Y")
                    {
                        response.ResponseCode = "00";

                    }
                    response.ResponseMessage = spResObj1.Message;
                    response.Response = spResObj1;
                }

                return Ok(response);
            }
            catch (Exception ex)
            {
                response.ResponseMessage = ex.Message;

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " DELETE USER EXCEPTION " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok(response);
        }


        [HttpPost]
        [Route("getBlockedWhatsappUser")]
        public async Task<IActionResult> getBlockedWhatsappUser(GetBlockWhatsappUserRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Delivery Person Not Added", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
            try
            {



                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var userName = User.Identity?.Name;

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " DELETE USER REQUEST " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));

                var spResObj = await _UserServices.getBlockedWhatsappUser(req.userid);

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.ToList();

                    response.ResponseCode = "00";
                    response.ResponseMessage = "SUCCESS";
                    response.Response = spResObj1;
                }

                return Ok(response);
            }
            catch (Exception ex)
            {
                response.ResponseMessage = ex.Message;

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " DELETE USER EXCEPTION " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok(response);
        }

        [HttpPost]
        [Route("sendSupportChatUser")]
        public async Task<IActionResult> sendSupportChatUser(SendSupportChatUserRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Message Send Failed", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
            try
            {



                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var userName = User.Identity?.Name;

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " DELETE USER REQUEST " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));

                var spResObj = await _UserServices.sendSupportChatUser(req.mobile, req.message,"1");

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.First();

                    if (spResObj1.Id == "Y")
                    {
                        response.ResponseCode = "00";

                    }
                    response.ResponseMessage = spResObj1.Message;
                    response.Response = spResObj1;
                }

                return Ok(response);
            }
            catch (Exception ex)
            {
                response.ResponseMessage = ex.Message;

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " DELETE USER EXCEPTION " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok(response);
        }

        [HttpPost]
        [Route("getSupportChatsUser")]
        public async Task<IActionResult> getSupportChatsUser(SendSupportChatUserRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "No Conversation Found", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
            try
            {



                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var userName = User.Identity?.Name;

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " DELETE USER REQUEST " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));

                var spResObj = await _UserServices.getSupportChatUser(req.mobile, "1");

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.ToList();

                    response.ResponseCode = "00"; 
                    response.ResponseMessage = "SUCCESS";
                    response.Response = spResObj1;
                }

                return Ok(response);
            }
            catch (Exception ex)
            {
                response.ResponseMessage = ex.Message;

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " DELETE USER EXCEPTION " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok(response);
        }


        [HttpPost]
        [Route("sendSupportChatAdmin")]
        public async Task<IActionResult> sendSupportChatAdmin(SendSupportChatUserRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Message Send Failed", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
            try
            {



                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var userName = User.Identity?.Name;

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " DELETE USER REQUEST " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));

                var spResObj = await _UserServices.sendSupportChatUser(req.mobile, req.message, "0");

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.First();

                    if (spResObj1.Id == "Y")
                    {
                        response.ResponseCode = "00";

                    }
                    response.ResponseMessage = spResObj1.Message;
                    response.Response = spResObj1;
                }

                return Ok(response);
            }
            catch (Exception ex)
            {
                response.ResponseMessage = ex.Message;

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " DELETE USER EXCEPTION " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok(response);
        }

        [HttpPost]
        [Route("getSupportChatsAdmin")]
        public async Task<IActionResult> getSupportChatsAdmin(SendSupportChatUserRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "No Conversation Found", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
            try
            {



                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var userName = User.Identity?.Name;

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " DELETE USER REQUEST " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));

                var spResObj = await _UserServices.getSupportChatUser(req.mobile, "0");

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.ToList();

                    response.ResponseCode = "00";
                    response.ResponseMessage = "SUCCESS";
                    response.Response = spResObj1;
                }

                return Ok(response);
            }
            catch (Exception ex)
            {
                response.ResponseMessage = ex.Message;

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " DELETE USER EXCEPTION " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok(response);
        }

        [HttpPost]
        [Route("submitFreeTrialPlanForm")]
        public async Task<IActionResult> submitFreeTrialPlanForm(SubmitFreeTrialPlanFormRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Submission Failed", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
            try
            {



                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var userName = User.Identity?.Name;

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " DELETE USER REQUEST " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));

                var spResObj = await _UserServices.submitFreeTrialPlanForm(req.firstName,req.lastName,req.countryCode,req.mobileNo,req.emailId,req.businessName,req.website,req.location,req.industry,req.employeeSize);

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.ToList();

                    response.ResponseCode = "00";
                    response.ResponseMessage = "SUCCESS";
                    response.Response = spResObj1;
                }

                return Ok(response);
            }
            catch (Exception ex)
            {
                response.ResponseMessage = ex.Message;

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " DELETE USER EXCEPTION " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok(response);
        }

        [HttpPost]
        [Route("anlookRegistration")]
        public async Task<IActionResult> anlookRegistration(SubmitFreeTrialPlanFormRequest2 req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Registration Failed", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
            try
            {



                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var userName = User.Identity?.Name;

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " ANLOOK REGISTRATION REQUEST " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));


                var res = new SSOUtils().ssoRegistration(req.firstName, req.lastName, req.password, req.mobileNo, req.emailId, req.dob, req.gender, req.countryCode);


                if(res.Status == "00")  {
                    UtilFunction utilFunction = new UtilFunction();

                    var requestUrl = "https://auth.remittpe.com/api/Auth/oAuth";
                    var tokens = new List<string>();
                    tokens.Add(res.Data.Extra);
                    var reqBody = new SSOVerifyTokenRequest
                    {
                        product = "Anlook",
                        tokens = tokens
                    };

                    String jsonPayload = JsonConvert.SerializeObject(reqBody);

                    string jsonResponse = utilFunction.PostMethod2(requestUrl, "", jsonPayload);

                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " SP RESPONSE ANLOOK REGISTRATION " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(jsonResponse));



                    var apiResponse = JsonConvert.DeserializeObject<SSOVerifyTokenResponse>(jsonResponse);

                    if (apiResponse.Status == "00")
                    {
                        var profile = apiResponse.Data[0];
                        var spResObj2 = await _UserServices.ssoLogin(profile, res.Data.Extra);

                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " SP RESPONSE ANLOOK REGISTRATION " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(spResObj2));


                        if (spResObj2.Count() > 0)
                        {
                            var spResObj1 = spResObj2.First();

                            if (spResObj1.Id.Contains("Y"))
                            {
                                var message = spResObj1.Id.Split("|")[1] + " SUCCESS";
                                response.ResponseCode = "00";
                                response.ResponseMessage = message;
                                response.Response = spResObj1;

                                var spBuySubscriptionResObj = await _UserServices.startTrialPlan(spResObj1.userid);
                                if (spBuySubscriptionResObj.Count() > 0)
                                {
                                    var spEntitlementResObj1 = spBuySubscriptionResObj.First();

                                    if (spEntitlementResObj1.Id == "Y")
                                    {
                                        if (spEntitlementResObj1.Extra.Contains("|"))
                                        {
                                            var resParams = spEntitlementResObj1.Extra.Split("|");
                                            var purpose = resParams[0];
                                            var getLagoPlanId = resParams[1];
                                            var subscriptionId = resParams[2];
                                            var subscriptionName = resParams[3];
                                            var custId = resParams[4];
                                            if (purpose == "trial")
                                            {
                                                new GetLagoUtility().assignPlanToCustomer(custId, getLagoPlanId, subscriptionId, subscriptionName, "anniversary");
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
                else
                {
                    response.ResponseCode = "02";
                    response.ResponseMessage = res.Message;
                }

                return Ok(response);
            }
            catch (Exception ex)
            {
                response.ResponseMessage = ex.Message;

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "EXCEPTION ANLOOK REGISTRATION " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok(response);
        }

        [HttpPost]
        [Route("anlookRegistrationVerify")]
        public async Task<IActionResult> anlookRegistrationVerify(SubmitFreeTrialPlanFormRequest3 req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Submission Failed", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
            try
            {



                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var userName = User.Identity?.Name;

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " ANLOOK REGISTRATION REQUEST " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                UtilFunction utilFunction = new UtilFunction();

                var requestUrl = "https://auth.remittpe.com/api/Auth/verify";
                var reqBody = new SSOVerificationRequest
                {
                    username = req.mobile,
                    step = "2",
                    otp = req.otp
                };

                String jsonPayload = JsonConvert.SerializeObject(reqBody);

                string jsonResponse = utilFunction.PostMethod2(requestUrl, "", jsonPayload);

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " SP RESPONSE ssoLogin " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(jsonResponse));



                var apiResponse = JsonConvert.DeserializeObject<OAuthResponse>(jsonResponse);

                if (apiResponse.Status == "00")
                {
                    response.ResponseCode = "00";
                    response.ResponseMessage = apiResponse.Message;
                    response.Response = apiResponse.Data.Id;

                }

                return Ok(response);
            }
            catch (Exception ex)
            {
                response.ResponseMessage = ex.Message;

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "EXCEPTION ANLOOK REGISTRATION " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok(response);
        }

        [HttpPost]
        [Route("getAppVersion")]
        public async Task<IActionResult> getAppVersion(GetAppVersionRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "No Conversation Found", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
            try
            {



                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var userName = User.Identity?.Name;

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " DELETE USER REQUEST " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));

                var spResObj = await _UserServices.getAppVersion(req.userid);

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.First();

                    response.ResponseCode = "00";
                    response.ResponseMessage = "SUCCESS";
                    response.Response = spResObj1;
                }

                return Ok(response);
            }
            catch (Exception ex)
            {
                response.ResponseMessage = ex.Message;

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " DELETE USER EXCEPTION " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok(response);
        }


        [HttpPost]
        [Route("v1.0/getUserPosAccess")]
        public async Task<IActionResult> getUserPosAccessV1(GetUserPosAccessRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "No Conversation Found", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
            try
            {



                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var userName = User.Identity?.Name;

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " REQUEST GET USER POS " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));

                var spResObj = await _UserServices.getPosAccessV1(req.userid,req.role);

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.ToList();

                    GetPosAccessSPResponse util = new GetPosAccessSPResponse();

                    var access = util.toAccessResponse(spResObj1);

                    response.ResponseCode = "00";
                    response.ResponseMessage = "SUCCESS";
                    response.Response = access;
                }

                return Ok(response);
            }
            catch (Exception ex)
            {
                response.ResponseMessage = ex.Message;

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " EXCEPTION GET USER POS " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok(response);
        }


    }
}







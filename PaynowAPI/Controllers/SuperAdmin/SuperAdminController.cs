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
using PaynowAPI.Objects.Response.Email;
using PaynowAPI.Objects.Request.Whatsapp;
using PaynowAPI.Objects.Response.Whatsapp;
using PaynowAPI.Objects.Request.User;
using PaynowAPI.Objects.Response.User;
using PaynowAPI.BusinessService.Interfaces.Admin;
using PaynowAPI.Objects.Request.Admin;
using PaynowAPI.Objects.Response.Admin;
using PaynowAPI.Objects.Request.SuperAdmin;
using PaynowAPI.Objects.Response.SuperAdmin;

namespace PaynowAPI.Controllers.Email
{
    [Route("api/[controller]")]
    [ApiController]
    public class SuperAdminController : ControllerBase
    {
        public readonly ISuperAdmin _SuperAdminServices;
        public readonly IWhatsapp _WhatsappServices;
        string controllerName = string.Empty;
        string IpAddress = string.Empty;
        private IHttpContextAccessor _accessor;
        private readonly IOptions<ConfigKeys> _configKeys;

        public UtilFunction utilFunction = new UtilFunction();
        public SuperAdminController(ISuperAdmin UserServices, IWhatsapp NotificationServices, IHttpContextAccessor accessor, IOptions<ConfigKeys> configKeys)
        {
            this._SuperAdminServices = UserServices;
            this._WhatsappServices = NotificationServices;
            this._accessor = accessor;
            this._configKeys = configKeys;
        }

        [HttpPost]
        [Route("createClient")]
        public async Task<IActionResult> createClient(CreateClientRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "02", ResponseMessage = "FAILED", Response = null };
            try
            {
                if (ModelState.IsValid)
                {

                    string authHeader = Request.Headers["Authorization"];
                    IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                    var authObj = await _SuperAdminServices.authorization(authHeader, IpAddress);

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

                    bool isStrongPassword = false;

                    if (req.password.Contains("@"))
                    {
                        isStrongPassword = true;
                    }
        
                    var clientList = await _SuperAdminServices.createClient(req.userid, req.clientName,req.clientNumber,req.userType,req.onboardingType,req.billingName,req.allowedIp,req.firstName,req.lastName,req.password);

                    if (clientList.Count() > 0)
                    {
                        var adminLoginObj1 = clientList.First();
                        if (adminLoginObj1.Id == "Y")
                        {
                            response.ResponseCode = "00";
                            
                        }
                        response.ResponseMessage = adminLoginObj1.Message;

                        response.Response = adminLoginObj1;
                    }

                    return Ok(response);
                }
                return BadRequest();
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Exception Create Client " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.Message));
                response.ResponseMessage = ex.Message;
                return Ok(response);
            }
        }

        [HttpPost]
        [Route("getClientList")]
        public async Task<IActionResult> getClientList(GetAllClientListRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "02", ResponseMessage = "No Data Found", Response = null };
            try
            {
                if (ModelState.IsValid)
                {

                    string authHeader = Request.Headers["Authorization"];
                    IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                    var authObj = await _SuperAdminServices.authorization(authHeader, IpAddress);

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

                    var clientList = await _SuperAdminServices.getClientList(req.userid);

                    if (clientList.Count() > 0)
                    {
                        var adminLoginObj1 = clientList.ToList();
                        response.ResponseCode = "00";
                        response.ResponseMessage = "SUCCESS";
                        response.Response = adminLoginObj1;
                    }

                    return Ok(response);
                }
                return BadRequest();
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Exception getClientList " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.Message));
                response.ResponseMessage = ex.Message;
                return Ok(response);
            }
        }

        [HttpPost]
        [Route("editClientDetails")]
        public async Task<IActionResult> editClientDetails(EditClientDetailsRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "02", ResponseMessage = "FAILED", Response = null };
            try
            {
                if (ModelState.IsValid)
                {

                    string authHeader = Request.Headers["Authorization"];
                    IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                    var authObj = await _SuperAdminServices.authorization(authHeader, IpAddress);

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

                    var clientList = await _SuperAdminServices.editClientDetails(req.userid, req.clientId, req.firstName,req.lastName,req.emailId,req.mobileNumber,req.billingName,req.expiredOn,req.allowedIp);

                    if (clientList.Count() > 0)
                    {
                        var adminLoginObj1 = clientList.First();
                        if (adminLoginObj1.Id == "Y")
                        {
                            response.ResponseCode = "00";
                            response.ResponseMessage = "SUCCESS";
                        }

                        response.Response = adminLoginObj1;
                    }

                    return Ok(response);
                }
                return BadRequest();
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Exception editClientDetails " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.Message));
                response.ResponseMessage = ex.Message;
                return Ok(response);
            }
        }

        [HttpPost]
        [Route("getClientConfigurations")]
        public async Task<IActionResult> getClientConfigurations(GetAllClientListRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "02", ResponseMessage = "No Data Found", Response = null };
            try
            {
                if (ModelState.IsValid)
                {

                    string authHeader = Request.Headers["Authorization"];
                    IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                    var authObj = await _SuperAdminServices.authorization(authHeader, IpAddress);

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

                    var clientList = await _SuperAdminServices.getClientConfigurations(req.userid);

                    if (clientList.Count() > 0)
                    {
                        var adminLoginObj1 = clientList.First();
                        response.ResponseCode = "00";
                        response.ResponseMessage = "SUCCESS";
                        response.Response = adminLoginObj1;
                    }

                    return Ok(response);
                }
                return BadRequest();
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Exception getClientConfigurations " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.Message));
                response.ResponseMessage = ex.Message;
                return Ok(response);
            }
        }

        [HttpPost]
        [Route("editClientConfigurations")]
        public async Task<IActionResult> editClientConfigurations(EditClientConfigurationsRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "02", ResponseMessage = "FAILED", Response = null };
            try
            {
                if (ModelState.IsValid)
                {

                    string authHeader = Request.Headers["Authorization"];
                    IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                    var authObj = await _SuperAdminServices.authorization(authHeader, IpAddress);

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

                    var clientList = await _SuperAdminServices.editClientConfigurations(req.userid,req.clientId,req.serverCharges, req.monthlyReccuringCharges, req.otherCharges, req.chatsCount,
                    req.liveChatCharges, req.accountType, req.receivedAmount, req.emailAlertLimit, req.minBalanceLimit, req.billedOn, req.gst,  req.billingType, req.remarks,req.submissionPercentage,req.whitelistedAt);

                    if (clientList.Count() > 0)
                    {
                        var adminLoginObj1 = clientList.First();
                        if (adminLoginObj1.Id == "Y")
                        {
                            response.ResponseCode = "00";
                            response.ResponseMessage = "SUCCESS";
                        }
            
                        response.Response = adminLoginObj1;
                    }

                    return Ok(response);
                }
                return BadRequest();
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Exception editClientConfigurations " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.Message));
                response.ResponseMessage = ex.Message;
                return Ok(response);
            }
        }

        [HttpPost]
        [Route("getWhiteListedAudience")]
        public async Task<IActionResult> getWhiteListedAudience(GetAllWhitelistedAudienceListRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "02", ResponseMessage = "No Data Found", Response = null };
            try
            {
                if (ModelState.IsValid)
                {

                    string authHeader = Request.Headers["Authorization"];
                    IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                    var authObj = await _SuperAdminServices.authorization(authHeader, IpAddress);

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

                    var clientList = await _SuperAdminServices.getWhiteListedAudience(req.userid);

                    if (clientList.Count() > 0)
                    {
                        var adminLoginObj1 = clientList.ToList();
                        response.ResponseCode = "00";
                        response.ResponseMessage = "SUCCESS";
                        response.Response = adminLoginObj1;
                    }

                    return Ok(response);
                }
                return BadRequest();
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Exception getWhiteListedAudience " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.Message));
                response.ResponseMessage = ex.Message;
                return Ok(response);
            }
        }

        [HttpPost]
        [Route("addWhiteListedAudience")]
        public async Task<IActionResult> addWhiteListedAudience(AddWhitelistedAudienceListRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "02", ResponseMessage = "No Data Found", Response = null };
            try
            {
                if (ModelState.IsValid)
                {

                    string authHeader = Request.Headers["Authorization"];
                    IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                    var authObj = await _SuperAdminServices.authorization(authHeader, IpAddress);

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

                    var clientList = await _SuperAdminServices.addWhiteListedAudience(req.userid,req.mobile,req.name);

                    if (clientList.Count() > 0)
                    {
                        var adminLoginObj1 = clientList.First();
                        if (adminLoginObj1.Id == "Y")
                        {
                            response.ResponseCode = "00";
                            response.ResponseMessage = "SUCCESS";
                        }
                        else
                        {
                            response.ResponseCode = "02";
                            response.ResponseMessage = adminLoginObj1.Message;
                        }

                        response.Response = adminLoginObj1;
                    }

                    return Ok(response);
                }
                return BadRequest();
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Exception addWhiteListedAudience " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.Message));
                response.ResponseMessage = ex.Message;
                return Ok(response);
            }
        }

        [HttpPost]
        [Route("removeWhiteListedAudience")]
        public async Task<IActionResult> removeWhiteListedAudience(RemoveWhitelistedAudienceListRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "02", ResponseMessage = "No Data Found", Response = null };
            try
            {
                if (ModelState.IsValid)
                {

                    string authHeader = Request.Headers["Authorization"];
                    IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                    var authObj = await _SuperAdminServices.authorization(authHeader, IpAddress);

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

                    var clientList = await _SuperAdminServices.removeWhiteListedAudience(req.userid, req.audienceId);

                    if (clientList.Count() > 0)
                    {
                        var adminLoginObj1 = clientList.First();
                        if (adminLoginObj1.Id == "Y")
                        {
                            response.ResponseCode = "00";
                            response.ResponseMessage = "SUCCESS";
                        }
                        else
                        {
                            response.ResponseCode = "02";
                            response.ResponseMessage = adminLoginObj1.Message;
                        }

                        response.Response = adminLoginObj1;
                    }

                    return Ok(response);
                }
                return BadRequest();
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Exception removeWhiteListedAudience " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.Message));
                response.ResponseMessage = ex.Message;
                return Ok(response);
            }
        }

        [HttpPost]
        [Route("v1.0/creditTopup")]
        public async Task<IActionResult> creditTopupV1(CreditTopupV1Request req)
        {
            SendEmailResponse2 response = new SendEmailResponse2 { ResponseCode = "02", ResponseMessage = "No Data Found", Data = null };
            try
            {
                if (ModelState.IsValid)
                {

                    string authHeader = Request.Headers["Authorization"];
                    IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                    var authObj = await _SuperAdminServices.authorization(authHeader, IpAddress);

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

                    var clientList = await _SuperAdminServices.creditTopupV1(req.adminId, req.userId, req.topupAmount,req.transactionReference,req.transactionRemarks);

                    if (clientList.Count() > 0)
                    {
                        var adminLoginObj1 = clientList.First();
                        if (adminLoginObj1.Id == "Y")
                        {
                            response.ResponseCode = "00";
                            response.ResponseMessage = "SUCCESS";
                        }
                        else
                        {
                            response.ResponseCode = "02";
                            response.ResponseMessage = adminLoginObj1.Message;
                        }

                        response.Data = adminLoginObj1;
                    }

                    return Ok(response);
                }
                return BadRequest();
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Exception addWhiteListedAudience " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.Message));
                response.ResponseMessage = ex.Message;
                return Ok(response);
            }
        }

        [HttpPost]
        [Route("v1.0/creditTopupReport")]
        public async Task<IActionResult> creditTopupReportV1(CreditTopupReportV1Request req)
        {
            SendEmailResponse2 response = new SendEmailResponse2 { ResponseCode = "02", ResponseMessage = "No Data Found", Data = null };
            try
            {
                if (ModelState.IsValid)
                {

                    string authHeader = Request.Headers["Authorization"];
                    IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                    var authObj = await _SuperAdminServices.authorization(authHeader, IpAddress);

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

                    var clientList = await _SuperAdminServices.creditTopupReportV1(req.adminId, req.userId);

                    if (clientList.Count() > 0)
                    {
                        var adminLoginObj1 = clientList.ToList();
                        response.ResponseCode = "00";
                        response.ResponseMessage = "SUCCESS";

                        response.Data = adminLoginObj1;
                    }

                    return Ok(response);
                }
                return BadRequest();
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Exception addWhiteListedAudience " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.Message));
                response.ResponseMessage = ex.Message;
                return Ok(response);
            }
        }

        [HttpPost]
        [Route("v1.0/getAllCampaigns")]
        public async Task<IActionResult> getAllCampaignsV1(GetAllCampagnsSuperAdminV1Request req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Logs Not Found", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
            try
            {
                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _SuperAdminServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];

                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var userName = User.Identity?.Name;


                var spResObj = await _SuperAdminServices.getCampaignsSuperAdminV1(req.userid);

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.ToList();

                    response.ResponseCode = "00";
                    response.ResponseMessage = "Campaigns Fetched Successfully";
                    response.Response = spResObj1;
                }



                return Ok(response);
            }
            catch (Exception ex)
            {
                response.ResponseMessage = ex.Message;
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " EXCEPTION GET ALL WHATSAPP LOGS " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok(response);
        }

        [HttpPost]
        [Route("v1.0/userActivateDeactivate")]
        public async Task<IActionResult> userActivateDeactivateV1(UserActivateDeactivateRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "02", ResponseMessage = "FAILED", Response = null };
            try
            {
                if (ModelState.IsValid)
                {

                    string authHeader = Request.Headers["Authorization"];
                    IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                    var authObj = await _SuperAdminServices.authorization(authHeader, IpAddress);

                    if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                    {
                        response.ResponseCode = "401";
                        response.ResponseMessage = authObj.First().Id.Split("|")[1];
                        return Ok(response);
                    }

                    var clientId = authObj.First().Id.Split("|")[2];

                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "REQUEST USER ACTIVATE DEACTIVATE " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));

                    IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                    controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
                    long? userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));

                    var clientList = await _SuperAdminServices.userActivateDeactivateV1(req.userid, req.status);

                    if (clientList.Count() > 0)
                    {
                        var adminLoginObj1 = clientList.First();
                        if (adminLoginObj1.Id == "Y")
                        {
                            response.ResponseCode = "00";
                            response.ResponseMessage = "SUCCESS";
                        }

                        response.Response = adminLoginObj1;
                    }

                    return Ok(response);
                }
                return BadRequest();
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "EXCEPTION USER ACTIVATE DEACTIVATE " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                response.ResponseMessage = ex.Message;
                return Ok(response);
            }
        }


    }
}







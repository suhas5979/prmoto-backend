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
using PaynowAPI.Objects.Request.Support;

namespace PaynowAPI.Controllers.Email
{
    [Route("api/[controller]")]
    [ApiController]
    public class SupportController : ControllerBase
    {
        public readonly ISuperAdmin _SuperAdminServices;
        string controllerName = string.Empty;
        string IpAddress = string.Empty;
        private IHttpContextAccessor _accessor;
        private readonly IOptions<ConfigKeys> _configKeys;

        public UtilFunction utilFunction = new UtilFunction();
        public SupportController(ISuperAdmin UserServices, IHttpContextAccessor accessor, IOptions<ConfigKeys> configKeys)
        {
            this._SuperAdminServices = UserServices;
            this._accessor = accessor;
            this._configKeys = configKeys;
        }

        [HttpPost]
        [Route("getChatUserList")]
        public async Task<IActionResult> getChatUserList(GetChatUserListRequest req)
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

                    var clientList = await _SuperAdminServices.getChatUserList(req.userid);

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
        [Route("submitChatUserDetails")]
        public async Task<IActionResult> submitChatUserDetails(GetChatUserDetailsRequest req)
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

                    var clientList = await _SuperAdminServices.submitChatUserDetails(req.userMobile,req.userName,req.userEmail);

                    if (clientList.Count() > 0)
                    {
                        var adminLoginObj1 = clientList.First();
                        response.ResponseCode = "00";
                        response.ResponseMessage = adminLoginObj1.Message;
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


    }
}







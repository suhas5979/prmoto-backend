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
using Response = PaynowAPI.Objects.Response.Whatsapp.Response;
using PaynowAPI.Objects.Response.Campaign;
using PaynowAPI.Objects.Request.Campaign;
using PaynowAPI.Objects.Request.LeadManagement;
using PaynowAPI.Objects.Response.LeadManagement;

namespace PaynowAPI.Controllers.Email
{
    [Route("api/[controller]")]
    [ApiController]
    public class LeadManagementController : ControllerBase
    {
        public readonly ILeadManagement _LeadManagementServices;
        string controllerName = string.Empty;
        string IpAddress = string.Empty;
        private IHttpContextAccessor _accessor;
        private readonly IOptions<ConfigKeys> _configKeys;

        public UtilFunction utilFunction = new UtilFunction();
        public LeadManagementController(ILeadManagement NotificationServices, IHttpContextAccessor accessor, IOptions<ConfigKeys> configKeys)
        {
            this._LeadManagementServices = NotificationServices;
            this._accessor = accessor;
            this._configKeys = configKeys;
        }


        [HttpPost]
        [Route("getLeadsByCampaign")]
        public async Task<IActionResult> getLeadsByCampaign(GetCampaignLeadsRequest req)
        {
            Response response = new Response { ResponseCode = "01", ResponseMessage = "No Data Found" };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();


            try
            {

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _LeadManagementServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Campaign getContacts " + " User ID: " + clientId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));

                string commaSeparatedStatuses = String.Join(",", req.status);
                var spResObj = await _LeadManagementServices.getLeadsByCampaign(req.userid, req.campaignId , commaSeparatedStatuses );

                if (spResObj.Count() > 0)
                {
                    var spResObjList = spResObj.ToList();

                    response.ResponseCode = "00";
                    response.ResponseMessage = "SUCCESS";
                    response.Data = spResObjList;

                }
                return Ok(response);
            }
            catch (Exception ex)
            {
                response.ResponseCode = "02";
                response.ResponseMessage = ex.Message;
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Exception getContacts " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok(response);
        }

        [HttpPost]
        [Route("createAudienceGroup")]
        public async Task<IActionResult> createAudienceGroup(CreateAudienceRequest req)
        {
            Response response = new Response { ResponseCode = "01", ResponseMessage = "Failed" };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();


            try
            {

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _LeadManagementServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Campaign getContacts " + " User ID: " + clientId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));

                var spResObj = await _LeadManagementServices.createAudienceGroup(req.userid, req.audienceGroupName, JsonConvert.SerializeObject(req.members));

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.First();

                    if(spResObj1.Id == "Y")
                    {
                        response.ResponseCode = "00";
                    }

                    
                    response.ResponseMessage = spResObj1.Message;
                    response.Data = spResObj1;

                }
                return Ok(response);
            }
            catch (Exception ex)
            {
                response.ResponseCode = "02";
                response.ResponseMessage = ex.Message;
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Exception getContacts " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok(response);
        }

        [HttpPost]
        [Route("getAudienceGroup")]
        public async Task<IActionResult> getAudienceGroup(CreateAudienceRequest req)
        {
            Response response = new Response { ResponseCode = "01", ResponseMessage = "Failed" };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();


            try
            {

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _LeadManagementServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " GET AUDIENCE GROUP getAudienceGroup " + " User ID: " + clientId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));

                var spResObj = await _LeadManagementServices.getAudienceGroup(req.userid);

                if (spResObj.Count() > 0)
                {
                    var spResObjList = spResObj.ToList();
                    var spResObjList1 = spResObj.First();
                    var data = new List<GetAudienceGroupItemResponse>();
                    foreach (var e in spResObj)
                    {
                        data.Add(new GetAudienceGroupItemResponse
                        {
                            audience_group_name = e.audience_group_name,
                            created_on = e.created_on,
                            id = e.id,
                            members = JsonConvert.DeserializeObject<List<AudienceMember>>(e.members),
                            status = e.status
                        });
                    }

                    response.ResponseCode = "00";
                    response.ResponseMessage = "SUCCESS";
                    response.Data = data;

                }
                return Ok(response);
            }
            catch (Exception ex)
            {
                response.ResponseCode = "02";
                response.ResponseMessage = ex.Message;
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Exception GET AUDIENCE GROUP " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok(response);
        }






    }
}







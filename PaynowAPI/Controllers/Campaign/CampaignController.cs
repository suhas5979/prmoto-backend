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
using PaynowAPI.Objects.Response.Email;
using PaynowAPI.Objects.Request.Whatsapp;
using PaynowAPI.Objects.Response.Whatsapp;
using PaynowAPI.Objects.Request.User;
using PaynowAPI.Objects.Response.User;
using Response = PaynowAPI.Objects.Response.Whatsapp.Response;
using PaynowAPI.Objects.Response.Campaign;
using PaynowAPI.Objects.Request.Campaign;
using static PaynowAPI.BusinessService.Common.ExcelUtil;

namespace PaynowAPI.Controllers.Email
{
    [Route("api/[controller]")]
    [ApiController]
    public class CampaignController : ControllerBase
    {
        public readonly ICampaign _CampaignServices;
        public readonly IWhatsapp _WhatsappServices;
        string controllerName = string.Empty;
        string IpAddress = string.Empty;
        private IHttpContextAccessor _accessor;
        private readonly IOptions<ConfigKeys> _configKeys;
        private string applicationBaseUrl = "https://uat.anlook.com";
        // private string applicationBaseUrl = "https://payin.shreedevs.com";
        // private string applicationBaseUrl = "https://api.anlook.com";


        public UtilFunction utilFunction = new UtilFunction();
        public CampaignController(ICampaign NotificationServices, IWhatsapp WhatsappServices, IHttpContextAccessor accessor, IOptions<ConfigKeys> configKeys)
        {
            this._CampaignServices = NotificationServices;
            this._WhatsappServices = WhatsappServices;
            this._accessor = accessor;
            this._configKeys = configKeys;
        }

        [HttpPost]
        [Route("addContact")]
        public async Task<IActionResult> addContact(AddCampaignContactRequest req)
        {
            Response response = new Response { ResponseCode = "01", ResponseMessage = "Failed", Data = new List<string>()};
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            
            try
            {

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _CampaignServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Campaign addContact " + " User ID: " + clientId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));


                var spResObj = await _CampaignServices.addCampaignContact(req, clientId);

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Campaign addContact " + " User ID: " + clientId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(spResObj));

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.First();
                    if(spResObj1.Id == "Y")
                    {
                        response.ResponseCode = "00";
                        response.ResponseMessage = spResObj1.Message;
                    }
                    else
                    {
                        response.ResponseCode = "01";
                        response.ResponseMessage = spResObj1.Message;
                    }
                }
                return Ok(response);
            }
            catch (Exception ex)
            {
                response.ResponseCode = "02";
                response.ResponseMessage = ex.Message;
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Campaign addContact " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok(response);
        }

        [HttpPost]
        [Route("uploadBulkContact")]
        public async Task<IActionResult> uploadBulkContact(UploadBulkContactRequest req)
        {
            Response response = new Response { ResponseCode = "01", ResponseMessage = "Failed" };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();


            try
            {

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _CampaignServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Campaign uploadBulkContact " + " User ID: " + clientId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                var count = 0;
                foreach(var contact in req.contacts)
                {
                    var spResObj = await _CampaignServices.addCampaignContact(contact, clientId);
                    if (spResObj.Count() > 0)
                    {
                        var spResObj1 = spResObj.First();
                        if (spResObj1.Id == "Y")
                        {
                            response.ResponseCode = "00";
                            count++;
                        }
                    }
                    response.ResponseCode = "00";
                }

                response.ResponseMessage = count + " contacts uploaded successfully";

                return Ok(response);
            }
            catch (Exception ex)
            {
                response.ResponseCode = "02";
                response.ResponseMessage = ex.Message;
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Campaign uploadBulkContact " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok(response);
        }

        [HttpPost]
        [Route("editContact")]
        public async Task<IActionResult> editContact(AddCampaignContactRequest req)
        {
            Response response = new Response { ResponseCode = "01", ResponseMessage = "Failed" };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();


            try
            {

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _CampaignServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Campaign editContact " + " User ID: " + clientId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));


                var spResObj = await _CampaignServices.editCampaignContact(req, clientId);

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Campaign editContact " + " User ID: " + clientId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(spResObj));


                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.First();
                    if (spResObj1.Id == "Y")
                    {
                        response.ResponseCode = "00";
                        response.ResponseMessage = spResObj1.Message;
                    }
                    else
                    {
                        response.ResponseCode = "01";
                        response.ResponseMessage = spResObj1.Message;
                    }
                }
                return Ok(response);
            }
            catch (Exception ex)
            {
                response.ResponseCode = "02";
                response.ResponseMessage = ex.Message;
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Campaign editContact " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok(response);
        }

        [HttpPost]
        [Route("deleteContact")]
        public async Task<IActionResult> deleteContact(DeleteCampaignContactRequest req)
        {
            Response response = new Response { ResponseCode = "01", ResponseMessage = "Failed" };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();


            try
            {

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _CampaignServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Campaign deleteContact " + " User ID: " + clientId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));


                var spResObj = await _CampaignServices.deleteCampaignContact(req, clientId);

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Campaign deleteContact " + " User ID: " + clientId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(spResObj));


                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.First();
                    if (spResObj1.Id == "Y")
                    {
                        response.ResponseCode = "00";
                        response.ResponseMessage = spResObj1.Message;
                    }
                    else
                    {
                        response.ResponseCode = "01";
                        response.ResponseMessage = spResObj1.Message;
                    }
                }
                return Ok(response);
            }
            catch (Exception ex)
            {
                response.ResponseCode = "02";
                response.ResponseMessage = ex.Message;
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Campaign deleteContact " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok(response);
        }

        [HttpPost]
        [Route("getContacts")]
        public async Task<IActionResult> getContacts(GetContactsCampaignRequest req)
        {
            Response response = new Response { ResponseCode = "00", ResponseMessage = "SUCCESS" };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();


            try
            {

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _CampaignServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                 var clientId = authObj.First().Id.Split("|")[2];

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Campaign getContacts " + " User ID: " + clientId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));


                var spResObj = await _CampaignServices.getCampaignContacts(req.userid);

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Campaign getContacts " + " User ID: " + clientId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(spResObj));


                if (spResObj.Count() > 0)
                {
                    var spResObjList = spResObj.ToList();

                    var contactList = spResObjList.Select(contact => contact.ToContactResponse());

                    response.ResponseCode = "00";
                    response.ResponseMessage = "SUCCESS";
                    response.Data = contactList;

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
        [Route("v1.0/getContacts")]
        public async Task<IActionResult> getContactsV1(GetContactsCampaignV1Request req)
        {
            Response response = new Response { ResponseCode = "00", ResponseMessage = "SUCCESS" };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();


            try
            {

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _CampaignServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Campaign getContacts " + " User ID: " + clientId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));


                var spResObj = await _CampaignServices.getCampaignContactsV1(req.userid,req.pageIndex,req.recordPerPage);

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Campaign getContacts " + " User ID: " + clientId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(spResObj));


                if (spResObj.Count() > 0)
                {
                    var spResObjList = spResObj.ToList();

                    var contactList = spResObjList.Select(contact => contact.ToContactResponse());

                    response.ResponseCode = "00";
                    response.ResponseMessage = "SUCCESS";
                    response.Data = contactList;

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
        [Route("addCampaign")]
        public async Task<IActionResult> addCampaign(CreateCampaignRequest req)
        {
            Response response = new Response { ResponseCode = "01", ResponseMessage = "Failed" };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();


            try
            {

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _CampaignServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Campaign addContact " + " User ID: " + clientId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));


                var spResObj = await _CampaignServices.addCampaign(req);

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Campaign addContact " + " User ID: " + clientId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(spResObj));


                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.First();
                    if (spResObj1.Id == "Y")
                    {
                        response.ResponseCode = "00";
                        response.ResponseMessage = spResObj1.Message;
                    }
                    else
                    {
                        response.ResponseCode = "01";
                        response.ResponseMessage = spResObj1.Message;
                    }
                }
                return Ok(response);
            }
            catch (Exception ex)
            {
                response.ResponseCode = "02";
                response.ResponseMessage = ex.Message;
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Campaign addContact " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok(response);
        }
        [HttpPost]
        [Route("v1.0/createCampaign")]
        public async Task<IActionResult> createCampaignV1(CreateCampaignRequest req)
        {
            Response response = new Response { ResponseCode = "01", ResponseMessage = "Failed" };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();


            try
            {

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _CampaignServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Campaign addContact " + " User ID: " + clientId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));


                var spResObj = await _CampaignServices.addCampaign(req);

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Campaign addContact " + " User ID: " + clientId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(spResObj));


                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.First();
                    if (spResObj1.Id == "Y")
                    {
                        response.ResponseCode = "00";
                        response.ResponseMessage = spResObj1.Message;
                    }
                    else
                    {
                        response.ResponseCode = "01";
                        response.ResponseMessage = spResObj1.Message;
                    }
                }
                return Ok(response);
            }
            catch (Exception ex)
            {
                response.ResponseCode = "02";
                response.ResponseMessage = ex.Message;
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Campaign addContact " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok(response);
        }

        [HttpPost]
        [Route("v2.0/createCampaign")]
        public async Task<IActionResult> createCampaignV2(CreateCampaignV2Request req)
        {
            Response response = new Response { ResponseCode = "01", ResponseMessage = "Failed" };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();


            try
            {

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _CampaignServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Campaign addContact " + " User ID: " + clientId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));

                var templateFormat = "";

                if(req.templateFormat!= null && req.templateFormat!= "")
                {
                    templateFormat = req.templateFormat;
                }

                if(templateFormat.ToLower() == "video" || templateFormat.ToLower() == "document" || templateFormat.ToLower() == "image")
                {
                    if(req.mediaUrl == null || req.mediaUrl == "")
                    {
                        response.ResponseCode = "03";
                        response.ResponseMessage = "Media is Required";
                        return Ok(response);
                    }
                }

                var spResObj = await _CampaignServices.createCampaignV22(req.userid,req.campaignName,req.startTime,req.endTime,req.interval , req.channel,new List<string>(),req.template,"","",req.language_code,req.templateMetaId,req.purpose,req.instant,req.template_category,req.excelUrl,req.mediaUrl,templateFormat);

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " CREATE CAMPAIGN  " + " User ID: " + clientId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(spResObj));

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.First();
                    if (spResObj1.Id == "Y")
                    {
                        response.ResponseCode = "00";
                        response.ResponseMessage = spResObj1.Message;
                    }
                    else
                    {
                        response.ResponseCode = "01";
                        response.ResponseMessage = spResObj1.Message;
                    }
                }
                return Ok(response);
            }
            catch (Exception ex)
            {
                response.ResponseCode = "02";
                response.ResponseMessage = ex.Message;
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Campaign addContact " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok(response);
        }

        /*
        [HttpPost]
        [Route("v1.0/getCampaignAnalytics")]
        public async Task<IActionResult> getCampaignAnalyticsV1(GetCampaignAnalyticsV1Request req)
        {
            Response response = new Response { ResponseCode = "01", ResponseMessage = "Failed" };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();


            try
            {

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _CampaignServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Campaign addContact " + " User ID: " + clientId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));


                var spResObj = await _CampaignServices.createCampaignV22(req.userid, req.campaignName, req.startTime, req.endTime, req.interval, req.channel, new List<string>(), req.template, "", "", req.language_code, req.templateMetaId, req.purpose, req.instant, req.template_category, req.excelUrl);

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Campaign addContact " + " User ID: " + clientId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(spResObj));


                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.First();
                    if (spResObj1.Id == "Y")
                    {
                        response.ResponseCode = "00";
                        response.ResponseMessage = spResObj1.Message;
                    }
                    else
                    {
                        response.ResponseCode = "01";
                        response.ResponseMessage = spResObj1.Message;
                    }
                }
                return Ok(response);
            }
            catch (Exception ex)
            {
                response.ResponseCode = "02";
                response.ResponseMessage = ex.Message;
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Campaign addContact " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok(response);
        }

        */

        [HttpPost]
        [Route("v1.0/test")]
        public async Task<IActionResult> test(CreateCampaignV2Request req)
        {
            Response response = new Response { ResponseCode = "01", ResponseMessage = "Failed" };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();


            try
            {


                ExcelUtil util = new ExcelUtil();

                string url = "https://bumppy.in/anlook/api/v1/uploads/campaigns/A1002_templatetesttest_sample.xlsx";

                var data = await util.ConvertExcelToJson(url);
                
                return Ok(data);
            }
            catch (Exception ex)
            {
                response.ResponseCode = "02";
                response.ResponseMessage = ex.Message;
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Campaign addContact " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok(response);
        }

        [HttpPost]
        [Route("editCampaign")]
        public async Task<IActionResult> editCampaign(EditCampaignRequest req)
        {
            Response response = new Response { ResponseCode = "01", ResponseMessage = "Failed" };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();


            try
            {

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _CampaignServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Campaign editCampaign " + " User ID: " + clientId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));


                var spResObj = await _CampaignServices.editCampaign(req);

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Campaign editCampaign " + " User ID: " + clientId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(spResObj));


                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.First();
                    if (spResObj1.Id == "Y")
                    {
                        response.ResponseCode = "00";
                        response.ResponseMessage = spResObj1.Message;
                    }
                    else
                    {
                        response.ResponseCode = "01";
                        response.ResponseMessage = spResObj1.Message;
                    }
                }
                return Ok(response);
            }
            catch (Exception ex)
            {
                response.ResponseCode = "02";
                response.ResponseMessage = ex.Message;
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Campaign editCampaign " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok(response);
        }

        [HttpPost]
        [Route("deleteCampaign")]
        public async Task<IActionResult> deleteCampaign(ChangeCampaignStatusRequest req)
        {
            Response response = new Response { ResponseCode = "01", ResponseMessage = "Failed" };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();


            try
            {

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _CampaignServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Campaign deleteCampaign " + " User ID: " + clientId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));


                var spResObj = await _CampaignServices.deleteCampaign(req);

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Campaign deleteCampaign " + " User ID: " + clientId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(spResObj));


                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.First();
                    if (spResObj1.Id == "Y")
                    {
                        response.ResponseCode = "00";
                        response.ResponseMessage = spResObj1.Message;
                    }
                    else
                    {
                        response.ResponseCode = "01";
                        response.ResponseMessage = spResObj1.Message;
                    }
                }
                return Ok(response);
            }
            catch (Exception ex)
            {
                response.ResponseCode = "02";
                response.ResponseMessage = ex.Message;
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Campaign deleteCampaign " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok(response);
        }

        [HttpPost]
        [Route("changeCampaignStatus")]
        public async Task<IActionResult> changeCampaignStatus(ChangeCampaignStatusRequest req)
        {
            Response response = new Response { ResponseCode = "01", ResponseMessage = "Failed" };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();


            try
            {

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _CampaignServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Campaign changeCampaignStatus " + " User ID: " + clientId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));


                var spResObj = await _CampaignServices.changeCampaignStatus(req);

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Campaign changeCampaignStatus " + " User ID: " + clientId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(spResObj));


                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.First();
                    if (spResObj1.Id == "Y")
                    {
                        response.ResponseCode = "00";
                        response.ResponseMessage = spResObj1.Message;
                    }
                    else
                    {
                        response.ResponseCode = "01";
                        response.ResponseMessage = spResObj1.Message;
                    }
                }
                return Ok(response);
            }
            catch (Exception ex)
            {
                response.ResponseCode = "02";
                response.ResponseMessage = ex.Message;
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Campaign changeCampaignStatus " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok(response);
        }

        [HttpPost]
        [Route("getCampaigns")]
        public async Task<IActionResult> getCampaigns(GetCampaignsRequest req)
        {
            Response response = new Response { ResponseCode = "01", ResponseMessage = "Failed" };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();


            try
            {

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _CampaignServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Campaign getCampaigns " + " User ID: " + clientId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));


                var spResObj = await _CampaignServices.getCampaigns(req.userid,req.campaignName);

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Campaign getCampaigns " + " User ID: " + clientId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(spResObj));


                if (spResObj.Count() > 0)
                {
                    var spResObjList = spResObj.ToList();

                   var data = spResObjList.Select(e=>e.toCampaignResponse());
                    /*
                    var data = new List<GetCampignsItem2>();
                    foreach (var e in spResObj)
                    {
                        data.Add(new GetCampignsItem2
                        {
                           campaign_start = e.campaign_start ,
                           campaign_name = e.campaign_name,
                           campaign_interval = e.campaign_interval,
                           campaign_end = e.campaign_end,
                           campaign_alias = e.campaign_alias,
                           channel = e.channel,
                           id = e.id,
                           indate = e.indate , 
                           members = JsonConvert.DeserializeObject<List<CampaignMember>>(e.members),
                           headerParams = JsonConvert.DeserializeObject<List<string>>(e.header_params),
                           bodyParams = JsonConvert.DeserializeObject<List<string>>(e.body_params),
                            status = e.status,
                           template_id = e.template_id,
                           update = e.update,
                           userid = e.userid
                        });
                    }
                    */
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
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Exception getCampaigns " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok(response);
        }

        [HttpPost]
        [Route("v1.0/getCampaigns")]
        public async Task<IActionResult> getCampaignsV1(GetCampaignsV1Request req)
        {
            Response response = new Response { ResponseCode = "01", ResponseMessage = "Failed" };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();


            try
            {

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _CampaignServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Campaign getCampaigns " + " User ID: " + clientId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));


                var spResObj = await _CampaignServices.getCampaignsV1(req.userid);

                // CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Campaign getCampaigns " + " User ID: " + clientId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(spResObj));


                if (spResObj.Count() > 0)
                {
                    var spResObjList = spResObj.ToList();

                    var data = spResObjList.Select(e => e.toCampaignResponse());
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
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Exception getCampaigns " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok(response);
        }

        [HttpGet]
        [Route("runCampaignsCron")]
        public async Task<IActionResult> runCampaignsCron()
        {
            Response response = new Response { ResponseCode = "01", ResponseMessage = "Failed" };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();


            try
            {
                /*
                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _CampaignServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];

                */


                var spResObj = await _CampaignServices.getCampaigns();

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Campaign runCampaignsCron " + " User ID: "  + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(spResObj));


                if (spResObj.Count() > 0)
                {
                    var spResObjList = spResObj.ToList();
                    // var spResObjList1 = spResObj.First();

                    // var services = new List<GetContactsCampaignResponse>();

                    var data = new List<GetCampignsItem2>();
                    foreach (var e in spResObjList)
                    {
                        var spWhitelistedAudience = await _CampaignServices.getWhiteListedAudience(e.userid);

                        if (true)
                        {
                            var whitelistedAudience = spWhitelistedAudience.ToList().Select(audience=>audience.mobile_number).ToList();

                            var members = JsonConvert.DeserializeObject<List<CampaignMember>>(e.members);

                            Shuffle(members);
                            var contactsWhiteListed = new List<string>();
                            var contactsNotWhiteListed = new List<string>();
                            var contacts = new List<string>();

                            decimal submissionCount = (members.Count() * Convert.ToDecimal(e.submission));

                            var submissioCount1 = Math.Max(Convert.ToInt32(Math.Round(submissionCount, 0)),50);

                            foreach(var member in members)
                            {
                                if(whitelistedAudience.Contains(member.mobile))
                                {
                                    contactsWhiteListed.Add(member.mobile);
                                }
                                else
                                {
                                    contactsNotWhiteListed.Add(member.mobile);
                                }
                            }

                            foreach (var number in contactsWhiteListed)
                            {
                                if (submissioCount1 > 0)
                                {
                                    contacts.Add(number);
                                    submissioCount1--;
                                }
                            }

                            foreach (var number in contactsNotWhiteListed)
                            {
                                if (submissioCount1 > 0)
                                {
                                    contacts.Add(number);
                                    submissioCount1--;
                                }
                            }

                            foreach(var member in members)
                            {
                                if (!contacts.Contains(member.mobile))
                                {
                                    //string messageId = Guid().;
                                    var saveMessage = await _WhatsappServices.insertWhatsappLogs(e.userid, member.mobile, "delivered","","whatsapp", "CAMPAIGN", "CAMPAIGN", e.template_id,"submitted");
                                }
                            }

                            foreach (var mobile in contacts)
                            {
                                WhatsappExecuteTemplateRequest apiRequest = new WhatsappExecuteTemplateRequest
                                {
                                    contacts = new List<string> { mobile },
                                    bodyParams = JsonConvert.DeserializeObject<List<string>>(e.body_params),
                                    footerParams = new List<string>(),
                                    headerParams = JsonConvert.DeserializeObject<List<string>>(e.header_params),
                                    languageCode = e.language_code,
                                    messaging_product = "whatsapp",
                                    secret = "NA",
                                    templateName = e.template_id,
                                    type = "template",
                                    userid = e.userid,
                                    execute_type = e.id
                                };

                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Campaign runCampaignsCron " + " User ID: " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(apiRequest));


                                var payload = JsonConvert.SerializeObject(apiRequest);

                                var utilFunction = new UtilFunction();

                                var RequestVia = applicationBaseUrl+ "/api/Whatsapp/executeTemplate";

                                var BASIC_AUTH = "YW5sb29rQGdtYWlsLmNvbTpBbmxvb2tAMTIzNDU=";

                                var apiRes = utilFunction.PostMethod(RequestVia, BASIC_AUTH, payload);

                                var templateExecuteResponse = JsonConvert.DeserializeObject<SendEmailResponse>(apiRes);

                                bool updateRequired = true;

                                if (templateExecuteResponse.ResponseCode == "00")
                                {

                                    var templateExecuteWAResponse = JsonConvert.DeserializeObject<ExecuteTemplateApiResponse>(templateExecuteResponse.Response.ToString());

                                    // save whatsapp logs 
                                    if (updateRequired)
                                    {
                                        var updateActiveCampaignSPRes = await _CampaignServices.updateActiveCampaign(e.id, "P");

                                        if (updateActiveCampaignSPRes.Count() > 0 && updateActiveCampaignSPRes.First().Extra == "DONE")
                                        {
                                            updateRequired = false;
                                        }
                                    }
                                    

                                }

                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Campaign runCampaignsCron " + " User ID: " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(apiRes));

                            }
                        }

                      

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
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Exception getContacts " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok(response);
        }

        [HttpGet]
        [Route("v1.0/runCampaignsCron")]
        public async Task<IActionResult> runCampaignsCronV1()
        {
            Response response = new Response { ResponseCode = "01", ResponseMessage = "Failed" };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();


            try
            {

                var spResObj = await _CampaignServices.getCampaignsV1();

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Campaign runCampaignsCron " + " User ID: " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(spResObj));


                if (spResObj.Count() > 0)
                {
                    var spResObjList = spResObj.ToList();
                    // var spResObjList1 = spResObj.First();

                    // var services = new List<GetContactsCampaignResponse>();

                    var data = new List<GetCampignsItem2>();
                    foreach (var e in spResObjList)
                    {

                        if (e.version == "2.0")
                        {
                            var spWhitelistedAudience = await _CampaignServices.getWhiteListedAudience(e.userid);

                            if (true)
                            {
                                var whitelistedAudience = spWhitelistedAudience.ToList().Select(audience => audience.mobile_number).ToList();

                                ExcelUtil util = new ExcelUtil();

                                var excelDataset = await util.ConvertExcelToJson(e.excel_url);

                                var campaignData = JsonConvert.DeserializeObject<List<CampaignExcelFormat>>(excelDataset);

                                // var members = JsonConvert.DeserializeObject<List<CampaignMember>>(e.members);

                                /*
                                var members = campaignData.Select(dd=> new CampaignMember {
                                    member_id = dd.mobileNumber,
                                    mobile = dd.mobileNumber,
                                    name = dd.mobileNumber
                                }).ToList();
                                */
                                var members2 = campaignData.Select(dd => dd.mobileNumber).ToList();

                                var uniqueList = members2.Distinct().ToList();

                                var members = uniqueList.Select(dd => new CampaignMember
                                {
                                    member_id = dd,
                                    mobile = dd,
                                    name = dd
                                }).ToList();

                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Campaign Member List " + " User ID: " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(members));



                                Shuffle(members);
                                var contactsWhiteListed = new List<string>();
                                var contactsNotWhiteListed = new List<string>();
                                var contacts = new List<string>();

                                var memberCount = members2.Count();

                                var uniqueCount = members2.Distinct().Count();

                                var insertCampaignAnalyticsSPResponse =  await _CampaignServices.insertCampaignAnalyticsV1(e.id,e.userid,Convert.ToString(memberCount), Convert.ToString(memberCount-uniqueCount));

                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Insert Campaign Analytics " + " User ID: " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(insertCampaignAnalyticsSPResponse));


                                if (members.Count() <= 10)
                                {
                                    try
                                    {
                                        foreach (var member in members)
                                        {
                                            var custNameWithoutEmojis = WhatsappUtils.RemoveEmojis(member.name);
                                            var custMobileWithoutEmojis = WhatsappUtils.RemoveEmojis(member.mobile);
                                            var spAddWhitelistedAudience = await _CampaignServices.addWhiteListedAudience(e.userid, custMobileWithoutEmojis, custNameWithoutEmojis);
                                        }
                                    }
                                    catch(Exception error)
                                    {

                                    }
                                    
                                }


                                decimal submissionCount = (members.Count() * Convert.ToDecimal(e.submission));
                                var submissioCount1 = Convert.ToInt32(Math.Round(submissionCount, 0));

                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Campaign Member List Count " + " User ID: " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + submissioCount1);

                                if (members.Count() <= 10)
                                {
                                    submissioCount1 = members.Count();
                                }

                                

                                foreach (var member in members)
                                {
                                    if (whitelistedAudience.Contains(member.mobile))
                                    {
                                        contactsWhiteListed.Add(member.mobile);
                                    }
                                    else
                                    {
                                        contactsNotWhiteListed.Add(member.mobile);
                                    }
                                }

                                foreach (var number in contactsWhiteListed)
                                {
                                    if (submissioCount1 > 0)
                                    {
                                        contacts.Add(number);
                                        submissioCount1--;
                                    }
                                }

                                foreach (var number in contactsNotWhiteListed)
                                {
                                    if (submissioCount1 > 0)
                                    {
                                        contacts.Add(number);
                                        submissioCount1--;
                                    }
                                }

                                foreach (var member in members)
                                {
                                    if (!contacts.Contains(member.mobile))
                                    {
                                        //string messageId = Guid().;
                                        var saveMessage = await _WhatsappServices.insertWhatsappLogs(e.userid, member.mobile, "delivered", "", "whatsapp", "CAMPAIGN", "CAMPAIGN", e.template_id, "submitted");
                                    }
                                }
                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Campaign Member List Final " + " User ID: " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + contacts);

                                int failedCount = 0;
                                foreach (var mobile in contacts)
                                {
                                    var params1 = campaignData.Find(dd => dd.mobileNumber == mobile);
                                    var bodyParams = new List<string>();
                                    var headerParams = new List<string>();
                                    string countryCode = params1.countryCode;
                                    if (e.media!= null && e.media!= "")
                                    {
                                        headerParams.Add(e.media);
                                    }
                                    for (int i = 1; i <= 10; i++)
                                    {
                                        var propertyName = $"var{i}";
                                        var propertyValue = params1?.GetType().GetProperty(propertyName)?.GetValue(params1)?.ToString();

                                        if (!string.IsNullOrEmpty(propertyValue))
                                        {
                                            bodyParams.Add(propertyValue);
                                        }
                                    }
                                    string mobileNumberWithCountryCode = countryCode + mobile;

                                    if(mobileNumberWithCountryCode.Length> 9)
                                    {
                                        WhatsappExecuteTemplateRequest apiRequest = new WhatsappExecuteTemplateRequest
                                        {
                                            contacts = new List<string> { mobileNumberWithCountryCode },
                                            bodyParams = bodyParams,
                                            footerParams = new List<string>(),
                                            headerParams = headerParams,
                                            languageCode = e.language_code,
                                            messaging_product = "whatsapp",
                                            secret = "NA",
                                            templateName = e.template_id,
                                            type = "template",
                                            userid = e.userid,
                                            execute_type = e.id,
                                            format = e.format
                                        };

                                        var payload = JsonConvert.SerializeObject(apiRequest);

                                        var utilFunction = new UtilFunction();

                                        var RequestVia = applicationBaseUrl + "/api/Whatsapp/executeTemplate";

                                        var BASIC_AUTH = "YW5sb29rQGdtYWlsLmNvbTpBbmxvb2tAMTIzNDU=";

                                        var apiRes = utilFunction.PostMethod(RequestVia, BASIC_AUTH, payload);

                                        var templateExecuteResponse = JsonConvert.DeserializeObject<SendEmailResponse>(apiRes);

                                        bool updateRequired = true;

                                        if (templateExecuteResponse.ResponseCode == "00")
                                        {

                                            var templateExecuteWAResponse = JsonConvert.DeserializeObject<ExecuteTemplateApiResponse>(templateExecuteResponse.Response.ToString());

                                            // save whatsapp logs 
                                            if (updateRequired)
                                            {
                                                var updateActiveCampaignSPRes = await _CampaignServices.updateActiveCampaign(e.id, "P");

                                                if (updateActiveCampaignSPRes.Count() > 0 && updateActiveCampaignSPRes.First().Extra == "DONE")
                                                {
                                                    updateRequired = false;
                                                }
                                            }


                                        }
                                        if (templateExecuteResponse.ResponseCode == "02")
                                        {
                                            failedCount += 1;
                                        }

                                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " MESSAGE SHOOT RESPONSE " + " User ID: " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(apiRes));

                                    }

                                }
                                if (failedCount == contacts.Count())
                                {
                                    var updateActiveCampaignSPRes = await _CampaignServices.updateActiveCampaign(e.id, "F");
                                }
                                // await _CampaignServices.calculateCampaignAnalytics(e.id);  

                            }
                        }
                   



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
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Exception getContacts " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok(response);
        }

        [HttpGet]
        [Route("v1.0/runCampaignsCalculation")]
        public async Task<IActionResult> runCampaignsCalculation()
        {
            Response response = new Response { ResponseCode = "01", ResponseMessage = "Failed" };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();


            try
            {

                var spResObj = await _CampaignServices.getTodaysCampaignsV1("1");


                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " CAMPAIGN CALCULATIONS " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(spResObj));


                if (spResObj.Count() > 0)
                {
                    var spResObjList = spResObj.ToList();

                    foreach (var e in spResObjList)
                    {

                        await _CampaignServices.calculateCampaignAnalytics(e.id);

                    }

                    response.ResponseCode = "00";
                    response.ResponseMessage = "SUCCESS";
                    response.Data = "";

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

        public static void Shuffle<T>(List<T> list)
        {
            Random rng = new Random();
            int n = list.Count;
            for (int i = n - 1; i > 0; i--)
            {
                int j = rng.Next(i + 1); // Random index from 0 to i
                (list[i], list[j]) = (list[j], list[i]); // Swap elements
            }
        }

        [HttpPost]
        [Route("getCampaignAnalytics")]
        public async Task<IActionResult> getCampaignAnalytics(GetCampaignAnalyticsRequest req)
        {
            Response response = new Response { ResponseCode = "01", ResponseMessage = "Failed" };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();


            try
            {

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _CampaignServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];

                var spResObj = await _CampaignServices.getCampaignAnalytics(req.userid, req.campaignId,req.interval);

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.ToList();

                    long totalSent = 0, totalDelivered = 0, totalRead = 0, totalReplied = 0, totalFailed = 0;
                    double totalAmoutSpent = 0, costPerDelivered = 0, costPerButtonClicked = 0;

                    foreach (var datapoint in spResObj1)
                    {
                        if (datapoint.status == "read")
                        {
                            totalRead += Convert.ToInt64(datapoint.total);
                        } else if (datapoint.status == "delivered")
                        {
                            totalDelivered += Convert.ToInt64(datapoint.total);
                        }
                        else if (datapoint.status == "sent")
                        {
                            totalSent += Convert.ToInt64(datapoint.total);
                        }
                        else if (datapoint.status == "responded")
                        {
                            totalReplied += Convert.ToInt64(datapoint.total);
                        }
                    }
                    response.ResponseCode = "00";
                    response.ResponseMessage = "Data Fetched Successfully";

                    response.Data = new GetCampaignAnalyticsResponse
                    {
                        costPerButtonClicked = costPerButtonClicked,
                        costPerDelivered = costPerDelivered,
                        totalAmoutSpent = totalAmoutSpent,
                        totalDelivered = totalDelivered,
                        totalFailed = totalFailed,
                        totalRead = totalRead,
                        totalReplied = totalReplied,
                        totalSent = totalSent
                    };
                }


                return Ok(response);
            }
            catch (Exception ex)
            {
                response.ResponseCode = "02";
                response.ResponseMessage = ex.Message;
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Exception getCampaigns " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok(response);
        }

        [HttpPost]
        [Route("getCampaignAnalyticsById")]
        public async Task<IActionResult> getCampaignAnalyticsById(GetCampaignAnalyticsByIdRequest req)
        {
            Response response = new Response { ResponseCode = "01", ResponseMessage = "Failed" };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();


            try
            {

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _CampaignServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];

                var spResObj = await _CampaignServices.getWhatsappCredentials(req.userid, req.secret);

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.First();

                    if (spResObj1.Id == "Y")
                    {

                        string templates = req.metaTemplateId;

                        long currentTimestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();

                        DateTime todayMidnight = DateTime.Today.AddSeconds(1);
                        long midnightTimestamp = ((DateTimeOffset)todayMidnight).ToUnixTimeSeconds();

                        var requestUrl = "https://graph.facebook.com/v20.0/" + spResObj1.business_acc_id + "/template_analytics?start=" + midnightTimestamp + "&end=" + currentTimestamp + "&granularity=daily&metric_types=cost,clicked,delivered,read,sent&template_ids=[" + templates + "]";
                        var sendGridToken = spResObj1.token;
                        var utilFunction = new WhatsappUtils();
                        var apiResponse = utilFunction.whatsappTemplates(requestUrl, sendGridToken);

                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Campaign getCampaigns " + " User ID: " + 2 + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse);


                        var templatesResponse = JsonConvert.DeserializeObject<GetCampaignAnalyticsMetaResponse>(apiResponse);


                        if (templatesResponse.data != null && templatesResponse.data.Count() > 0)
                        {

                            long totalSent = 0, totalDelivered = 0, totalRead = 0, totalReplied = 0, totalFailed = 0;
                            double totalAmoutSpent = 0, costPerDelivered = 0, costPerButtonClicked = 0;

                            foreach (var datapoint in templatesResponse.data[0].data_points)
                            {
                                totalSent += datapoint.sent;
                                totalDelivered += datapoint.delivered;
                                totalRead += datapoint.read;
                                totalAmoutSpent += datapoint.cost[0].value;
                                costPerDelivered += datapoint.cost[1].value;
                                costPerButtonClicked += datapoint.cost[2].value;
                            }
                            response.ResponseCode = "00";
                            response.ResponseMessage = "Data Fetched Successfully";

                            response.Data = new GetCampaignAnalyticsResponse
                            {
                                costPerButtonClicked = costPerButtonClicked,
                                costPerDelivered = costPerDelivered,
                                totalAmoutSpent = totalAmoutSpent,
                                totalDelivered = totalDelivered,
                                totalFailed = totalFailed,
                                totalRead = totalRead,
                                totalReplied = totalReplied,
                                totalSent = totalSent
                            };
                        }

                    }
                }


                return Ok(response);
            }
            catch (Exception ex)
            {
                response.ResponseCode = "02";
                response.ResponseMessage = ex.Message;
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Exception getCampaigns " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok(response);
        }

        [HttpPost]
        [Route("v1.0/getCampaignAnalytics")]
        public async Task<IActionResult> getCampaignAnalyticsV1(GetCampaignAnalyticsV11Request req)
        {
            Response response = new Response { ResponseCode = "00", ResponseMessage = "SUCCESS" };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();


            try
            {

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _CampaignServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Campaign getContacts " + " User ID: " + clientId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));


                var spResObj = await _CampaignServices.getCampaignAnalyticsV11(req.userid,req.interval);

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Campaign getContacts " + " User ID: " + clientId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(spResObj));


                if (spResObj.Count() > 0)
                {
                    var spResObjList = spResObj.First();

                    var contactList = spResObjList;

                    response.ResponseCode = "00";
                    response.ResponseMessage = "SUCCESS";
                    response.Data = contactList;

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





    }
}







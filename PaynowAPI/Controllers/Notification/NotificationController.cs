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

namespace PaynowAPI.Controllers.Notification
{
    [Route("api/[controller]")]
    [ApiController]
    public class NotificationController : ControllerBase
    {
        public readonly INotification _NotificationServices;
        string controllerName = string.Empty;
        string IpAddress = string.Empty;
        private IHttpContextAccessor _accessor;
        private readonly IOptions<ConfigKeys> _configKeys;

        public UtilFunction utilFunction = new UtilFunction();
        public NotificationController(INotification NotificationServices, IHttpContextAccessor accessor, IOptions<ConfigKeys> configKeys)
        {
            this._NotificationServices = NotificationServices;
            this._accessor = accessor;
            this._configKeys = configKeys;
        }

        [HttpPost]
        [Route("getAllNotificationProviders")]
        public async Task<IActionResult> getAllNotificationProviders(GetAllNotificationProvidersRequest req)
        {
            GetAllNotificationProvidersResponse response = new GetAllNotificationProvidersResponse { status = "1", msg = "Failed", data = new List<GetAllNotificationProvidersItem>() };
            try
            {
                if (ModelState.IsValid)
                {
                    IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                    controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
                    long? userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                    userId = 2;
                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Notification getAllNotificationProviders" + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                    var spResObj = await _NotificationServices.getAllNotificationProviders(req);
                  //  CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Notification getPaymentGatewayCharges" + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(spResObj));

                    if (spResObj.Count() > 0)
                    {
                        response = new GetAllNotificationProvidersResponse { status = "0", msg = "Success", data = spResObj.ToList() };
                    }
                    return Ok(response);
                }
                return BadRequest();
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Exception getAllNotificationProviders " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.Message));
                response = new GetAllNotificationProvidersResponse { status = "1", msg = ex.Message, data = new List<GetAllNotificationProvidersItem>() };
                return Ok(response);
            }
        }

        [HttpPost]
        [Route("saveNotificationProviders")]
        public async Task<IActionResult> saveNotificationProviders(SaveNotificationProvidersRequest req)
        {
            SaveNotificationProvidersResponse response = new SaveNotificationProvidersResponse { status = "1", msg = "Failed", data = new SaveNotificationProvidersItem() };
            try
            {
                if (ModelState.IsValid)
                {
                    IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                    controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
                    long? userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                    userId = 2;
                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Notification getAllNotificationProviders" + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                    var spResObj = await _NotificationServices.saveNotificationProviders(req);
                    //  CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Notification getPaymentGatewayCharges" + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(spResObj));

                    if (spResObj.Count() > 0)
                    {
                        response = new SaveNotificationProvidersResponse { status = "0", msg = "Success", data = spResObj.ToList()[0] };
                    }
                    return Ok(response);
                }
                return BadRequest();
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Exception getAllNotificationProviders " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.Message));
                response = new SaveNotificationProvidersResponse { status = "1", msg = ex.Message, data = new SaveNotificationProvidersItem() };
                return Ok(response);
            }
        }

        [HttpPost]
        [Route("getAllNotificationTemplates")]
        public async Task<IActionResult> getAllNotificationTemplates(GetAllNotificationTemplatesRequest req)
        {
            GetAllNotificationTemplatesResponse response = new GetAllNotificationTemplatesResponse { status = "1", msg = "Failed", data = new List<GetAllNotificationTemplatesItem>() };
            try
            {
                if (ModelState.IsValid)
                {
                    IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                    controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
                    long? userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                    userId = 2;
                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Notification getAllNotificationTemplates" + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                    var spResObj = await _NotificationServices.getAllNotificationTemplates(req);
                   // CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Notification getPaymentGatewayCharges" + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(spResObj));

                    if (spResObj.Count() > 0)
                    {
                        response = new GetAllNotificationTemplatesResponse { status = "0", msg = "Success", data = spResObj.ToList() };
                    }
                    return Ok(response);
                }
                return BadRequest();
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Exception getAllNotificationTemplates " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.Message));
                response = new GetAllNotificationTemplatesResponse { status = "1", msg = ex.Message, data = new List<GetAllNotificationTemplatesItem>() };
                return Ok(response);
            }
        }

        [HttpPost]
        [Route("getAllNotificationLogs")]
        public async Task<IActionResult> getAllNotificationLogs(GetAllNotificationLogsRequest req)
        {
            GetAllNotificationLogsResponse response = new GetAllNotificationLogsResponse { status = "1", msg = "Failed", data = new List<GetAllNotificationLogsItem>() };
            try
            {
                if (ModelState.IsValid)
                {
                    IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                    controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
                    long? userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                    userId = 2;
                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Notification getAllNotificationLogs" + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                    var spResObj = await _NotificationServices.getAllNotificationLogs(req);
                    // CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Notification getPaymentGatewayCharges" + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(spResObj));

                    if (spResObj.Count() > 0)
                    {
                        response = new GetAllNotificationLogsResponse { status = "0", msg = "Success", data = spResObj.ToList() };
                    }
                    return Ok(response);
                }
                return BadRequest();
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Exception getAllNotificationLogs " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.Message));
                response = new GetAllNotificationLogsResponse { status = "1", msg = ex.Message, data = new List<GetAllNotificationLogsItem>() };
                return Ok(response);
            }
        }

        [HttpPost]
        [Route("addNotificationTemplate")]
        public async Task<IActionResult> addNotificationTemplate(AddNotificationTemplateRequest req)
        {
            AddNotificationTemplateResponse response = new AddNotificationTemplateResponse { status = "1", msg = "Failed", data = new AddNotificationTemplateItem() };
            try
            {
                if (ModelState.IsValid)
                {
                    IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                    controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
                    long? userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                    userId = 2;
                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Notification addNotificationTemplate" + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                    var spResObj = await _NotificationServices.addNotificationTemplate(req);
                  //  CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Notification addNotificationTemplate" + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(spResObj));

                    if (spResObj.Count() > 0)
                    {
                        response = new AddNotificationTemplateResponse { status = "0", msg = "Success", data = spResObj.ToList()[0] };

                        if (spResObj.ToList()[0].Id == "Y")
                        {
                            response = new AddNotificationTemplateResponse { status = "0", msg = "Success", data = spResObj.ToList()[0] };
                        }
                        else
                        {
                            response = new AddNotificationTemplateResponse { status = "1", msg = "Failed", data = spResObj.ToList()[0] };
                        }

                    }
                    return Ok(response);
                }
                return BadRequest();
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Exception addNotificationTemplate " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.Message));
                response = new AddNotificationTemplateResponse { status = "1", msg = ex.Message, data = new AddNotificationTemplateItem() };
                return Ok(response);
            }
        }

        [HttpPost]
        [Route("editNotificationTemplate")]
        public async Task<IActionResult> editNotificationTemplate(EditNotificatonTemplateRequest req)
        {
            AddNotificationTemplateResponse response = new AddNotificationTemplateResponse { status = "1", msg = "Failed", data = new AddNotificationTemplateItem() };
            try
            {
                if (ModelState.IsValid)
                {
                    IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                    controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
                    long? userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                    userId = 2;
                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Notification editNotificationTemplate" + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                    var spResObj = await _NotificationServices.editNotificationTemplate(req);
                 //   CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Notification editNotificationTemplate" + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(spResObj));

                    if (spResObj.Count() > 0)
                    {
                        if (spResObj.ToList()[0].Id == "Y")
                        {
                            response = new AddNotificationTemplateResponse { status = "0", msg = "Success", data = spResObj.ToList()[0] };
                        }
                        else
                        {
                            response = new AddNotificationTemplateResponse { status = "1", msg = "Failed", data = spResObj.ToList()[0] };
                        }
                    }
                    return Ok(response);
                }
                return BadRequest();
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Exception editNotificationTemplate " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.Message));
                response = new AddNotificationTemplateResponse { status = "1", msg = ex.Message, data = new AddNotificationTemplateItem() };
                return Ok(response);
            }
        }

        [HttpPost]
        [Route("getAllNotificationChannels")]
        public async Task<IActionResult> getAllNotificationChannels(GetAllNotificationChannelsRequest req)
        {
            GetAllNotificationChannelsResponse response = new GetAllNotificationChannelsResponse { status = "1", msg = "Failed", data = new List<GetAllNotificationChannelsItem>() };
            try
            {
                if (ModelState.IsValid)
                {
                    IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                    controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
                    long? userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                    userId = 2;
                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Notification getAllNotificationLogs" + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                    var spResObj = await _NotificationServices.getAllNotificationChannels(req);
                    // CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Notification getPaymentGatewayCharges" + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(spResObj));

                    if (spResObj.Count() > 0)
                    {
                        response = new GetAllNotificationChannelsResponse { status = "0", msg = "Success", data = spResObj.ToList() };
                    }
                    return Ok(response);
                }
                return BadRequest();
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Exception getAllNotificationLogs " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.Message));
                response = new GetAllNotificationChannelsResponse { status = "1", msg = ex.Message, data = new List<GetAllNotificationChannelsItem>() };
                return Ok(response);
            }
        }

        [HttpPost]
        [Route("getAllNotificationTriggers")]
        public async Task<IActionResult> getAllNotificationTriggers(GetAllNotificationTriggersRequest req)
        {
            GetAllNotificationTriggersResponse response = new GetAllNotificationTriggersResponse { status = "1", msg = "Failed", data = new List<GetAllNotificationTriggersItem>() };
            try
            {
                if (ModelState.IsValid)
                {
                    IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                    controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
                    long? userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                    userId = 2;
                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Notification getAllNotificationLogs" + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                    var spResObj = await _NotificationServices.getAllNotificationTriggers(req);
                    // CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Notification getPaymentGatewayCharges" + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(spResObj));

                    if (spResObj.Count() > 0)
                    {
                        response = new GetAllNotificationTriggersResponse { status = "0", msg = "Success", data = spResObj.ToList() };
                    }
                    return Ok(response);
                }
                return BadRequest();
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Exception getAllNotificationLogs " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.Message));
                response = new GetAllNotificationTriggersResponse { status = "1", msg = ex.Message, data = new List<GetAllNotificationTriggersItem>() };
                return Ok(response);
            }
        }

        [HttpPost]
        [Route("addNotificationTrigger")]
        public async Task<IActionResult> addNotificationTrigger(AddNotificationTriggerRequest req)
        {
            AddNotificationTriggerResponse response = new AddNotificationTriggerResponse { status = "1", msg = "Failed", data = new AddNotificationTriggerItem() };
            try
            {
                if (ModelState.IsValid)
                {
                    IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                    controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
                    long? userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                    userId = 2;
                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Notification editNotificationTemplate" + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                    var spResObj = await _NotificationServices.addNotificationTrigger(req);
                   // CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Notification editNotificationTemplate" + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(spResObj));

                    if (spResObj.Count() > 0)
                    {
                        if (spResObj.ToList()[0].Id == "Y")
                        {
                            response = new AddNotificationTriggerResponse { status = "0", msg = "Success", data = spResObj.ToList()[0] };
                        }
                        else
                        {
                            response = new AddNotificationTriggerResponse { status = "1", msg = "Failed", data = spResObj.ToList()[0] };
                        }
                    }
                    return Ok(response);
                }
                return BadRequest();
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Exception editNotificationTemplate " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.Message));
                response = new AddNotificationTriggerResponse { status = "1", msg = ex.Message, data = new AddNotificationTriggerItem() };
                return Ok(response);
            }
        }

        [HttpPost]
        [Route("editNotificationTrigger")]
        public async Task<IActionResult> editNotificationTrigger(EditNotificationTriggerRequest req)
        {
            EditNotificationTriggerResponse response = new EditNotificationTriggerResponse { status = "1", msg = "Failed", data = new EditNotificationTriggerItem() };
            try
            {
                if (ModelState.IsValid)
                {
                    IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                    controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
                    long? userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                    userId = 2;
                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Notification editNotificationTemplate" + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                    var spResObj = await _NotificationServices.editNotificationTrigger(req);
                 //   CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Notification editNotificationTemplate" + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(spResObj));

                    if (spResObj.Count() > 0)
                    {
                        if (spResObj.ToList()[0].Id == "Y")
                        {
                            response = new EditNotificationTriggerResponse { status = "0", msg = "Success", data = spResObj.ToList()[0] };
                        }
                        else
                        {
                            response = new EditNotificationTriggerResponse { status = "1", msg = "Failed", data = spResObj.ToList()[0] };
                        }
                    }
                    return Ok(response);
                }
                return BadRequest();
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Exception editNotificationTemplate " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.Message));
                response = new EditNotificationTriggerResponse { status = "1", msg = ex.Message, data = new EditNotificationTriggerItem() };
                return Ok(response);
            }
        }

        [HttpPost]
        [Route("getNotificationTemplatesByTriggerName")]
        public async Task<IActionResult> getNotificationTemplatesByTriggerName(GetNotificationTemplatesByTriggerNameRequest req)
        {
            GetNotificationTemplatesByTriggerNameResponse response = new GetNotificationTemplatesByTriggerNameResponse { status = "1", msg = "Failed", data = new List<GetNotificationTemplatesByTriggerNameItem>() };
            try
            {
                if (ModelState.IsValid)
                {
                    IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                    controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
                    long? userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                    userId = 2;
                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Notification getNotificationTemplatesByTriggerName" + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                    var spResObj = await _NotificationServices.getNotificationTemplatesByTriggerName(req);
                   // CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Notification getNotificationTemplatesByTriggerName" + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(spResObj));

                    if (spResObj.Count() > 0)
                    {
                        response = new GetNotificationTemplatesByTriggerNameResponse { status = "0", msg = "Success", data = spResObj.ToList() };
                    }
                    return Ok(response);
                }
                return BadRequest();
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Exception getNotificationTemplatesByTriggerName " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.Message));
                response = new GetNotificationTemplatesByTriggerNameResponse { status = "1", msg = ex.Message, data = new List<GetNotificationTemplatesByTriggerNameItem>() };
                return Ok(response);
            }
        }

        [HttpPost]
        [Route("executeTrigger")]
        public async Task<IActionResult> executeTrigger(GetNotificationTemplatesByTriggerNameRequest req)
        {
            GetNotificationTemplatesByTriggerNameResponse response = new GetNotificationTemplatesByTriggerNameResponse { status = "1", msg = "Failed", data = new List<GetNotificationTemplatesByTriggerNameItem>() };
            try
            {
                if (ModelState.IsValid)
                {
                    IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                    controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
                    long? userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                    userId = 2;
                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Notification getNotificationTemplatesByTriggerName" + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                    var spResObj = await _NotificationServices.executeTrigger(req);
                    // CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Notification getNotificationTemplatesByTriggerName" + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(spResObj));

                    if (spResObj.Count() > 0)
                    {
                        response = new GetNotificationTemplatesByTriggerNameResponse { status = "0", msg = "Success", data = spResObj.ToList() };
                    }
                    return Ok(response);
                }
                return BadRequest();
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Exception getNotificationTemplatesByTriggerName " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.Message));
                response = new GetNotificationTemplatesByTriggerNameResponse { status = "1", msg = ex.Message, data = new List<GetNotificationTemplatesByTriggerNameItem>() };
                return Ok(response);
            }
        }

        [HttpPost]
        [Route("executeTemplate")]
        public async Task<IActionResult> executeTemplate(GetTemplateByIdRequest req)
        {
            ExecuteTemplateResponse response = new ExecuteTemplateResponse { status = "1", msg = "Template Execution Failed", data = new List<ExecuteTemplateItem>() };
            try
            {
                if (ModelState.IsValid)
                {
                    IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                    controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
                    long? userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                    userId = 2;
                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Notification executeTemplate" + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                    var spResObj = await _NotificationServices.executeTemplate(req);
                    // CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Notification getNotificationTemplatesByTriggerName" + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(spResObj));

                    if (spResObj.Count() > 0)
                    {
                        response = new ExecuteTemplateResponse { status = "0", msg = "Template Executed Successfully", data = spResObj.ToList() };
                    }
                    return Ok(response);
                }
                return BadRequest();
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Exception Template Execution Failed " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.Message));
                response = new ExecuteTemplateResponse { status = "1", msg = ex.Message, data = new List<ExecuteTemplateItem>() };
                return Ok(response);
            }
        }





    }
}







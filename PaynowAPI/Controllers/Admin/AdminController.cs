using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using PaynowAPI.BusinessService.Common;
using PaynowAPI.BusinessService.Interfaces;
using PaynowAPI.BusinessService.Interfaces.Flights;
using PaynowAPI.Objects.BBPS.Request;
using PaynowAPI.Objects.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using static PaynowAPI.BusinessService.Common.UtilFunction;
using PaynowAPI.Objects.Response.Email;
using PaynowAPI.Objects.Request.Whatsapp;
using PaynowAPI.Objects.Response.Whatsapp;
using PaynowAPI.BusinessService.Interfaces.Admin;
using PaynowAPI.Objects.Request.Admin;
using PaynowAPI.Objects.Response.Admin;
using Response = PaynowAPI.Objects.Response.Whatsapp.Response;
using PaynowAPI.Objects.Response.Campaign;
using PaynowAPI.Objects.Request.Order;

namespace PaynowAPI.Controllers.Email
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminController : ControllerBase
    {
        public readonly IAdmin _AdminServices;
        public readonly IWhatsapp _WhatsappServices;
        string controllerName = string.Empty;
        string IpAddress = string.Empty;
        private IHttpContextAccessor _accessor;
        private readonly IOptions<ConfigKeys> _configKeys;

        public UtilFunction utilFunction = new UtilFunction();
        public AdminController(IAdmin UserServices, IWhatsapp NotificationServices,IHttpContextAccessor accessor, IOptions<ConfigKeys> configKeys)
        {
            this._AdminServices = UserServices;
            this._WhatsappServices = NotificationServices;
            this._accessor = accessor;
            this._configKeys = configKeys;
        }

        [HttpPost]
        [Route("login")]
        public async Task<IActionResult> adminLogin(AdminLoginRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "02", ResponseMessage = "Failed", Response = null };
            try
            {
                if (ModelState.IsValid)
                {

                    string authHeader = Request.Headers["Authorization"];
                    IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                    var authObj = await _AdminServices.authorization(authHeader, IpAddress);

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
                    string ClientId = Request.Headers["Client-Id"];
                    Random random = new Random();
                    int randomNumber = random.Next(100000, 999999);
                    string otp = randomNumber.ToString();
                    if(req.step=="1")
                        req.otp = otp;
                    var adminLoginObj = await _AdminServices.adminLogin(req.mobile, req.password, req.step, IpAddress, req.otp, req.latitude, req.longitude);

                    if (adminLoginObj.Count() > 0)
                    {
                        var adminLoginObj1 = adminLoginObj.ToList().First();
                        if (adminLoginObj1.Id == "Y")
                        {
                            if (req.step == "1")
                            {

                                if (ClientId == "isancharr")
                                {
                                    string requestUrl = @"https://msg.ociotechnology.com/app/smsapi/index.php?key=367C1A854F2F7C&campaign=0&routeid=61&type=text&contacts=" + req.mobile + "&senderid=ZPMETA&msg=Your one-time code for login is " + req.otp + ". Team Support ZEPMETA&template_id=1707172553669379779";
                                    UtilFunction utilFunction = new UtilFunction();

                                    utilFunction.PostMethod(requestUrl, "", "");
                                }
                                else
                                {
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
        [Route("getUserAccess")]
        public async Task<IActionResult> getUserAccess(AdminUserAccessRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "02", ResponseMessage = "Failed", Response = null };
            try
            {
                if (ModelState.IsValid)
                {

                    string authHeader = Request.Headers["Authorization"];
                    IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                    var authObj = await _AdminServices.authorization(authHeader, IpAddress);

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
                    var menus = new[]
                        {
                            new { menu_id = 1, menu_title = "Dashboard", menu_url = "/admin/home", menu_status = "active", menu_active_icons = "https://bumppy.in/anlook/api/v1/uploads/admin/active/add_blogs.svg", menu_inactive_icons = "https://bumppy.in/anlook/api/v1/uploads/admin/inactive/add_blogs.svg" },
                            new { menu_id = 2, menu_title = "Clients", menu_url = "/admin/Clients", menu_status = "active", menu_active_icons = "https://bumppy.in/anlook/api/v1/uploads/admin/active/client.svg", menu_inactive_icons = "https://bumppy.in/anlook/api/v1/uploads/admin/inactive/client.svg" },
                            new { menu_id = 3, menu_title = "Logs", menu_url = "/admin/Logs", menu_status = "active", menu_active_icons = "https://bumppy.in/anlook/api/v1/uploads/admin/active/logs.svg", menu_inactive_icons = "https://bumppy.in/anlook/api/v1/uploads/admin/inactive/logs.svg" },
                            new { menu_id = 4, menu_title = "Payout", menu_url = "/admin/payout", menu_status = "active", menu_active_icons = "https://bumppy.in/anlook/api/v1/uploads/admin/active/payout.svg", menu_inactive_icons = "https://bumppy.in/anlook/api/v1/uploads/admin/inactive/payout.svg" },
                            new { menu_id = 5, menu_title = "Orders", menu_url = "/admin/orders", menu_status = "active", menu_active_icons = "https://bumppy.in/anlook/api/v1/uploads/admin/active/orders.svg", menu_inactive_icons = "https://bumppy.in/anlook/api/v1/uploads/admin/inactive/orders.svg" },
                            new { menu_id = 6, menu_title = "Add Blog", menu_url = "/admin/Blogs", menu_status = "active", menu_active_icons = "https://bumppy.in/anlook/api/v1/uploads/admin/active/add_blogs.svg", menu_inactive_icons = "https://bumppy.in/anlook/api/v1/uploads/admin/inactive/add_blogs.svg" },
                            new { menu_id = 7, menu_title = "All Blogs", menu_url = "/admin/Allblogs", menu_status = "active", menu_active_icons = "https://bumppy.in/anlook/api/v1/uploads/admin/active/all_blogs.svg", menu_inactive_icons = "https://bumppy.in/anlook/api/v1/uploads/admin/inactive/all_blogs.svg" },
                            new { menu_id = 8, menu_title = "WhatsApp", menu_url = "/admin/WhatsApp", menu_status = "active", menu_active_icons = "https://bumppy.in/anlook/api/v1/uploads/admin/active/whatsapp_client.svg", menu_inactive_icons = "https://bumppy.in/anlook/api/v1/uploads/admin/inactive/whatsapp_client.svg" },
                            new { menu_id = 9, menu_title = "Chats", menu_url = "/admin/AdminChat", menu_status = "active", menu_active_icons = "https://bumppy.in/anlook/api/v1/uploads/admin/active/send.svg", menu_inactive_icons = "https://bumppy.in/anlook/api/v1/uploads/admin/inactive/send.svg" },
                            new { menu_id = 10, menu_title = "Team", menu_url = "/admin/employee", menu_status = "inactive", menu_active_icons = "https://bumppy.in/anlook/api/v1/uploads/admin/active/employee.svg", menu_inactive_icons = "https://bumppy.in/anlook/api/v1/uploads/admin/inactive/employee.svg" }
                        };


                    response.ResponseCode = "00";
                    response.ResponseMessage = "Access Fetched Succesfully";
                    response.Response = menus;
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
        [Route("v1.0/getUserBillingData")]
        public async Task<IActionResult> getUserBillingDataV1(AdminUserAccessRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "02", ResponseMessage = "Failed", Response = null };
            try
            {
                if (ModelState.IsValid)
                {

                    string authHeader = Request.Headers["Authorization"];
                    IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                    var authObj = await _AdminServices.authorization(authHeader, IpAddress);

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
                    var menus = new List<GetUserBillingResponse>()
                        {
                            new GetUserBillingResponse{ id = "A1001", user_name = "Chaafo", billingAmount = "0.0", billingStatus = "Closed", updatedOn = DateTime.Now.ToString() },
                            new GetUserBillingResponse{ id = "A1031", user_name = "Anlook", billingAmount = "51.2", billingStatus = "Pending", updatedOn = DateTime.Now.ToString() },
                            new GetUserBillingResponse{ id = "A1021", user_name = "Kwality Veg", billingAmount = "948.28", billingStatus = "Pending", updatedOn = DateTime.Now.ToString() },
                             new GetUserBillingResponse{ id = "A1056", user_name = "Handi Highway Dining", billingAmount = "2005.43", billingStatus = "Pending", updatedOn = DateTime.Now.ToString() }
                        };


                    response.ResponseCode = "00";
                    response.ResponseMessage = "SUCCESS";
                    response.Response = menus;
                    return Ok(response);
                }
                return BadRequest(response);
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Exception sendOtp " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.Message));
                response.ResponseMessage = ex.Message;
                return Ok(response);
            }
        }

        [HttpPost]
        [Route("v1.0/getBillingData")]
        public async Task<IActionResult> getBillingDataV1(GetBillingDataRequest req)
        {
            Response response = new Response { ResponseCode = "01", ResponseMessage = "Failed" };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();


            try
            {

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _WhatsappServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];

                var spResObj = await _WhatsappServices.getWhatsappCredentials(req.userid, "");

                if (spResObj.Count() > 0)
                {

                    var spResObj1 = spResObj.First();

                    if (spResObj1.Id == "Y")
                    {
                        var utilFunction = new UtilFunction();
                        var utilFunction2 = new WhatsappUtils();
                        var sendGridToken = spResObj1.token;

                        DateTime dateTime = DateTime.UtcNow; // Use UTC time
                        long unixTimestamp = ((DateTimeOffset)dateTime).ToUnixTimeSeconds();

                        var requestUrl = "https://graph.facebook.com/v18.0/"+ spResObj1.business_acc_id+ "/conversation_analytics?metric=conversation_cost_by_category&start=1709534103&end=" + unixTimestamp + "&access_token=" + sendGridToken + "&granularity=DAILY";

                        var analytics = utilFunction2.whatsappTemplates(requestUrl, sendGridToken);

                        // CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Exception getCampaigns " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));


                        var analyticsData = JsonConvert.DeserializeObject<WhatsappAnalyticsMetaResponse>(analytics);
                        double cost = 0;
                        var dataPoints = new List<WhatsappAnalyticsMetaDataPoint2>();
                        if (analyticsData.data != null && analyticsData.data.Count() > 0 && analyticsData.data[0].data_points.Count() > 0)
                        {
                            dataPoints = analyticsData.data[0].data_points.Select(e =>
                            {
                                return new WhatsappAnalyticsMetaDataPoint2
                                {
                                    end = utilFunction.unixToTimeStamp(e.end),
                                    start = utilFunction.unixToTimeStamp(e.start),
                                    conversation = e.conversation,
                                    cost = cost
                                };
                            }).ToList();

                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " DATA POINTS " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(dataPoints));

                            foreach (var d in analyticsData.data[0].data_points)
                            {
                                cost += (d.cost);
                            }
                        }

                        // cost = (cost * 1.2);

                        var spInsertObj = await _WhatsappServices.getWhatsappMessagesStatusLogs(req.userid, req.interval);

                        if (spInsertObj.Count() > 0)
                        {
                            var whatsappLogs = spInsertObj.ToList();

                            long totalSent = 0, totalDelivered = 0, totalRead = 0, totalReplied = 0, totalFailed = 0, sentOnNetwork = 0, interested = 0, notInterested = 0, failed = 0, totalMessagesShoot = 0;
                            double totalAmoutSpent = 0, costPerDelivered = 0.84, costPerButtonClicked = 2.35;

                            foreach (var datapoint in whatsappLogs)
                            {
                                if (datapoint.status == "read")
                                {
                                    sentOnNetwork += 1;
                                    totalRead += 1;
                                    totalAmoutSpent += 0.84;
                                    totalMessagesShoot += 1;
                                }
                                else if (datapoint.status == "delivered")
                                {
                                    sentOnNetwork += 1;
                                    totalDelivered += 1;
                                    totalAmoutSpent += 0.84;
                                    totalMessagesShoot += 1;
                                }
                                else if (datapoint.status == "sent")
                                {
                                    sentOnNetwork += 1;
                                    totalSent += 1;
                                    totalAmoutSpent += 0.84;
                                    totalMessagesShoot += 1;
                                }
                                else if (datapoint.status == "responded")
                                {
                                    sentOnNetwork += 1;
                                    interested += 1;
                                    totalReplied += 1;
                                    totalAmoutSpent += 0.84;
                                    totalMessagesShoot += 1;
                                }
                                else if (datapoint.status == "failed")
                                {
                                    sentOnNetwork += 1;
                                    failed += 1;
                                    totalAmoutSpent += 0.84;
                                    totalMessagesShoot += 1;
                                }
                            }

                            double successRate = 100;
                            if (totalMessagesShoot > 0)
                            {
                                successRate = ((totalMessagesShoot - failed) / totalMessagesShoot) * 100;
                            }

                            string successRateString = Convert.ToString(successRate) + "%";

                            var groupedList = whatsappLogs.GroupBy(m => m.template_name)
                             .Select(g => new WhatsappMessagesLogStatusItemResponse2
                             {
                                 id = g.First().id,
                                 category = g.First().category,
                                 template_name = g.First().template_name,
                                 logs = g.Select(m => new WhatsappMessagesLogStatusItemResponse3
                                 {
                                     id = m.id,
                                     contact = m.contact,
                                     indate = m.indate,
                                     status = m.status

                                 }).ToList()
                             }).ToList();

                            var campaignWise = new List<WhatsappMessagesLogStatusItemResponse>();

                            foreach (var template in groupedList)
                            {
                                long totalSent1 = 0, totalDelivered1 = 0, totalRead1 = 0, totalReplied1 = 0, totalFailed1 = 0, sentOnNetwork1 = 0, interested1 = 0, notInterested1 = 0, failed1 = 0, totalMessagesShoot1 = 0;
                                double totalAmoutSpent1 = 0, costPerDelivered1 = 0.84, costPerButtonClicked1 = 2.35;

                                foreach (var datapoint in template.logs)
                                {
                                    if (datapoint.status == "read")
                                    {
                                        sentOnNetwork1 += 1;
                                        totalRead1 += 1;
                                        totalAmoutSpent1 += 0.84;
                                        totalMessagesShoot1 += 1;
                                    }
                                    else if (datapoint.status == "delivered")
                                    {
                                        sentOnNetwork1 += 1;
                                        totalDelivered1 += 1;
                                        totalAmoutSpent1 += 0.84;
                                        totalMessagesShoot1 += 1;
                                    }
                                    else if (datapoint.status == "sent")
                                    {
                                        sentOnNetwork1 += 1;
                                        totalSent1 += 1;
                                        totalAmoutSpent1 += 0.84;
                                        totalMessagesShoot1 += 1;
                                    }
                                    else if (datapoint.status == "responded")
                                    {
                                        sentOnNetwork1 += 1;
                                        interested1 += 1;
                                        totalReplied1 += 1;
                                        totalAmoutSpent1 += 0.84;
                                        totalMessagesShoot1 += 1;
                                    }
                                    else if (datapoint.status == "failed")
                                    {
                                        sentOnNetwork1 += 1;
                                        failed1 += 1;
                                        totalAmoutSpent1 += 0.84;
                                        // totalMessagesShoot1 += 1;
                                    }
                                }
                                double successRate1 = 100;
                                if (totalMessagesShoot1 > 0)
                                {
                                    successRate1 = ((totalMessagesShoot1 - failed1) / totalMessagesShoot1) * 100;
                                }

                                double costPerMessage = 0;

                                if (totalMessagesShoot1 > 0)
                                {
                                    costPerMessage = totalAmoutSpent / totalMessagesShoot1;
                                }

                                string successRateString1 = Convert.ToString(successRate1) + "%";
                                campaignWise.Add(new WhatsappMessagesLogStatusItemResponse
                                {
                                    id = template.id,
                                    campaignName = template.template_name,
                                    failed = Convert.ToString(failed1),
                                    interested = Convert.ToString(interested1),
                                    sentOnNetwork = Convert.ToString(sentOnNetwork1),
                                    successRate = successRateString1,
                                    totalAmoutSpent = Convert.ToString(totalAmoutSpent1),
                                    totalDelivered = Convert.ToString(totalDelivered1),
                                    totalFailed = Convert.ToString(totalFailed1),
                                    totalMessagesShoot = Convert.ToString(totalMessagesShoot1),
                                    totalRead = Convert.ToString(totalRead1),
                                    totalReplied = Convert.ToString(totalReplied1),
                                    totalSent = Convert.ToString(totalSent1),
                                    costPerMessage = Convert.ToString(costPerMessage)
                                });
                            }

                            double averageCost = 0;

                            if (totalMessagesShoot > 0)
                            {
                                averageCost = cost / totalMessagesShoot;
                            }


                            var insights = new GetBillingDataAdminResponse
                            {
                                totalCost = Convert.ToString(cost),
                                totalMessages = Convert.ToString(totalMessagesShoot),
                                activeCampaigns = Convert.ToString(groupedList.Count()),
                                averageCost = Convert.ToString(averageCost),
                                successRate = successRateString,
                                campaignWise = campaignWise,
                                dayWise = dataPoints
                            };

                            response.ResponseCode = "00";
                            response.ResponseMessage = "Billing Data Fetched Successfully";
                            response.Data = insights;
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
        [Route("v1.0/getTemplateInsights")]
        public async Task<IActionResult> getTemplateInsightsV1(GetBillingDataRequest2 req)
        {
            Response response = new Response { ResponseCode = "01", ResponseMessage = "Failed" };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();


            try
            {

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _WhatsappServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];

                var spResObj = await _WhatsappServices.getWhatsappCredentials(req.userid, "");

                if (spResObj.Count() > 0)
                {

                    var spResObj1 = spResObj.First();

                    if (spResObj1.Id == "Y")
                    {
                        var utilFunction = new UtilFunction();
                        var utilFunction2 = new WhatsappUtils();
                        var sendGridToken = spResObj1.token;

                        var requestUrl = "https://graph.facebook.com/v17.0/" + spResObj1.business_acc_id + "/message_templates";

                        var apiResponse = utilFunction2.whatsappTemplates(requestUrl, sendGridToken);

                        var templatesResponse = JsonConvert.DeserializeObject<GetTemplatesApiResponse>(apiResponse);

                        if (templatesResponse.data.Count() > 0)
                        {
                            string templateId = "";

                            foreach(var temp in templatesResponse.data)
                            {
                                if (temp.name == req.templateId)
                                {
                                    templateId = temp.id;
                                }
                                
                            }

                            DateTime dateTime = DateTime.UtcNow; // Use UTC time
                            long end = ((DateTimeOffset)dateTime).ToUnixTimeSeconds();

                            DateTime previousMonthDate = dateTime.AddMonths(-1);

                            long start = ((DateTimeOffset)previousMonthDate).ToUnixTimeSeconds();

                            requestUrl = "https://graph.facebook.com/v20.0/" + spResObj1.business_acc_id + "/template_analytics?start=" + start + "&end=" + end + "&granularity=daily&metric_types=cost,clicked,delivered,read,sent&template_ids=[" + templateId + "]";

                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " ANALYTICS " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + requestUrl);

                            var analytics = utilFunction2.whatsappTemplates(requestUrl, sendGridToken);

                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " ANALYTICS " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + analytics);


                            var analyticsData = JsonConvert.DeserializeObject<GetCampaignAnalyticsMetaResponse>(analytics);
                            double cost = 0;
                            var dataPoints = new List<WhatsappAnalyticsMetaDataPoint3>();
                            if (analyticsData.data != null && analyticsData.data.Count() > 0 && analyticsData.data[0].data_points.Count() > 0)
                            {
                                dataPoints = analyticsData.data[0].data_points.Select(e =>
                                {
                                    return new WhatsappAnalyticsMetaDataPoint3
                                    {
                                        end = utilFunction.unixToTimeStamp(e.end),
                                        start = utilFunction.unixToTimeStamp(e.start),
                                        read = e.read,
                                        cost = cost,
                                        sent = e.sent,
                                        delivered = e.delivered,
                                        template_id = e.template_id,
                                        // conversation = e.con
                                    };
                                }).ToList();

                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " DATA POINTS " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(dataPoints));

                            }

                            response.ResponseCode = "00";
                            response.ResponseMessage = "Insights Fetched Successfully";
                            response.Data = dataPoints;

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
        [Route("getUserAccessV1")]
        public async Task<IActionResult> getUserAccessV1(AdminUserAccessRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "02", ResponseMessage = "Failed", Response = null };
            try
            {
                if (ModelState.IsValid)
                {

                    string authHeader = Request.Headers["Authorization"];
                    IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                    var authObj = await _AdminServices.authorization(authHeader, IpAddress);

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

                    var adminLoginObj = await _AdminServices.getUserAccessV1(req.userid);

                    if (adminLoginObj.Count() > 0)
                    {
                        var spResObjList = adminLoginObj.ToList();

                        var groupedList = spResObjList.GroupBy(m => m.pk_menu_id)
                       .Select(g => new AdminAccessSPResponse1
                       {
                           id = g.First().id,
                           menu_icon = g.First().menu_icon,
                           menu_title = g.First().menu_title,
                           menu_type = g.First().menu_type,
                           menu_url = g.First().menu_url,
                           pk_menu_id = g.First().pk_menu_id,
                           pk_submenu_id = g.First().pk_submenu_id,
                           submenus = g.Select(m => new AdminAccessSPResponse2
                           {
                               id = m.id,
                               submenu_icon = m.submenu_icon,
                               submenu_title = m.submenu_title,
                               submenu_url = m.submenu_url

                           }).ToList()
                       }).ToList();

                        response.ResponseCode = "00";
                        response.ResponseMessage = "Access Fetched Successfully";
                        response.Response = groupedList;
                    }
                    // response.Response = menus;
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
        [Route("getAllClientList")]
        public async Task<IActionResult> getAllClientList(GetAllClientListRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "02", ResponseMessage = "No Data Found", Response = null };
            try
            {
                if (ModelState.IsValid)
                {

                    string authHeader = Request.Headers["Authorization"];
                    IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                    var authObj = await _AdminServices.authorization(authHeader, IpAddress);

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

                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "payment validateOtp" + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                    
                    await _AdminServices.adminActivity(req.userid, "GET USER LIST", IpAddress, req.latitude, req.longitude);

                    var adminLoginObj = await _AdminServices.getAllClients(req.userid);

                    if (adminLoginObj.Count() > 0)
                    {
                        var adminLoginObj1 = adminLoginObj.ToList();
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
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Exception sendOtp " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.Message));
                response.ResponseMessage = ex.Message;
                return Ok(response);
            }
        }

        [HttpPost]
        [Route("getAllClientsCatalogueOrders")]
        public async Task<IActionResult> getCatalogOrders(AllClientsCatalogueOrdersRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Orders Not Found", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {
                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " getCatalogOrders " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                var userName = User.Identity?.Name;

                await _AdminServices.adminActivity(req.adminId, "GET USER LIST", IpAddress, req.latitude, req.longitude);

                string commaSeparatedStatuses = String.Join(",", req.statuses);
                var spResObj = await _AdminServices.getAllClientsCatalogueOrders(req.userid, commaSeparatedStatuses, req.fromdate, req.todate);

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.ToList();

                    AllClientsCatalogueOrdersSPResponse orderObj = new AllClientsCatalogueOrdersSPResponse();

                    var orders = orderObj.toOrderList(spResObj1);

                    response.ResponseCode = "00";
                    response.ResponseMessage = "Orders Fetched Successfully";
                    response.Response = orders;

                }
                return Ok(response);
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " getCatalogOrders " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                response.ResponseMessage = ex.Message;

            }
            return Ok(response);
        }



        [HttpPost]
        [Route("client/activateClient")]
        public async Task<IActionResult> activateClient(AcivateClientRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "02", ResponseMessage = "No Data Found", Response = null };
            try
            {
                if (ModelState.IsValid)
                {

                    string authHeader = Request.Headers["Authorization"];
                    IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                    var authObj = await _AdminServices.authorization(authHeader, IpAddress);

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

                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "ADMIN activateClient" + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));

                    string activity = "activated client " + req.userid;
                    await _AdminServices.adminActivity(req.adminId, activity, IpAddress, req.latitude, req.longitude);

                    var adminClientUpdateObj = await _AdminServices.changeClientDetails(req.userid,"activate","","","");

                    if (adminClientUpdateObj.Count() > 0)
                    {
                        var adminClientUpdateObj1 = adminClientUpdateObj.First();
                        if (adminClientUpdateObj1.Id == "Y")
                        {
                            response.ResponseCode = "00";
                        }
                       
                        response.ResponseMessage = adminClientUpdateObj1.Message;
                        response.Response = adminClientUpdateObj1;
                    }
                    return Ok(response);
                }
                return BadRequest();
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Exception activateClient " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.Message));
                response.ResponseMessage = ex.Message;
                return Ok(response);
            }
        }
        [HttpPost]
        [Route("client/deactivateClient")]
        public async Task<IActionResult> deactivateClient(AcivateClientRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "02", ResponseMessage = "No Data Found", Response = null };
            try
            {
                if (ModelState.IsValid)
                {

                    string authHeader = Request.Headers["Authorization"];
                    IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                    var authObj = await _AdminServices.authorization(authHeader, IpAddress);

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

                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "ADMIN activateClient" + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                    string activity = "deactivated client " + req.userid;
                    await _AdminServices.adminActivity(req.adminId, activity, IpAddress, req.latitude, req.longitude);

                    var adminClientUpdateObj = await _AdminServices.changeClientDetails(req.userid, "deactivate", "", "", "");

                    if (adminClientUpdateObj.Count() > 0)
                    {
                        var adminClientUpdateObj1 = adminClientUpdateObj.First();
                        if (adminClientUpdateObj1.Id == "Y")
                        {
                            response.ResponseCode = "00";
                        }

                        response.ResponseMessage = adminClientUpdateObj1.Message;
                        response.Response = adminClientUpdateObj1;
                    }
                    return Ok(response);
                }
                return BadRequest();
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Exception activateClient " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.Message));
                response.ResponseMessage = ex.Message;
                return Ok(response);
            }
        }

        [HttpPost]
        [Route("client/configureWhatsappCredentials")]
        public async Task<IActionResult> configureWhatsappCredentials(ConfigureWhatsappCredentialsRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "02", ResponseMessage = "No Data Found", Response = null };
            try
            {
                if (ModelState.IsValid)
                {

                    string authHeader = Request.Headers["Authorization"];
                    IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                    var authObj = await _AdminServices.authorization(authHeader, IpAddress);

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

                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "ADMIN activateClient" + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                    string activity = "configure whatsapp credentials for client " + req.userid;
                    await _AdminServices.adminActivity(req.adminId, activity, IpAddress, req.latitude, req.longitude);

                    var adminClientCredentialsConfigureObj = await _AdminServices.configureWhatsappCredentials(req.userid,req.appId,req.businessAccId,req.token,req.phoneNoId);

                    if (adminClientCredentialsConfigureObj.Count() > 0)
                    {
                        var adminClientCredentialsConfigureObj1 = adminClientCredentialsConfigureObj.First();
                        if (adminClientCredentialsConfigureObj1.Id == "Y")
                        {
                            response.ResponseCode = "00";
                        }

                        response.ResponseMessage = adminClientCredentialsConfigureObj1.Message;
                        response.Response = adminClientCredentialsConfigureObj1;
                    }
                    return Ok(response);
                }
                return BadRequest();
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Exception activateClient " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.Message));
                response.ResponseMessage = ex.Message;
                return Ok(response);
            }
        }

        [HttpPost]
        [Route("orders/changeOrderStatus")]
        public async Task<IActionResult> changeOrderStatus(ChangeOrderStatusRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "02", ResponseMessage = "No Data Found", Response = null };
            try
            {
                if (ModelState.IsValid)
                {

                    string authHeader = Request.Headers["Authorization"];
                    IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                    var authObj = await _AdminServices.authorization(authHeader, IpAddress);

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

                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "ADMIN activateClient" + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                    string activity = "changed order status for order with orderid " + req.orderid +" to " + req.status;
                    await _AdminServices.adminActivity(req.adminId, activity, IpAddress, req.latitude, req.longitude);

                    var adminClientCredentialsConfigureObj = await _AdminServices.changeOrderStatus(req.userid, req.orderid, req.status);

                    if (adminClientCredentialsConfigureObj.Count() > 0)
                    {
                        var adminClientCredentialsConfigureObj1 = adminClientCredentialsConfigureObj.First();
                        if (adminClientCredentialsConfigureObj1.Id == "Y")
                        {
                            response.ResponseCode = "00";
                        }

                        response.ResponseMessage = adminClientCredentialsConfigureObj1.Message;
                        response.Response = adminClientCredentialsConfigureObj1;
                    }
                    return Ok(response);
                }
                return BadRequest();
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Exception activateClient " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.Message));
                response.ResponseMessage = ex.Message;
                return Ok(response);
            }
        }

        [HttpPost]
        [Route("getAllPayoutList")]
        public async Task<IActionResult> getAllPayoutList(GetAllPayoutsAdminReportRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "02", ResponseMessage = "No Transactions Found", Response = null };
            try
            {
                if (ModelState.IsValid)
                {

                    string authHeader = Request.Headers["Authorization"];
                    IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                    var authObj = await _AdminServices.authorization(authHeader, IpAddress);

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

                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "payment payout list" + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));

                    await _AdminServices.adminActivity(req.adminId, "GET PAYOUT LIST", IpAddress,"", "");

                    var adminLoginObj = await _AdminServices.getAllPayoutsAdmin(req.userid,req.fromDate , req.toDate);
                    var adminAnalyticsObj = await _AdminServices.getAllPayoutsAnalyticsAdmin(req.userid,req.fromDate , req.toDate);

                    if (adminLoginObj.Count() > 0)
                    {
                        
                        var adminLoginObj1 = adminLoginObj.ToList();
                        var resObj = new GetAllPayoutsAnalyticsAdminResponse {report = adminLoginObj1 };
                        if (adminAnalyticsObj.Count() > 0)
                        {
                            resObj.analytics = adminAnalyticsObj.First();
                        }
                        response.ResponseCode = "00";
                        response.ResponseMessage = "SUCCESS";
                        response.Response = resObj;
                    }
                    return Ok(response);
                }
                return BadRequest();
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Exception payout list " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                response.ResponseMessage = ex.Message;
                return Ok(response);
            }
        }

        [HttpPost]
        [Route("getDashboardAnalytics")]
        public async Task<IActionResult> getDashboardAnalytics(GetDashboardAnaltyticsRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "02", ResponseMessage = "No Transactions Found", Response = null };
            try
            {
                if (ModelState.IsValid)
                {

                    string authHeader = Request.Headers["Authorization"];
                    IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                    var authObj = await _AdminServices.authorization(authHeader, IpAddress);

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

                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "payment payout list" + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));

                    await _AdminServices.adminActivity(req.adminId, "GET PAYOUT LIST", IpAddress, "", "");

                    var adminLoginObj = await _AdminServices.getDashboardAnalyticsAdmin(req.userid, req.interval);

                    if (adminLoginObj.Count() > 0)
                    {

                        var adminLoginObj1 = adminLoginObj.First();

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
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Exception payout list " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                response.ResponseMessage = ex.Message;
                return Ok(response);
            }
        }

        [HttpPost]
        [Route("getAllWhatsappLogs")]
        public async Task<IActionResult> getAllWhatsappLogs(GetAllWhatsappLogsAdminRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Logs Not Found", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
            try
            {
                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _AdminServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];

                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var userName = User.Identity?.Name;


                var spResObj = await _AdminServices.getAllWhatsappLogs(req.adminId, req.fromDate, req.toDate);

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.ToList();

                    response.ResponseCode = "00";
                    response.ResponseMessage = "Logs Fetched Successfully";
                    response.Response = spResObj1;
                }



                return Ok(response);
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " EXCEPTION getCatalogItems " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok();
        }

        [HttpPost]
        [Route("getTransactionsReport")]
        public async Task<IActionResult> getTransactionsReport(GetTransactionsReportAdminRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Tranactions Not Found", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {
                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " getTransactionsReport " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                var userName = User.Identity?.Name;

                if (req.pageIndex == null)
                {
                    req.pageIndex = "1";
                }
                if (req.recordPerPage == null)
                {
                    req.recordPerPage = "100";
                }

                var spResObj = await _AdminServices.getAllTransactionsReport(req.userid, req.fromDate, req.toDate,req.pageIndex,req.recordPerPage);

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.ToList();

                    var report = new List<GetAllTransactionReportSPResponse>();
                    var emojiUtility = new EmojiUtility();
                    foreach (var e in spResObj1)
                    {
                        string custName = emojiUtility.restoreemoji(e.customer_name);

                        e.customer_name = custName;
                        report.Add(e);
                    }

                    response.ResponseCode = "00";
                    response.ResponseMessage = "Transactions Fetched Successfully";
                    response.Response = report;

                }
                return Ok(response);
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " getTransactionsReport " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                response.ResponseMessage = ex.Message;

            }
            return Ok(response);
        }

        [HttpPost]
        [Route("v1.0/updateSettlementConfigurations")]
        public async Task<IActionResult> updateSettlementConfigurationsV1(UpdateSettlementConfigurationRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Failed", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _AdminServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];

                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " UPDATE SETTLEMENT CONFIGURATION " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                var userName = User.Identity?.Name;

                var spResObj = await _AdminServices.updateSettlementConfigurationV1(req.userid, req.adminId, req.settlementCycle, req.settlementDay);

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
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "EXCEPTION UPDATE SETTLEMENT CONFIGURATION " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                response.ResponseMessage = ex.Message;

            }
            return Ok(response);
        }

        [HttpPost]
        [Route("v1.0/getSettlementReport")]
        public async Task<IActionResult> getSettlementReportV1(GetSettlementReportRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Tranactions Not Found", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {
                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " getTransactionsReport " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                var userName = User.Identity?.Name;

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _AdminServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];


                var spResObj = await _AdminServices.getSettlementReportV1(req.userid, req.fromDate, req.toDate);

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.ToList();

                    var report = new List<GetSettlementReportSPResponse>();
                    var emojiUtility = new EmojiUtility();
                    foreach(var e in spResObj1)
                    {
                        string custName = emojiUtility.restoreemoji(e.customer_name);

                        e.customer_name = custName;
                        report.Add(e);
                    }

                    response.ResponseCode = "00";
                    response.ResponseMessage = "Settlements Fetched Successfully";
                    response.Response = report;

                }
                return Ok(response);
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " getTransactionsReport " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                response.ResponseMessage = ex.Message;

            }
            return Ok(response);
        }

        [HttpPost]
        [Route("v1.0/processSettlement")]
        public async Task<IActionResult> processSettlementV1(ProcessSettlementRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Tranactions Not Found", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {
                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " getTransactionsReport " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                var userName = User.Identity?.Name;

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _AdminServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];


                var spResObj = await _AdminServices.processSettlementV1(req.userid, req.fromDate, req.toDate);

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.First();

                    if(spResObj1.Id == "Y")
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
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " getTransactionsReport " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                response.ResponseMessage = ex.Message;

            }
            return Ok(response);
        }

        [HttpPost]
        [Route("v1.0/getProcessedSettlements")]
        public async Task<IActionResult> getProcessedSettlementsV1(GetProcessedSettlementReportRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Settlements Not Found", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {
                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " getTransactionsReport " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                var userName = User.Identity?.Name;

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _AdminServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];


                var spResObj = await _AdminServices.getProcessedSettlementsV1(req.userid, req.fromDate, req.toDate);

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
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " getTransactionsReport " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                response.ResponseMessage = ex.Message;

            }
            return Ok(response);
        }



    }
}







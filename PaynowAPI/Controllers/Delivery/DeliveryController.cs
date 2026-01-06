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
using PaynowAPI.BusinessService.Interfaces.Order;
using PaynowAPI.Objects.Request.Order;
using PaynowAPI.Objects.Response.Order;
using PaynowAPI.Objects.Request.PayPal;
using PaynowAPI.Objects.Response.PayPal;
using PaynowAPI.Objects.Request.Transactions;
using PaynowAPI.Objects.Response.Transactions;
using PaynowAPI.Objects.Request.Meta;
using PaynowAPI.Objects.Request.Delivery;
using PaynowAPI.Objects.Response.Delivery;

namespace PaynowAPI.Controllers.Email
{
    [Route("api/[controller]")]
    [ApiController]
    public class DeliveryController : ControllerBase
    {
        public readonly IOrder _OrderServices;
        public readonly IWhatsapp _WhatsappServices;
        private readonly WebSocketManager _webSocketManager;
        string controllerName = string.Empty;
        string IpAddress = string.Empty;
        private IHttpContextAccessor _accessor;
        private readonly IOptions<ConfigKeys> _configKeys;

        public UtilFunction utilFunction = new UtilFunction();
        public DeliveryController(IOrder UserServices, IWhatsapp WhatsappServices, WebSocketManager webSocketManager, IHttpContextAccessor accessor, IOptions<ConfigKeys> configKeys)
        {
            this._OrderServices = UserServices;
            this._WhatsappServices = WhatsappServices;
            this._webSocketManager = webSocketManager;
            this._accessor = accessor;
            this._configKeys = configKeys;
        }


        [HttpPost]
        [Route("v1.0/notifyDriver")]
        public async Task<IActionResult> notifyDriverV1(NotifyDriverRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Delivery Person Assignment Failed", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
            try
            {

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _OrderServices.authorization(authHeader, IpAddress);

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " DELIVERY ASSIGNMENT REQUEST " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(authObj));


                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];


                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var userName = User.Identity?.Name;

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " DELIVERY ASSIGNMENT REQUEST " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                // 3350 / 12 food is ready
                var updatePendingOrdersSPRes = await _OrderServices.updatePendingOrders(req.orderId, req.orderStatus, "notify_delivery_partner");

                if (updatePendingOrdersSPRes.Count() > 0)
                {
                    var updatePendingOrdersSPRes1 = updatePendingOrdersSPRes.First();
                    if (updatePendingOrdersSPRes1.Id == "Y")
                    {

                        // string requestUrl = "https://chaafo.com/driver/api/insertTask?change_type=status&change_value=" + req.orderStatus + "&api_key=788a0242c32bd3a6eb47b52bf9fe0f5c&task_id=" + req.orderId;
                        // string requestUrl2 = "https://chaafo.com/driver/api/insertTask?change_type=merchant_order_status&change_value=" + req.orderStatus + "&api_key=788a0242c32bd3a6eb47b52bf9fe0f5c&task_id=" + req.orderId;
                        string requestUrl3 = "https://api.packky.com/api/Task/v1.0/changeTaskStatus";

                        var utilFunction = new UtilFunction();

                        // var apiResponse = utilFunction.GetMethod(requestUrl);
                        // var apiResponse2 = utilFunction.GetMethod(requestUrl2);

                        var chargeTaskStatusRequest = new ChangeTaskStatusPackkyRequest
                        {
                            driverId = "",
                            status = req.orderStatus,
                            taskId = req.orderId
                        };

                        string chargeTaskStatusPayload = JsonConvert.SerializeObject(chargeTaskStatusRequest);

                        var chargeTaskStatusResponse = utilFunction.PostMethod(requestUrl3, "cGFja2t5QGdtYWlsLmNvbTpaOTBMVE8zNFJUTlFHVDQ5TENJWVJWVFhKRVJaVEtYOA==",chargeTaskStatusPayload);

                        var changeTaskStatusDecodedResponse = JsonConvert.DeserializeObject<ChangeTaskStatusPackyyAPIResponse>(chargeTaskStatusResponse);

                        if (changeTaskStatusDecodedResponse.responseCode == "00")
                        {
                            response.ResponseCode = "00";
                            response.ResponseMessage = "SUCCESS";
                        }
                        // SEND RECEIPT
                        if(req.orderStatus=="food is ready")
                        {
                            var data = await _OrderServices.getReceiptDetailsV1(req.orderId, "whatsapp");
                            if (data.Count() > 0)
                            {
                                GetOrderReceiptDetailsV1SPResponse util = data.First();
                                var data2 = await _OrderServices.getReceiptDetailsItemsV1(req.orderId, "whatsapp");
                                var items = data2.ToList();

                                GetOrderReceiptDetailsV1SPResponse util2 = new GetOrderReceiptDetailsV1SPResponse();

                                var apiRequest = util2.toSendReceiptDetails(util, items);

                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "REQUEST GENERATE WHATSAPP RECEIPT " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(apiRequest));

                                var payload = JsonConvert.SerializeObject(apiRequest);

                                var apiResponse = utilFunction.PostMethod("https://bumppy.in/anlook/api/v1/generateReceiptImage.php", "", payload);

                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "RESPONSE GENERATE WHATSAPP RECEIPT " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse);


                                var apiResponseDecoded = JsonConvert.DeserializeObject<SendWhatsappReceiptAPIResponse>(apiResponse);

                                if (apiResponseDecoded.image_url != null && apiResponseDecoded.image_url != "")
                                {
                                    var spResObj = await _WhatsappServices.getWhatsappCredentials(util.userid, "");

                                    if (spResObj.Count() > 0)
                                    {
                                        var spResObj1 = spResObj.First();

                                        if (spResObj1.Id == "Y")
                                        {

                                            string mobile = util.custMobile;
                                            // RECEIPT ON CUSTOMER

                                            SendImageMetaRequest sendImageMetaRequest = new SendImageMetaRequest
                                            {
                                                image = new SendImageMetaImage
                                                {
                                                    caption = "Order Receipt",
                                                    link = apiResponseDecoded.image_url
                                                },
                                                messaging_product = "whatsapp",
                                                recipient_type = "individual",
                                                to = mobile,
                                                type = "image"
                                            };

                                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "REQUEST META SEND WHATSAPP RECEIPT " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(sendImageMetaRequest));


                                            var sendImageMetaRequestPayload = JsonConvert.SerializeObject(sendImageMetaRequest);

                                            var utilFunction2 = new WhatsappUtils();
                                            var requestUrl = "https://graph.facebook.com/v17.0/" + spResObj1.phone_no_id + "/messages";
                                            var sendGridToken = spResObj1.token;
                                            var apiResponse2 = utilFunction2.sendMessage(requestUrl, sendGridToken, sendImageMetaRequestPayload);

                                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "RESPONSE META SEND WHATSAPP RECEIPT " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse2);

                                            await _WhatsappServices.orderMessagesCountV1(spResObj1.phone_no_id, util.custMobile);
                                            try
                                            {
                                                var saveConversationDbResponse = await _WhatsappServices.insertWhatsappConversationV3(spResObj1.phone_no_id, mobile, apiResponseDecoded.image_url, "" /* responseObj.messages[0].id */, "1", "image", "");

                                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " SAVE CONVERSATION SEND MEDIA " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(saveConversationDbResponse));
                                            }
                                            catch (Exception ex2)
                                            {
                                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " EXCEPTION SEND MEDIA " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex2.ToString()));
                                            }

                                            response.ResponseCode = "00";
                                            response.ResponseMessage = "Receipt Sent Successfully";
                                            response.Response = apiResponse;

                                            return Ok(response);
                                        }
                                        return Ok(response);
                                    }
                                }

                                var receiptDetails = util.toReceiptDetails(items);
                                response.ResponseCode = "00";
                                response.ResponseMessage = "SUCCESS";
                                response.Response = receiptDetails;
                            }
                        }

                        // SEND RECEIPT

                        // var apiResponseDecoded = JsonConvert.DeserializeObject<NotifyDriverPeckkyResponse>(apiResponse);
                        /*
                        if (Convert.ToString(apiResponseDecoded.code) == "1")
                        {
                            response.ResponseCode = "00";
                            response.ResponseMessage = "SUCCESS";
                        }
                        else
                        {

                            response.ResponseCode = "02";
                            response.ResponseMessage = "Failed to update status";
                        }
                        */
                    }
                    else
                    {
                        response.ResponseCode = "02";
                        response.ResponseMessage = updatePendingOrdersSPRes1.Message;
                    }
                }


                return Ok(response);
            }
            catch (Exception ex)
            {
                response.ResponseMessage = ex.Message;

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " EXCEPTION DELIVERY ASSIGNMENT " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok(response);
        }

        [HttpGet]
        [Route("v1.0/driverStatusCron")]
        public async Task<IActionResult> driverStatusCron()
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Nothing to Update", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
            try
            {

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();

                var getPendingOrdersSPRes = await _OrderServices.getPendingOrders("paid");

                if (getPendingOrdersSPRes.Count() > 0)
                {
                    var pendingOrders = getPendingOrdersSPRes.ToList();
                    var utilFunction = new UtilFunction();
                    foreach (var order in pendingOrders)
                    {
                        string orderStatusCheckUrl = "https://chaafo.com/driver/api/flutter_TaskDetailsByOrderId?order_id="+order.order_id+"&api_key=788a0242c32bd3a6eb47b52bf9fe0f5c&token=b2db4c402abb5bdb78c9c4ff0525b9ae&device_platform=Android&device_id=8b5c5187b2ced8cb&app_version=1.7.1&_=1653315422234";

                        var apiResponse = utilFunction.GetMethod(orderStatusCheckUrl);

                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " DELIVERY DETAILS " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse);

                        var apiResponseDecoded = JsonConvert.DeserializeObject<GetDriverOrderDetailsResponse>(apiResponse);

                        
                        if (Convert.ToString(apiResponseDecoded.code) == "1")
                        {
                            response.ResponseCode = "00";
                            response.ResponseMessage = "SUCCESS";

                            if(apiResponseDecoded.details!= null)
                            {
                                var updatePendingOrdersSPRes = await _OrderServices.updatePendingOrders(order.order_id, apiResponseDecoded.details.order_status, "delivery_partner");

                                var updatePendingOrdersSPRes1 = updatePendingOrdersSPRes.First();

                                if (updatePendingOrdersSPRes1.Id == "Y")
                                {
                                    if (apiResponseDecoded.details.order_status == "assigned")
                                    {
                                        await _webSocketManager.SendMessageToRoom(apiResponseDecoded.details.device_id, "System", "New Order Assigned");

                                        var userIdNew = order.userid;

                                        await _webSocketManager.SendMessageToRoom(userIdNew + "_order_update_master_v1", "System", "Order with OrderId #" + order.order_id + " Assigned to Delivery Person "+ apiResponseDecoded.details.driver_name);

                                        var spResObj = await _WhatsappServices.getWhatsappCredentials(updatePendingOrdersSPRes1.Extra, "");

                                        if (spResObj.Count() > 0)
                                        {
                                            var spCredentialsObj1 = spResObj.First();
                                            var requestUrl = "https://graph.facebook.com/v17.0/" + spCredentialsObj1.phone_no_id + "/messages";
                                            var sendGridToken = spCredentialsObj1.token;

                                            string message = $"🚚 Update on your order!\n" +
                                                          $"Order ID: {apiResponseDecoded.details.order_id}\n" +
                                                          $"A delivery partner has been assigned to your order.\n" +
                                                          $"Delivery Partner: {apiResponseDecoded.details.driver_name}\n" +
                                                          $"Contact Number: {apiResponseDecoded.details.driver_phone}\n" +
                                                          $"We’ll notify you once your meal is ready for delivery. Stay tuned!";

                                           var apiRequest2 = new SendInstantMessageAPIRequest
                                            {
                                                messaging_product = "whatsapp",
                                                recipient_type = "individual",
                                                text = new SendInstantMessageAPIRequest.SendInstantMessageAPIText
                                                {
                                                    body = message,
                                                    preview_url = true,
                                                },
                                                to = apiResponseDecoded.details.contact_number,
                                                type = "text"
                                            };

                                            var payload = JsonConvert.SerializeObject(apiRequest2);
                                            var utilFunction2 = new WhatsappUtils();
                                            var apiResponse2 = utilFunction2.sendMessage(requestUrl, sendGridToken, payload);
                                        }

                                        var updatePendingOrdersSPRes2 = await _OrderServices.updateDeliveryPartnerDetailsV1(order.order_id,"packky", apiResponseDecoded.details.order_status, apiResponseDecoded.details.driver_name, apiResponseDecoded.details.driver_phone);
                                    }
                                    else if(apiResponseDecoded.details.order_status == "successful")
                                    {
                                        var userIdNew = order.userid;

                                        await _webSocketManager.SendMessageToRoom(userIdNew + "_order_update_master_v1", "System", "Order with OrderId #" + order.order_id + " Has been completed");

                                    }
                                    else if (apiResponseDecoded.details.order_status == "acknowledged")
                                    {
                                        var userIdNew = order.userid;

                                        await _webSocketManager.SendMessageToRoom(userIdNew + "_order_update_master_v1", "System", "Order with OrderId #" + order.order_id + " Has been acknowledged");

                                    }

                                }

                                
                            }
                            
                        }
                    }
                }

                return Ok(response);
            }
            catch (Exception ex)
            {
                response.ResponseMessage = ex.Message;

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " EXCEPTION DELIVERY ASSIGNMENT " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok(response);
        }

        [HttpGet]
        [Route("v2.0/driverStatusCron")]
        public async Task<IActionResult> driverStatusCron2()
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Nothing to Update", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
            try
            {

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();

                var getPendingOrdersSPRes = await _OrderServices.getPendingOrders("paid");

                if (getPendingOrdersSPRes.Count() > 0)
                {
                    var pendingOrders = getPendingOrdersSPRes.ToList();
                    var utilFunction = new UtilFunction();
                    foreach (var order in pendingOrders)
                    {
                        string orderStatusCheckUrl = "https://api.packky.com/api/Task/v1.0/getTaskDetailsByOrderId";

                        var orderStatusCheckRequest = new GetTaskDetailsByOrderIdRequest { 
                            orderId = order.order_id
                        };

                        string orderStatusCheckPayload = JsonConvert.SerializeObject(orderStatusCheckRequest);
                        var apiResponse = utilFunction.PostMethod(orderStatusCheckUrl, "cGFja2t5QGdtYWlsLmNvbTpaOTBMVE8zNFJUTlFHVDQ5TENJWVJWVFhKRVJaVEtYOA==", orderStatusCheckPayload);

                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " DELIVERY DETAILS " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse);

                        var apiResponseDecoded = JsonConvert.DeserializeObject<GetTaskDetailsByOrderIdResponse>(apiResponse);


                        if (Convert.ToString(apiResponseDecoded.responseCode) == "00")
                        {
                            response.ResponseCode = "00";
                            response.ResponseMessage = "SUCCESS";

                            if (apiResponseDecoded.data != null)
                            {
                                var updatePendingOrdersSPRes = await _OrderServices.updatePendingOrders(order.order_id, apiResponseDecoded.data.status, "delivery_partner");

                                var updatePendingOrdersSPRes1 = updatePendingOrdersSPRes.First();

                                if (updatePendingOrdersSPRes1.Id == "Y" || (apiResponseDecoded.data.status == "assigned" && apiResponseDecoded.data.driver_mobile != updatePendingOrdersSPRes1.Extra))
                                {
                                    if (apiResponseDecoded.data.status == "assigned")
                                    {
                                        await _webSocketManager.SendMessageToRoom(apiResponseDecoded.data.device_id, "System", "New Order Assigned");

                                        var userIdNew = order.userid;

                                        await _webSocketManager.SendMessageToRoom(userIdNew + "_order_update_master_v1", "System", "Order with OrderId #" + order.order_id + " Assigned to Delivery Person " + apiResponseDecoded.data.driver_name);

                                        var spResObj = await _WhatsappServices.getWhatsappCredentials(updatePendingOrdersSPRes1.Extra, "");

                                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " DELIVERY STATUS CRON GET CREDENTIALS " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(spResObj));


                                        if (spResObj.Count() > 0)
                                        {
                                            var spCredentialsObj1 = spResObj.First();
                                            var requestUrl = "https://graph.facebook.com/v17.0/" + spCredentialsObj1.phone_no_id + "/messages";
                                            var sendGridToken = spCredentialsObj1.token;

                                            string message = $"🚚 Update on your order!\n" +
                                                          $"Order ID: {apiResponseDecoded.data.order_id}\n" +
                                                          $"A delivery partner has been assigned to your order.\n" +
                                                          $"Delivery Partner: {apiResponseDecoded.data.driver_name}\n" +
                                                          $"Contact Number: {apiResponseDecoded.data.driver_mobile}\n" +
                                                          $"We’ll notify you once your meal is ready for delivery. Stay tuned!";

                                            var apiRequest2 = new SendInstantMessageAPIRequest
                                            {
                                                messaging_product = "whatsapp",
                                                recipient_type = "individual",
                                                text = new SendInstantMessageAPIRequest.SendInstantMessageAPIText
                                                {
                                                    body = message,
                                                    preview_url = true,
                                                },
                                                to = apiResponseDecoded.data.contact_number,
                                                type = "text"
                                            };

                                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " DELIVERY STATUS CRON META REQUEST " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(apiRequest2));


                                            var payload = JsonConvert.SerializeObject(apiRequest2);
                                            var utilFunction2 = new WhatsappUtils();
                                            var apiResponse2 = utilFunction2.sendMessage(requestUrl, sendGridToken, payload);

                                            var orderMessageCountSPRes = await _WhatsappServices.orderMessagesCountV1(spCredentialsObj1.phone_no_id, apiResponseDecoded.data.contact_number);

                                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " DELIVERY STATUS CRON META RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse2);

                                        }

                                        var updatePendingOrdersSPRes2 = await _OrderServices.updateDeliveryPartnerDetailsV1(order.order_id, "packky", apiResponseDecoded.data.status, apiResponseDecoded.data.driver_name, apiResponseDecoded.data.driver_mobile);
                                    }
                                    else if (apiResponseDecoded.data.status == "successful")
                                    {
                                        var userIdNew = order.userid;

                                        await _webSocketManager.SendMessageToRoom(userIdNew + "_order_update_master_v1", "System", "Order with OrderId #" + order.order_id + " Has been completed");

                                    }
                                    else if (apiResponseDecoded.data.status == "acknowledged")
                                    {
                                        var userIdNew = order.userid;

                                        await _webSocketManager.SendMessageToRoom(userIdNew + "_order_update_master_v1", "System", "Order with OrderId #" + order.order_id + " Has been acknowledged");

                                    }

                                }


                            }

                        }
                    }
                }

                return Ok(response);
            }
            catch (Exception ex)
            {
                response.ResponseMessage = ex.Message;

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " EXCEPTION DELIVERY ASSIGNMENT " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok(response);
        }

        [HttpPost]
        [Route("v1.0/Packky/deliveryWebhook")]
        public async Task<IActionResult> deliveryWebhookPackky(DeliveryWebhookRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Delivery Person Assignment Failed", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
            try
            {

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _OrderServices.authorization(authHeader, IpAddress);

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " DELIVERY ASSIGNMENT REQUEST " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(authObj));


                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];


                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var userName = User.Identity?.Name;

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " DELIVERY ASSIGNMENT REQUEST " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));

                var updatePendingOrdersSPRes = await _OrderServices.updatePendingOrders(req.orderId, req.deliveryStatus, "delivery_partner_webhook");

                var updatePendingOrdersSPRes1 = updatePendingOrdersSPRes.First();

                if (updatePendingOrdersSPRes1.Id == "Y" || (req.deliveryStatus == "assigned" && req.deliveryPerson.mobile != updatePendingOrdersSPRes1.Extra))
                {
                    if (req.deliveryStatus == "assigned")
                    {
                        // await _webSocketManager.SendMessageToRoom(apiResponseDecoded.data.device_id, "System", "New Order Assigned");

                        var userIdNew = req.storeId;

                        await _webSocketManager.SendMessageToRoom(userIdNew + "_order_update_master_v1", "System", "Order with OrderId #" + req.orderId + " Assigned to Delivery Person " + req.deliveryPerson.name);

                        var spResObj = await _WhatsappServices.getWhatsappCredentials(updatePendingOrdersSPRes1.Extra, "");

                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " DELIVERY STATUS CRON GET CREDENTIALS " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(spResObj));


                        if (spResObj.Count() > 0)
                        {
                            var spCredentialsObj1 = spResObj.First();
                            var requestUrl = "https://graph.facebook.com/v17.0/" + spCredentialsObj1.phone_no_id + "/messages";
                            var sendGridToken = spCredentialsObj1.token;

                            string message = $"🚚 Update on your order!\n" +
                                          $"Order ID: {req.orderId}\n" +
                                          $"A delivery partner has been assigned to your order.\n" +
                                          $"Delivery Partner: {req.deliveryPerson.name}\n" +
                                          $"Contact Number: {req.deliveryPerson.mobile}\n" +
                                          $"We’ll notify you once your meal is ready for delivery. Stay tuned!";

                            var apiRequest2 = new SendInstantMessageAPIRequest
                            {
                                messaging_product = "whatsapp",
                                recipient_type = "individual",
                                text = new SendInstantMessageAPIRequest.SendInstantMessageAPIText
                                {
                                    body = message,
                                    preview_url = true,
                                },
                                to = req.receiverInfo.mobile,
                                type = "text"
                            };

                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " DELIVERY STATUS CRON META REQUEST " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(apiRequest2));


                            var payload = JsonConvert.SerializeObject(apiRequest2);
                            var utilFunction2 = new WhatsappUtils();
                            var apiResponse2 = utilFunction2.sendMessage(requestUrl, sendGridToken, payload);

                            var orderMessageCountSPRes = await _WhatsappServices.orderMessagesCountV1(spCredentialsObj1.phone_no_id, req.receiverInfo.mobile);

                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " DELIVERY STATUS CRON META RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse2);

                        }

                        var updatePendingOrdersSPRes2 = await _OrderServices.updateDeliveryPartnerDetailsV1(req.orderId, "packky", req.deliveryStatus, req.deliveryPerson.name, req.deliveryPerson.mobile);
                    }
                    else if (req.deliveryStatus == "successful")
                    {  
                        var userIdNew = req.storeId;

                        await _webSocketManager.SendMessageToRoom(userIdNew + "_order_update_master_v1", "System", "Order with OrderId #" + req.orderId + " Has been completed");

                        var updatePendingOrdersSPRes2 = await _OrderServices.updateDeliveryPartnerDetailsV1(req.orderId, "packky", req.deliveryStatus, req.deliveryPerson.name, req.deliveryPerson.mobile);

                    }
                    else if (req.deliveryStatus == "acknowledged")
                    {
                        var userIdNew = req.storeId;

                        await _webSocketManager.SendMessageToRoom(userIdNew + "_order_update_master_v1", "System", "Order with OrderId #" + req.orderId + " Has been acknowledged");

                        var updatePendingOrdersSPRes2 = await _OrderServices.updateDeliveryPartnerDetailsV1(req.orderId, "packky", req.deliveryStatus, req.deliveryPerson.name, req.deliveryPerson.mobile);

                    }

                }




                return Ok(response);
            }
            catch (Exception ex)
            {
                response.ResponseMessage = ex.Message;

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " EXCEPTION DELIVERY ASSIGNMENT " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok(response);
        }

    }
}







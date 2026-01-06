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
using System.Security.Cryptography;
using System.Text;

namespace PaynowAPI.Controllers.Email
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        public readonly IOrder _OrderServices;
        public readonly IWhatsapp _WhatsappServices;
        private readonly WebSocketManager _webSocketManager;
        string controllerName = string.Empty;
        string IpAddress = string.Empty;
        private IHttpContextAccessor _accessor;
        private readonly IOptions<ConfigKeys> _configKeys;

        // private string applicationBaseUrl = "https://uat.anlook.com";
        // private string applicationBaseUrl = "https://payin.shreedevs.com";
        private string applicationBaseUrl = "https://api.anlook.com";

        public UtilFunction utilFunction = new UtilFunction();
        public OrderController(IOrder UserServices, IWhatsapp WhatsappServices, WebSocketManager webSocketManager, IHttpContextAccessor accessor, IOptions<ConfigKeys> configKeys)
        {
            this._OrderServices = UserServices;
            this._WhatsappServices = WhatsappServices;
            this._webSocketManager = webSocketManager;
            this._accessor = accessor;
            this._configKeys = configKeys;
        }

        public static string GetMd5Hash(string input)
        {
            using (MD5 md5 = MD5.Create())
            {
                byte[] inputBytes = Encoding.UTF8.GetBytes(input);
                byte[] hashBytes = md5.ComputeHash(inputBytes);

                // Convert byte array to hex string
                StringBuilder sb = new StringBuilder();
                for (int i = 0; i < hashBytes.Length; i++)
                {
                    sb.Append(hashBytes[i].ToString("x2")); // "x2" = lowercase hex
                }
                return sb.ToString();
            }
        }

        [HttpPost]
        [Route("v1.0/test")]
        public async Task<IActionResult> testV1(GetOrdersDataRequest req)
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

                DateTime utcNow = DateTime.UtcNow;

                response.Response = utcNow;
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
        [Route("generatePaymentIntent")]
        public async Task<IActionResult> generatePaymentIntent(GeneratePaymentIntentRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Payment Link Failure", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
            try
            {

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _OrderServices.authorization(authHeader, IpAddress);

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

                var orderUtils = new OrderUtils();
          
                var spResObj = await _OrderServices.generatePaymentLink(req.userid, req.orderId);

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.First();
                    string userIdNew = req.userid;
                    await _webSocketManager.SendMessageToRoom(userIdNew +"_order_room_v1", "System", "New Order Received");
                    await _webSocketManager.SendMessageToRoom("anlook_issues_v1", "System", "New Order Received");


                    if (spResObj1.Id == "Y")
                    {
                        var paramArr = spResObj1.Extra.Split("|");
                        var orderAmount = paramArr[0];
                        var phoneNumberId = paramArr[1];
                        var metaToken = paramArr[2];
                        var courtyCode = paramArr[3];
                        var gatewayID = paramArr[4];
                        var orderId = paramArr[5];
                        var gatewayAuth = paramArr[6];
                        var gatewayClient = paramArr[7];
                        var deliveryFee = paramArr[8];
                        var totalAmount = paramArr[9];
                        var payAmount = paramArr[10];
                        var discount = paramArr[11];
                        var payAmountFinal = paramArr[12];
                        var couponCodeDiscount = paramArr[13];
                        var couponCode = paramArr[14];
                        var loyaltyPointsOff = paramArr[15];
                        var virtualAccount = paramArr[16];
                        var deliveryDistance = paramArr[17];
                        var orderTaxPayable = paramArr[18];

                        /*
                        if (req.custMobile=="919168805979" || req.custMobile == "919168805979" || req.custMobile.StartsWith("1"))
                        {
                            gatewayID = "PAYPAL";
                            courtyCode = "US";
                        }
                        */

                        if (gatewayID == "BUMPPY")
                        {




                            if (virtualAccount == "")
                            {
                                UtilFunction utilFunction = new UtilFunction();
                                var requestUrl = "https://apitranxt.paynnow.com/api/Account/Login";
                                var reqBody = new PaynnowLoginRequest
                                {
                                    email = "support@anlook.com",
                                    password = "lnk3CsCtnfViLhV@2JZ"
                                };

                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " GENERATE PAYMENT LINK PAYNNOW LOGIN REQUEST " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(reqBody));


                                String jsonPayload = JsonConvert.SerializeObject(reqBody);

                                string jsonResponse = utilFunction.PostMethod2(requestUrl, "", jsonPayload);

                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " GENERATE PAYMENT LINK PAYNNOW LOGIN RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(jsonResponse));

                                var apiResponse = JsonConvert.DeserializeObject<PaynnowLoginResponse>(jsonResponse);

                                if (apiResponse.accessToken != null)
                                {
                                    // var requestUrlVirtual = "https://apitranxt.paynnow.com/api/VirtualInfo/CreateVirtualAccount";
                                    var requestUrlVirtual = "https://apitranxt.paynnow.com/api/VirtualInfo/CreateVirtualAccountNew";


                                    /*
                                    var reqBodyVirtual = new GetWalletRechargeVirtualAPIRequest2
                                    {
                                        aadharNo = "602949137215",
                                        // accountNo = "1939104000032300",
                                        beneficiaryName = "Anlook",
                                        // ifscCode = "IBKL0001939",
                                        mobileNo = req.custMobile,
                                        // modeallowed = "IMPS",
                                        panNo = "KWNPS3415Q"

                                    };

                                    */

                                    var reqBodyVirtual = new GetWalletRechargeVirtualAPIRequest
                                    {
                                        aadharNo = "602949137215",
                                        accountNo = "1939104000032300",
                                        beneficiaryName = "Anlook",
                                        ifscCode = "IBKL0001939",
                                        mobileNo = req.custMobile,
                                        modeallowed = "IMPS",
                                        panNo = "KWNPS3415Q"

                                    };

                                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " GENERATE PAYMENT LINK PAYNNOW VIRTUAL ACCOUNT REQUEST URL " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(requestUrlVirtual));
                                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " GENERATE PAYMENT LINK PAYNNOW VIRTUAL ACCOUNT REQUEST " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(reqBodyVirtual));


                                    string jsonPayloadForVirtual = JsonConvert.SerializeObject(reqBodyVirtual);

                                    string jsonResponseForVirtual = utilFunction.PostMethod1(requestUrlVirtual, apiResponse.accessToken, jsonPayloadForVirtual);

                                    var apiResponseForVirtual = JsonConvert.DeserializeObject<GetWalletRechargeVirtualAPIResponse>(jsonResponseForVirtual);

                                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " GENERATE PAYMENT LINK PAYNNOW VIRTUAL ACCOUNT RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(apiResponseForVirtual));
                                    if (apiResponseForVirtual.status == 200)
                                    {
                                        decimal subtotal = Convert.ToDecimal(orderAmount);
                                        // decimal deliveryFee = 19.00M;
                                        decimal taxes = Convert.ToDecimal(orderTaxPayable);
                                        decimal otherFees = 0.0M;
                                        // decimal total = subtotal + Convert.ToDecimal(deliveryFee) + taxes + otherFees - Convert.ToDecimal(discount);
                                        decimal total = subtotal + Convert.ToDecimal(deliveryFee) + taxes + otherFees - Convert.ToDecimal(discount) - Convert.ToDecimal(couponCodeDiscount) - Convert.ToDecimal(loyaltyPointsOff);

                                        var virtualName = "ANLOOK";
                                        var virtualId = apiResponseForVirtual.data.accountno + "@yesbankltd";
                                        var link = "upi://pay?pa=" + virtualId + "&tn=" + apiResponseForVirtual.data.accountno + "&am=" + total + "&mam=" + total + "&pn=" + virtualName + "&mode=16&mc=7322&tr=" + req.orderId;
                                        // string upiintent = apiResponseDecoded.upiIntent;


                                        //  https://graph.facebook.com/v17.0/114303904624110/messages
                                        var requestWaUrl = "https://graph.facebook.com/v17.0/" + phoneNumberId + "/messages";
                                        var sendGridToken = metaToken;


                                        var apiRequest = new GeneratePaymentQRCodeRequest
                                        {
                                            order_id = req.orderId,
                                            upi = link,
                                            userid = req.userid
                                        };

                                        var qrGenerationPayload = JsonConvert.SerializeObject(apiRequest);

                                        UtilFunction util = new UtilFunction();

                                        var qrGenerationResponse = util.PostMethod("https://bumppy.in/anlook/api/v1/generateQrCode.php", "", qrGenerationPayload);

                                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " GENERATE PAYMENT QR CODE RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + qrGenerationResponse);

                                        var qrGenerationResponseDecoded = JsonConvert.DeserializeObject<GeneratePaymentQRCodeResponse>(qrGenerationResponse);

                                        var qrLink = "";
                                        if (qrGenerationResponseDecoded.status == "00")
                                        {
                                            qrLink = qrGenerationResponseDecoded.data;
                                            SendImageMetaRequest sendImageMetaRequest2 = new SendImageMetaRequest
                                            {
                                                image = new SendImageMetaImage
                                                {
                                                    caption = "Payment QR Code",
                                                    link = qrGenerationResponseDecoded.data
                                                },
                                                messaging_product = "whatsapp",
                                                recipient_type = "individual",
                                                to = req.custMobile,
                                                type = "image"
                                            };

                                            var utilFunction2 = new WhatsappUtils();
                                            var sendImageMetaRequestPayload2 = JsonConvert.SerializeObject(sendImageMetaRequest2);
                                            // var apiResponse3 = utilFunction2.sendMessage(requestWaUrl, sendGridToken, sendImageMetaRequestPayload2);

                                            try
                                            {
                                                var saveConversationDbResponse = await _WhatsappServices.insertWhatsappConversationV3(phoneNumberId, req.custMobile, qrGenerationResponseDecoded.data, "" /* responseObj.messages[0].id */, "1", "image", "");

                                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " SAVE CONVERSATION SEND MEDIA " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(saveConversationDbResponse));
                                            }
                                            catch (Exception ex2)
                                            {
                                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " EXCEPTION SEND MEDIA " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex2.ToString()));
                                            }

                                            // CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " GENERATE PAYMENT QR CODE RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse3);
                                        }

                                        // var link = upiintent;
                                        response.ResponseCode = "00";
                                        response.ResponseMessage = "PAYMENT LINK SEND SUCCESSFULLY";
                                        response.Response = new GeneratePaymentIntentResponse
                                        {
                                            paymentLink = link,
                                        };
                                
                                        string orderSummary = orderUtils.createOrderSummary(discount, couponCode, subtotal, couponCodeDiscount, loyaltyPointsOff, deliveryFee, deliveryDistance, taxes, total, orderId);

                                        var payload = orderUtils.createPaymentLinkPayload(req.custMobile, orderSummary, qrLink, link);
                                        var whatsappUtilFunction = new WhatsappUtils();
                                        var messageResponse = whatsappUtilFunction.sendMessage(requestWaUrl, sendGridToken, payload);

                                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " PHONEPE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(messageResponse));

                                        var spUpdateResObj = await _OrderServices.updatePaymentLink(req.userid, req.orderId, apiResponseForVirtual.data.accountno, apiResponseForVirtual.data.ifsccode, link);

                                        var messageToSave = WhatsappUtils.RemoveEmojis(orderSummary);

                                        await _OrderServices.insertWhatsappConversationV3(phoneNumberId, req.custMobile, messageToSave, "", "1", "text", "");

                                        await _OrderServices.insertWhatsappConversationV3(phoneNumberId, req.custMobile, "Pay Now", "", "1", "button", "");
                                        if (req.custMobile.Length < 11)
                                        {
                                            req.custMobile = "91" + req.custMobile;
                                        }
                                        await _WhatsappServices.orderMessagesCountV1(phoneNumberId, req.custMobile);
                                        await _WhatsappServices.orderMessagesCountV1(phoneNumberId, req.custMobile);
                                    }
                                }
                            }
                            else
                            {
                                decimal subtotal = Convert.ToDecimal(orderAmount);
                                // decimal deliveryFee = 19.00M;
                                decimal taxes = 0.0M;
                                decimal otherFees = 0.0M;
                                // decimal total = subtotal + Convert.ToDecimal(deliveryFee) + taxes + otherFees - Convert.ToDecimal(discount);
                                decimal total = subtotal + Convert.ToDecimal(deliveryFee) + taxes + otherFees - Convert.ToDecimal(discount) - Convert.ToDecimal(couponCodeDiscount) - Convert.ToDecimal(loyaltyPointsOff);

                                var virtualName = "ANLOOK";
                                var virtualId = virtualAccount + "@yesbankltd";
                                var link = "upi://pay?pa=" + virtualId + "&tn=" + virtualAccount + "&am=" + total + "&mam=" + total + "&pn=" + virtualName + "&mode=16&mc=7322&tr=" + req.orderId;
                                // string upiintent = apiResponseDecoded.upiIntent;


                                //  https://graph.facebook.com/v17.0/114303904624110/messages
                                var requestWaUrl = "https://graph.facebook.com/v17.0/" + phoneNumberId + "/messages";
                                var sendGridToken = metaToken;


                                var apiRequest = new GeneratePaymentQRCodeRequest
                                {
                                    order_id = req.orderId,
                                    upi = link,
                                    userid = req.userid
                                };

                                var qrGenerationPayload = JsonConvert.SerializeObject(apiRequest);

                                UtilFunction util = new UtilFunction();

                                var qrGenerationResponse = util.PostMethod("https://bumppy.in/anlook/api/v1/generateQrCode.php", "", qrGenerationPayload);

                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " GENERATE PAYMENT QR CODE RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + qrGenerationResponse);

                                var qrGenerationResponseDecoded = JsonConvert.DeserializeObject<GeneratePaymentQRCodeResponse>(qrGenerationResponse);
                                var qrLink = "";
                                if (qrGenerationResponseDecoded.status == "00")
                                {
                                    qrLink = qrGenerationResponseDecoded.data;
                                    SendImageMetaRequest sendImageMetaRequest2 = new SendImageMetaRequest
                                    {
                                        image = new SendImageMetaImage
                                        {
                                            caption = "Payment QR Code",
                                            link = qrGenerationResponseDecoded.data
                                        },
                                        messaging_product = "whatsapp",
                                        recipient_type = "individual",
                                        to = req.custMobile,
                                        type = "image"
                                    };

                                    var utilFunction2 = new WhatsappUtils();
                                    var sendImageMetaRequestPayload2 = JsonConvert.SerializeObject(sendImageMetaRequest2);
                                    // var apiResponse3 = utilFunction2.sendMessage(requestWaUrl, sendGridToken, sendImageMetaRequestPayload2);

                                    try
                                    {
                                        var saveConversationDbResponse = await _WhatsappServices.insertWhatsappConversationV3(phoneNumberId, req.custMobile, qrGenerationResponseDecoded.data, "" /* responseObj.messages[0].id */, "1", "image", "");

                                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " SAVE CONVERSATION SEND MEDIA " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(saveConversationDbResponse));
                                    }
                                    catch (Exception ex2)
                                    {
                                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " EXCEPTION SEND MEDIA " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex2.ToString()));
                                    }

                                    // CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " GENERATE PAYMENT QR CODE RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse3);
                                }

                                // var link = upiintent;
                                response.ResponseCode = "00";
                                response.ResponseMessage = "PAYMENT LINK SEND SUCCESSFULLY";
                                response.Response = new GeneratePaymentIntentResponse
                                {
                                    paymentLink = link,
                                };


                                string orderSummary = orderUtils.createOrderSummary(discount, couponCode, subtotal, couponCodeDiscount, loyaltyPointsOff, deliveryFee, deliveryDistance, taxes, total, orderId);



                                var payload = orderUtils.createPaymentLinkPayload(req.custMobile, orderSummary, qrLink, link);
                                var whatsappUtilFunction = new WhatsappUtils();
                                var messageResponse = whatsappUtilFunction.sendMessage(requestWaUrl, sendGridToken, payload);

                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " PHONEPE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(messageResponse));

                                // var spUpdateResObj = await _OrderServices.updatePaymentLink(req.userid, req.orderId, apiResponseForVirtual.data.accountno, apiResponseForVirtual.data.ifsccode, link);

                                var messageToSave = WhatsappUtils.RemoveEmojis(orderSummary);

                                await _OrderServices.insertWhatsappConversationV3(phoneNumberId, req.custMobile, messageToSave, "", "1", "text", "");

                                await _OrderServices.insertWhatsappConversationV3(phoneNumberId, req.custMobile, "Pay Now", "", "1", "button", "");
                                if (req.custMobile.Length < 11)
                                {
                                    req.custMobile = "91" + req.custMobile;
                                }
                                await _WhatsappServices.orderMessagesCountV1(phoneNumberId, req.custMobile);
                                await _WhatsappServices.orderMessagesCountV1(phoneNumberId, req.custMobile);
                            }



                        }
                        else if (gatewayID == "BUMPPY2")
                        {




                            if (virtualAccount == "")
                            {
                                UtilFunction utilFunction = new UtilFunction();
                                var requestUrl = "https://apitranxt.paynnow.com/api/Account/Login";
                                var reqBody = new PaynnowLoginRequest
                                {
                                    email = "support@anlook.com",
                                    password = "lnk3CsCtnfViLhV@2JZ"
                                };

                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " GENERATE PAYMENT LINK PAYNNOW LOGIN REQUEST " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(reqBody));


                                String jsonPayload = JsonConvert.SerializeObject(reqBody);

                                string jsonResponse = utilFunction.PostMethod2(requestUrl, "", jsonPayload);

                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " GENERATE PAYMENT LINK PAYNNOW LOGIN RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(jsonResponse));

                                var apiResponse = JsonConvert.DeserializeObject<PaynnowLoginResponse>(jsonResponse);

                                if (apiResponse.accessToken != null)
                                {
                                    var requestUrlVirtual = "https://apitranxt.paynnow.com/api/VirtualInfo/CreateVirtualAccount";
                                    // var requestUrlVirtual = "https://apitranxt.paynnow.com/api/VirtualInfo/CreateVirtualAccountNew";


                               
                                    var reqBodyVirtual = new GetWalletRechargeVirtualAPIRequest2
                                    {
                                        aadharNo = "602949137215",
                                        // accountNo = "1939104000032300",
                                        beneficiaryName = "Anlook",
                                        // ifscCode = "IBKL0001939",
                                        mobileNo = req.custMobile,
                                        // modeallowed = "IMPS",
                                        panNo = "KWNPS3415Q"

                                    };


                                    /*
                                   var reqBodyVirtual = new GetWalletRechargeVirtualAPIRequest
                                   {
                                       aadharNo = "602949137215",
                                       accountNo = "1939104000032300",
                                       beneficiaryName = "Anlook",
                                       ifscCode = "IBKL0001939",
                                       mobileNo = req.custMobile,
                                       modeallowed = "IMPS",
                                       panNo = "KWNPS3415Q"

                                   };

                                       */

                                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " GENERATE PAYMENT LINK PAYNNOW VIRTUAL ACCOUNT REQUEST URL " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(requestUrlVirtual));
                                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " GENERATE PAYMENT LINK PAYNNOW VIRTUAL ACCOUNT REQUEST " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(reqBodyVirtual));


                                    string jsonPayloadForVirtual = JsonConvert.SerializeObject(reqBodyVirtual);

                                    string jsonResponseForVirtual = utilFunction.PostMethod1(requestUrlVirtual, apiResponse.accessToken, jsonPayloadForVirtual);

                                    var apiResponseForVirtual = JsonConvert.DeserializeObject<GetWalletRechargeVirtualAPIResponse>(jsonResponseForVirtual);

                                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " GENERATE PAYMENT LINK PAYNNOW VIRTUAL ACCOUNT RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(apiResponseForVirtual));
                                    if (apiResponseForVirtual.status == 200)
                                    {
                                        decimal subtotal = Convert.ToDecimal(orderAmount);
                                        // decimal deliveryFee = 19.00M;
                                        decimal taxes = Convert.ToDecimal(orderTaxPayable);
                                        decimal otherFees = 0.0M;
                                        // decimal total = subtotal + Convert.ToDecimal(deliveryFee) + taxes + otherFees - Convert.ToDecimal(discount);
                                        decimal total = subtotal + Convert.ToDecimal(deliveryFee) + taxes + otherFees - Convert.ToDecimal(discount) - Convert.ToDecimal(couponCodeDiscount) - Convert.ToDecimal(loyaltyPointsOff);

                                        var virtualName = "ANLOOK";
                                        var virtualId = apiResponseForVirtual.data.accountno + "@yesbankltd";
                                        var link = "upi://pay?pa=" + virtualId + "&tn=" + apiResponseForVirtual.data.accountno + "&am=" + total + "&mam=" + total + "&pn=" + virtualName + "&mode=16&mc=7322&tr=" + req.orderId;
                                        // string upiintent = apiResponseDecoded.upiIntent;


                                        //  https://graph.facebook.com/v17.0/114303904624110/messages
                                        var requestWaUrl = "https://graph.facebook.com/v17.0/" + phoneNumberId + "/messages";
                                        var sendGridToken = metaToken;


                                        var apiRequest = new GeneratePaymentQRCodeRequest
                                        {
                                            order_id = req.orderId,
                                            upi = link,
                                            userid = req.userid
                                        };

                                        var qrGenerationPayload = JsonConvert.SerializeObject(apiRequest);

                                        UtilFunction util = new UtilFunction();

                                        var qrGenerationResponse = util.PostMethod("https://bumppy.in/anlook/api/v1/generateQrCode.php", "", qrGenerationPayload);

                                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " GENERATE PAYMENT QR CODE RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + qrGenerationResponse);

                                        var qrGenerationResponseDecoded = JsonConvert.DeserializeObject<GeneratePaymentQRCodeResponse>(qrGenerationResponse);

                                        var qrLink = "";
                                        if (qrGenerationResponseDecoded.status == "00")
                                        {
                                            qrLink = qrGenerationResponseDecoded.data;
                                            SendImageMetaRequest sendImageMetaRequest2 = new SendImageMetaRequest
                                            {
                                                image = new SendImageMetaImage
                                                {
                                                    caption = "Payment QR Code",
                                                    link = qrGenerationResponseDecoded.data
                                                },
                                                messaging_product = "whatsapp",
                                                recipient_type = "individual",
                                                to = req.custMobile,
                                                type = "image"
                                            };

                                            var utilFunction2 = new WhatsappUtils();
                                            var sendImageMetaRequestPayload2 = JsonConvert.SerializeObject(sendImageMetaRequest2);
                                            // var apiResponse3 = utilFunction2.sendMessage(requestWaUrl, sendGridToken, sendImageMetaRequestPayload2);

                                            try
                                            {
                                                var saveConversationDbResponse = await _WhatsappServices.insertWhatsappConversationV3(phoneNumberId, req.custMobile, qrGenerationResponseDecoded.data, "" /* responseObj.messages[0].id */, "1", "image", "");

                                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " SAVE CONVERSATION SEND MEDIA " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(saveConversationDbResponse));
                                            }
                                            catch (Exception ex2)
                                            {
                                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " EXCEPTION SEND MEDIA " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex2.ToString()));
                                            }

                                            // CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " GENERATE PAYMENT QR CODE RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse3);
                                        }

                                        // var link = upiintent;
                                        response.ResponseCode = "00";
                                        response.ResponseMessage = "PAYMENT LINK SEND SUCCESSFULLY";
                                        response.Response = new GeneratePaymentIntentResponse
                                        {
                                            paymentLink = link,
                                        };

                                        string orderSummary = orderUtils.createOrderSummary(discount, couponCode, subtotal, couponCodeDiscount, loyaltyPointsOff, deliveryFee, deliveryDistance, taxes, total, orderId);


                                        var payload = orderUtils.createPaymentLinkPayload(req.custMobile, orderSummary, qrLink, link);

                                        var whatsappUtilFunction = new WhatsappUtils();
                                        var messageResponse = whatsappUtilFunction.sendMessage(requestWaUrl, sendGridToken, payload);

                                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " PHONEPE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(messageResponse));

                                        var spUpdateResObj = await _OrderServices.updatePaymentLink(req.userid, req.orderId, apiResponseForVirtual.data.accountno, apiResponseForVirtual.data.ifsccode, link);

                                        var messageToSave = WhatsappUtils.RemoveEmojis(orderSummary);

                                        await _OrderServices.insertWhatsappConversationV3(phoneNumberId, req.custMobile, messageToSave, "", "1", "text", "");

                                        await _OrderServices.insertWhatsappConversationV3(phoneNumberId, req.custMobile, "Pay Now", "", "1", "button", "");
                                        if (req.custMobile.Length < 11)
                                        {
                                            req.custMobile = "91" + req.custMobile;
                                        }
                                        await _WhatsappServices.orderMessagesCountV1(phoneNumberId, req.custMobile);
                                        await _WhatsappServices.orderMessagesCountV1(phoneNumberId, req.custMobile);
                                    }
                                }
                            }
                            else
                            {
                                decimal subtotal = Convert.ToDecimal(orderAmount);
                                // decimal deliveryFee = 19.00M;
                                decimal taxes = 0.0M;
                                decimal otherFees = 0.0M;
                                // decimal total = subtotal + Convert.ToDecimal(deliveryFee) + taxes + otherFees - Convert.ToDecimal(discount);
                                decimal total = subtotal + Convert.ToDecimal(deliveryFee) + taxes + otherFees - Convert.ToDecimal(discount) - Convert.ToDecimal(couponCodeDiscount) - Convert.ToDecimal(loyaltyPointsOff);

                                var virtualName = "ANLOOK";
                                var virtualId = virtualAccount + "@yesbankltd";
                                var link = "upi://pay?pa=" + virtualId + "&tn=" + virtualAccount + "&am=" + total + "&mam=" + total + "&pn=" + virtualName + "&mode=16&mc=7322&tr=" + req.orderId;
                                // string upiintent = apiResponseDecoded.upiIntent;


                                //  https://graph.facebook.com/v17.0/114303904624110/messages
                                var requestWaUrl = "https://graph.facebook.com/v17.0/" + phoneNumberId + "/messages";
                                var sendGridToken = metaToken;


                                var apiRequest = new GeneratePaymentQRCodeRequest
                                {
                                    order_id = req.orderId,
                                    upi = link,
                                    userid = req.userid
                                };

                                var qrGenerationPayload = JsonConvert.SerializeObject(apiRequest);

                                UtilFunction util = new UtilFunction();

                                var qrGenerationResponse = util.PostMethod("https://bumppy.in/anlook/api/v1/generateQrCode.php", "", qrGenerationPayload);

                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " GENERATE PAYMENT QR CODE RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + qrGenerationResponse);

                                var qrGenerationResponseDecoded = JsonConvert.DeserializeObject<GeneratePaymentQRCodeResponse>(qrGenerationResponse);
                                var qrLink = "";
                                if (qrGenerationResponseDecoded.status == "00")
                                {
                                    qrLink = qrGenerationResponseDecoded.data;
                                    SendImageMetaRequest sendImageMetaRequest2 = new SendImageMetaRequest
                                    {
                                        image = new SendImageMetaImage
                                        {
                                            caption = "Payment QR Code",
                                            link = qrGenerationResponseDecoded.data
                                        },
                                        messaging_product = "whatsapp",
                                        recipient_type = "individual",
                                        to = req.custMobile,
                                        type = "image"
                                    };

                                    var utilFunction2 = new WhatsappUtils();
                                    var sendImageMetaRequestPayload2 = JsonConvert.SerializeObject(sendImageMetaRequest2);
                                    // var apiResponse3 = utilFunction2.sendMessage(requestWaUrl, sendGridToken, sendImageMetaRequestPayload2);

                                    try
                                    {
                                        var saveConversationDbResponse = await _WhatsappServices.insertWhatsappConversationV3(phoneNumberId, req.custMobile, qrGenerationResponseDecoded.data, "" /* responseObj.messages[0].id */, "1", "image", "");

                                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " SAVE CONVERSATION SEND MEDIA " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(saveConversationDbResponse));
                                    }
                                    catch (Exception ex2)
                                    {
                                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " EXCEPTION SEND MEDIA " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex2.ToString()));
                                    }

                                    // CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " GENERATE PAYMENT QR CODE RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse3);
                                }

                                // var link = upiintent;
                                response.ResponseCode = "00";
                                response.ResponseMessage = "PAYMENT LINK SEND SUCCESSFULLY";
                                response.Response = new GeneratePaymentIntentResponse
                                {
                                    paymentLink = link,
                                };

                                string orderSummary = orderUtils.createOrderSummary(discount, couponCode, subtotal, couponCodeDiscount, loyaltyPointsOff, deliveryFee, deliveryDistance, taxes, total, orderId);

                                var payload = orderUtils.createPaymentLinkPayload(req.custMobile, orderSummary, qrLink, link);

                                var whatsappUtilFunction = new WhatsappUtils();
                                var messageResponse = whatsappUtilFunction.sendMessage(requestWaUrl, sendGridToken, payload);

                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " PHONEPE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(messageResponse));

                                // var spUpdateResObj = await _OrderServices.updatePaymentLink(req.userid, req.orderId, apiResponseForVirtual.data.accountno, apiResponseForVirtual.data.ifsccode, link);

                                var messageToSave = WhatsappUtils.RemoveEmojis(orderSummary);

                                await _OrderServices.insertWhatsappConversationV3(phoneNumberId, req.custMobile, messageToSave, "", "1", "text", "");

                                await _OrderServices.insertWhatsappConversationV3(phoneNumberId, req.custMobile, "Pay Now", "", "1", "button", "");
                                if (req.custMobile.Length < 11)
                                {
                                    req.custMobile = "91" + req.custMobile;
                                }
                                await _WhatsappServices.orderMessagesCountV1(phoneNumberId, req.custMobile);
                                await _WhatsappServices.orderMessagesCountV1(phoneNumberId, req.custMobile);
                            }



                        }
                        else if (gatewayID == "AU_BANK")
                        {

                            if (virtualAccount == "")
                            {
                                UtilFunction utilFunction = new UtilFunction();
                                decimal subtotal = Convert.ToDecimal(orderAmount);
                                // decimal deliveryFee = 19.00M;
                                decimal taxes = Convert.ToDecimal(orderTaxPayable);
                                decimal otherFees = 0.0M;
                                // decimal total = subtotal + Convert.ToDecimal(deliveryFee) + taxes + otherFees - Convert.ToDecimal(discount);
                                decimal total = subtotal + Convert.ToDecimal(deliveryFee) + taxes + otherFees - Convert.ToDecimal(discount) - Convert.ToDecimal(couponCodeDiscount) - Convert.ToDecimal(loyaltyPointsOff);

                                var virtualName = "ANLOOK";
                                string accountno = "ANLOOK" + req.orderId.ToString().PadLeft(12, '0'), ifsccode="";
                                var virtualId = "merchant1511219.augp@aubank";
                                var link = "upi://pay?pa=" + virtualId + "&tn=" + accountno + "&am=" + total + "&pn=" + virtualName + "&mode=16&mc=7322&tr=" + accountno;
                                // string upiintent = apiResponseDecoded.upiIntent;


                                //  https://graph.facebook.com/v17.0/114303904624110/messages
                                var requestWaUrl = "https://graph.facebook.com/v17.0/" + phoneNumberId + "/messages";
                                var sendGridToken = metaToken;


                                var apiRequest = new GeneratePaymentQRCodeRequest
                                {
                                    order_id = req.orderId,
                                    upi = link,
                                    userid = req.userid
                                };

                                var qrGenerationPayload = JsonConvert.SerializeObject(apiRequest);

                                UtilFunction util = new UtilFunction();

                                var qrGenerationResponse = util.PostMethod("https://bumppy.in/anlook/api/v1/generateQrCode.php", "", qrGenerationPayload);

                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " GENERATE PAYMENT QR CODE RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + qrGenerationResponse);

                                var qrGenerationResponseDecoded = JsonConvert.DeserializeObject<GeneratePaymentQRCodeResponse>(qrGenerationResponse);
                                var qrLink = "";
                                string orderSummary = orderUtils.createOrderSummary(discount, couponCode, subtotal, couponCodeDiscount, loyaltyPointsOff, deliveryFee, deliveryDistance, taxes, total, orderId);

                                if (qrGenerationResponseDecoded.status == "00")
                                {
                                    qrLink = qrGenerationResponseDecoded.data;
                                    SendImageMetaRequest sendImageMetaRequest2 = new SendImageMetaRequest
                                    {
                                        image = new SendImageMetaImage
                                        {
                                            caption = "Payment QR Code",
                                            link = qrGenerationResponseDecoded.data
                                        },
                                        messaging_product = "whatsapp",
                                        recipient_type = "individual",
                                        to = req.custMobile,
                                        type = "image"
                                    };

                                    var utilFunction2 = new WhatsappUtils();
                                    var sendImageMetaRequestPayload2 = JsonConvert.SerializeObject(sendImageMetaRequest2);
                                    var apiResponse3 = utilFunction2.sendMessage(requestWaUrl, sendGridToken, sendImageMetaRequestPayload2);

                                    var apiRequest22 = new SendInstantMessageAPIRequest
                                    {
                                        messaging_product = "whatsapp",
                                        recipient_type = "individual",
                                        text = new SendInstantMessageAPIRequest.SendInstantMessageAPIText
                                        {
                                            body = orderSummary,
                                            preview_url = true,
                                        },
                                        to = req.custMobile,
                                        type = "text"
                                    };
                                    var payload2 = JsonConvert.SerializeObject(apiRequest22);
                                    var utilFunction22 = new WhatsappUtils();
                                    var apiResponse2 = utilFunction22.sendMessage(requestWaUrl, metaToken, payload2);

                                    try
                                    {
                                        var saveConversationDbResponse = await _WhatsappServices.insertWhatsappConversationV3(phoneNumberId, req.custMobile, qrGenerationResponseDecoded.data, "" /* responseObj.messages[0].id */, "1", "image", "");

                                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " SAVE CONVERSATION SEND MEDIA " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(saveConversationDbResponse));
                                    }
                                    catch (Exception ex2)
                                    {
                                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " EXCEPTION SEND MEDIA " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex2.ToString()));
                                    }

                                    // CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " GENERATE PAYMENT QR CODE RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse3);
                                }

                                // var link = upiintent;
                                response.ResponseCode = "00";
                                response.ResponseMessage = "PAYMENT LINK SEND SUCCESSFULLY";
                                response.Response = new GeneratePaymentIntentResponse
                                {
                                    paymentLink = link,
                                };

                             

                                var apiRequest2 = new SendPaymentLinkAPIRequest
                                {
                                    messaging_product = "whatsapp",
                                    recipient_type = "individual",
                                    to = req.custMobile,
                                    type = "interactive",
                                    interactive = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIInteractive
                                    {
                                        type = "cta_url",
                                        /*
                                        header = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIHeader
                                        {
                                            type = "text",
                                            text = "Payment"
                                        },
                                        */
                                        body = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIBody
                                        {
                                            text = orderSummary
                                        },
                                        /*
                                        footer = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIFooter
                                        {
                                            text = "Thank You."
                                        },
                                        */
                                        action = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIAction
                                        {
                                            name = "cta_url",
                                            parameters = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIParameters
                                            {
                                                display_text = "Pay Now",
                                                url = link
                                            }
                                        }
                                    }
                                };

                                var payload = orderUtils.createPaymentLinkPayload(req.custMobile,orderSummary,qrLink,link,false);
                                var whatsappUtilFunction = new WhatsappUtils();
                                // var messageResponse = whatsappUtilFunction.sendMessage(requestWaUrl, sendGridToken, payload);

                                // CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " PHONEPE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(messageResponse));

                                var spUpdateResObj = await _OrderServices.updatePaymentLink(req.userid, req.orderId, accountno, ifsccode, link);

                                var messageToSave = WhatsappUtils.RemoveEmojis(orderSummary);

                                await _OrderServices.insertWhatsappConversationV3(phoneNumberId, req.custMobile, messageToSave, "", "1", "text", "");

                                await _OrderServices.insertWhatsappConversationV3(phoneNumberId, req.custMobile, "Pay Now", "", "1", "button", "");
                                if (req.custMobile.Length < 11)
                                {
                                    req.custMobile = "91" + req.custMobile;
                                }
                                await _WhatsappServices.orderMessagesCountV1(phoneNumberId, req.custMobile);
                                await _WhatsappServices.orderMessagesCountV1(phoneNumberId, req.custMobile);
                            }
                            else
                            {
                                decimal subtotal = Convert.ToDecimal(orderAmount);
                                // decimal deliveryFee = 19.00M;
                                decimal taxes = 0.0M;
                                decimal otherFees = 0.0M;
                                // decimal total = subtotal + Convert.ToDecimal(deliveryFee) + taxes + otherFees - Convert.ToDecimal(discount);
                                decimal total = subtotal + Convert.ToDecimal(deliveryFee) + taxes + otherFees - Convert.ToDecimal(discount) - Convert.ToDecimal(couponCodeDiscount) - Convert.ToDecimal(loyaltyPointsOff);

                                var virtualName = "ANLOOK";
                                var virtualId = virtualAccount + "@yesbankltd";
                                var link = "upi://pay?pa=" + virtualId + "&tn=" + virtualAccount + "&am=" + total + "&mam=" + total + "&pn=" + virtualName + "&mode=16&mc=7322&tr=" + req.orderId;
                                // string upiintent = apiResponseDecoded.upiIntent;


                                //  https://graph.facebook.com/v17.0/114303904624110/messages
                                var requestWaUrl = "https://graph.facebook.com/v17.0/" + phoneNumberId + "/messages";
                                var sendGridToken = metaToken;


                                var apiRequest = new GeneratePaymentQRCodeRequest
                                {
                                    order_id = req.orderId,
                                    upi = link,
                                    userid = req.userid
                                };

                                var qrGenerationPayload = JsonConvert.SerializeObject(apiRequest);

                                UtilFunction util = new UtilFunction();

                                var qrGenerationResponse = util.PostMethod("https://bumppy.in/anlook/api/v1/generateQrCode.php", "", qrGenerationPayload);

                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " GENERATE PAYMENT QR CODE RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + qrGenerationResponse);

                                var qrGenerationResponseDecoded = JsonConvert.DeserializeObject<GeneratePaymentQRCodeResponse>(qrGenerationResponse);

                                var qrLink = "";
                                string orderSummary = orderUtils.createOrderSummary(discount, couponCode, subtotal, couponCodeDiscount, loyaltyPointsOff, deliveryFee, deliveryDistance, taxes, total, orderId);

                                if (qrGenerationResponseDecoded.status == "00")
                                {
                                    qrLink = qrGenerationResponseDecoded.data;
                                    SendImageMetaRequest sendImageMetaRequest2 = new SendImageMetaRequest
                                    {
                                        image = new SendImageMetaImage
                                        {
                                            caption = "Payment QR Code",
                                            link = qrGenerationResponseDecoded.data
                                        },
                                        messaging_product = "whatsapp",
                                        recipient_type = "individual",
                                        to = req.custMobile,
                                        type = "image"
                                    };

                                    var utilFunction2 = new WhatsappUtils();
                                    var sendImageMetaRequestPayload2 = JsonConvert.SerializeObject(sendImageMetaRequest2);
                                    var apiResponse3 = utilFunction2.sendMessage(requestWaUrl, sendGridToken, sendImageMetaRequestPayload2);

                                    var apiRequest22 = new SendInstantMessageAPIRequest
                                    {
                                        messaging_product = "whatsapp",
                                        recipient_type = "individual",
                                        text = new SendInstantMessageAPIRequest.SendInstantMessageAPIText
                                        {
                                            body = orderSummary,
                                            preview_url = true,
                                        },
                                        to = req.custMobile,
                                        type = "text"
                                    };
                                    var payload2 = JsonConvert.SerializeObject(apiRequest22);
                                    var utilFunction22 = new WhatsappUtils();
                                    var apiResponse2 = utilFunction22.sendMessage(requestWaUrl, metaToken, payload2);

                                    try
                                    {
                                        var saveConversationDbResponse = await _WhatsappServices.insertWhatsappConversationV3(phoneNumberId, req.custMobile, qrGenerationResponseDecoded.data, "" /* responseObj.messages[0].id */, "1", "image", "");

                                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " SAVE CONVERSATION SEND MEDIA " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(saveConversationDbResponse));
                                    }
                                    catch (Exception ex2)
                                    {
                                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " EXCEPTION SEND MEDIA " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex2.ToString()));
                                    }

                                    // CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " GENERATE PAYMENT QR CODE RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse3);
                                }

                                // var link = upiintent;
                                response.ResponseCode = "00";
                                response.ResponseMessage = "PAYMENT LINK SEND SUCCESSFULLY";
                                response.Response = new GeneratePaymentIntentResponse
                                {
                                    paymentLink = link,
                                };


                               


                                var payload = orderUtils.createPaymentLinkPayload(req.custMobile, orderSummary, qrLink, link,false);
                                var whatsappUtilFunction = new WhatsappUtils();
                                // var messageResponse = whatsappUtilFunction.sendMessage(requestWaUrl, sendGridToken, payload);

                               // CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " PHONEPE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(messageResponse));

                                // var spUpdateResObj = await _OrderServices.updatePaymentLink(req.userid, req.orderId, apiResponseForVirtual.data.accountno, apiResponseForVirtual.data.ifsccode, link);

                                var messageToSave = WhatsappUtils.RemoveEmojis(orderSummary);

                                await _OrderServices.insertWhatsappConversationV3(phoneNumberId, req.custMobile, messageToSave, "", "1", "text", "");

                                await _OrderServices.insertWhatsappConversationV3(phoneNumberId, req.custMobile, "Pay Now", "", "1", "button", "");
                                if (req.custMobile.Length < 11)
                                {
                                    req.custMobile = "91" + req.custMobile;
                                }
                                await _WhatsappServices.orderMessagesCountV1(phoneNumberId, req.custMobile);
                                await _WhatsappServices.orderMessagesCountV1(phoneNumberId, req.custMobile);
                            }



                        }
                        else if (gatewayID == "PAYPAL")
                        {
                            UtilFunction utilFunction = new UtilFunction();

                            var BASIC_AUTH = "QVdWMFluVnBvclFBSVJvS2dUbEc5cFM3LVFwSnRPZG1XbkFVSjE5X293VHVNTEVNTzJCdjNEellFV3FfWjRkcDRUZFNuT3FFVHlXeFRkdDM6RVAxZ0ZhR0h6N2s3YXdacFU0RnZwMFpOZjBUYmwyTUJPNXNKVGVHM0ktU1hvVG1JZEpBSGRzS3hIUktvaGJ5b3AxX0xSSU4zNFU5bVFmSUc=";

                            var requestUrl = "https://api-m.paypal.com/v1/oauth2/token";

                            string jsonResponse = utilFunction.PostMethod5(requestUrl, BASIC_AUTH);

                            var apiResponse = JsonConvert.DeserializeObject<PaypalOrderGenerateTokenResponse>(jsonResponse);

                            if (apiResponse.access_token != null && apiResponse.access_token.Length > 0)
                            {

                                var requestUrl2 = "https://api-m.paypal.com/v2/checkout/orders";

                                var reqBody = new PaypalOrderGenerateRequest
                                {
                                    intent = "CAPTURE",
                                    purchase_units = new List<PaypalOrderGeneratePurchaseUnit>
                                    {
                                        new PaypalOrderGeneratePurchaseUnit
                                        {
                                            amount = new PaypalOrderGenerateAmount
                                            {
                                                currency_code = courtyCode=="IN"?"INR":"USD",
                                                value = orderAmount
                                            }
                                        }
                                    }
                                };

                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " GENERATE PAYMENT LINK PAYNNOW LOGIN REQUEST " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(reqBody));


                                String jsonPayload = JsonConvert.SerializeObject(reqBody);

                                string jsonResponse2 = utilFunction.PostMethod1(requestUrl2, apiResponse.access_token, jsonPayload);

                                //  string jsonResponse = utilFunction.PostMethod2(requestUrl, "QVV2OHJyY19QLUViUDJFMG1wYjQ5QlY3ckZ0M1Vzci12ZFVaTzhWR09ualJlaEdIQlhrU3pjaHIzN1NZRjJHTmRRRllTcDcyamg1UVVoekc6RU1uQVdlMDZpb0d0b3VKczdnTFlUOWNoSzktMmpKLS03TUtSWHBJOEZlc21ZXzJLcC1kXzdhQ3FmZjdNOW1vRUpCdnVYb0JPNGNsS3RZMHY=", jsonPayload);

                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " GENERATE PAYMENT LINK PAYNNOW LOGIN RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(jsonResponse));

                                var apiResponse2 = JsonConvert.DeserializeObject<PaypalOrderGenerateResponse>(jsonResponse2);

                                if (apiResponse2.status == "CREATED")
                                {
                                    var virtualName = "ANLOOK";
                                    var virtualId = "paypal";
                                    var link = apiResponse2.links[1].href;
                                    response.ResponseCode = "00";
                                    response.ResponseMessage = "PAYMENT LINK SEND SUCCESSFULLY";
                                    response.Response = new GeneratePaymentIntentResponse
                                    {

                                        paymentLink = link,
                                    };

                                    //  https://graph.facebook.com/v17.0/114303904624110/messages
                                    var requestWaUrl = "https://graph.facebook.com/v17.0/" + phoneNumberId + "/messages";
                                    var sendGridToken = metaToken;

                                    var apiRequest = new SendPaymentLinkAPIRequest
                                    {
                                        messaging_product = "whatsapp",
                                        recipient_type = "individual",
                                        to = req.custMobile,
                                        type = "interactive",
                                        interactive = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIInteractive
                                        {
                                            type = "cta_url",
                                            header = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIHeader
                                            {
                                                type = "text",
                                                text = "Payment"
                                            },
                                            body = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIBody
                                            {
                                                text = "Tap the button below to pay for your order."
                                            },
                                            footer = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIFooter
                                            {
                                                text = "Thank You."
                                            },
                                            action = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIAction
                                            {
                                                name = "cta_url",
                                                parameters = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIParameters
                                                {
                                                    display_text = "Pay Now",
                                                    url = link
                                                }
                                            }
                                        }
                                    };

                                    var payload = JsonConvert.SerializeObject(apiRequest);
                                    var whatsappUtilFunction = new WhatsappUtils();
                                    var messageResponse = whatsappUtilFunction.sendMessage(requestWaUrl, sendGridToken, payload);

                                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " SEND PAYMENT LINK WA RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(messageResponse));

                                    var spUpdateResObj = await _OrderServices.updatePaymentLink(req.userid, req.orderId, "paypal", "paypal", link);

                                }
                            }


                        }
                        else if (gatewayID == "PAYPAL2")
                        {
                            UtilFunction utilFunction = new UtilFunction();
                            var requestUrl = "https://api-m.sandbox.paypal.com/v2/checkout/orders";
                            var reqBody = new PaypalOrderGenerateRequest
                            {
                                intent = "CAPTURE",
                                purchase_units = new List<PaypalOrderGeneratePurchaseUnit>
                                {
                                    new PaypalOrderGeneratePurchaseUnit
                                    {
                                        amount = new PaypalOrderGenerateAmount
                                        {
                                            currency_code = courtyCode=="IN"?"INR":"USD",
                                            value = orderAmount
                                        }
                                    }
                                }
                            };

                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " GENERATE PAYMENT LINK PAYNNOW LOGIN REQUEST " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(reqBody));


                            String jsonPayload = JsonConvert.SerializeObject(reqBody);

                            string jsonResponse = utilFunction.PostMethod2(requestUrl, "QWMxay1PR3o4YmE1UmtTWDRZaUVyNGk3anBuQzRHN3BQcWtkYUNpLS1MSkluaFpLME0tR21HdE90Y3hCWXdSYndJaS14QmwyTzJwLW5GTzY6RUswckVQak1sdGxmX1JDOWEzWjk1a0xQblZaR1FZdnU5MVNyZEVFOWRkNmZ2bXA0STVvZHNuMFF2M2VuNTNKcmZ6SE9TdUhCQ0FBd1hDOTA=", jsonPayload);

                            //  string jsonResponse = utilFunction.PostMethod2(requestUrl, "QVV2OHJyY19QLUViUDJFMG1wYjQ5QlY3ckZ0M1Vzci12ZFVaTzhWR09ualJlaEdIQlhrU3pjaHIzN1NZRjJHTmRRRllTcDcyamg1UVVoekc6RU1uQVdlMDZpb0d0b3VKczdnTFlUOWNoSzktMmpKLS03TUtSWHBJOEZlc21ZXzJLcC1kXzdhQ3FmZjdNOW1vRUpCdnVYb0JPNGNsS3RZMHY=", jsonPayload);

                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " GENERATE PAYMENT LINK PAYNNOW LOGIN RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(jsonResponse));

                            var apiResponse = JsonConvert.DeserializeObject<PaypalOrderGenerateResponse>(jsonResponse);

                            if (apiResponse.status == "CREATED")
                            {
                                var virtualName = "ANLOOK";
                                var virtualId = "paypal";
                                var link = apiResponse.links[1].href;
                                response.ResponseCode = "00";
                                response.ResponseMessage = "PAYMENT LINK SEND SUCCESSFULLY";
                                response.Response = new GeneratePaymentIntentResponse
                                {

                                    paymentLink = link,
                                };

                                //  https://graph.facebook.com/v17.0/114303904624110/messages
                                var requestWaUrl = "https://graph.facebook.com/v17.0/" + phoneNumberId + "/messages";
                                var sendGridToken = metaToken;

                                var apiRequest = new SendPaymentLinkAPIRequest
                                {
                                    messaging_product = "whatsapp",
                                    recipient_type = "individual",
                                    to = req.custMobile,
                                    type = "interactive",
                                    interactive = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIInteractive
                                    {
                                        type = "cta_url",
                                        header = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIHeader
                                        {
                                            type = "text",
                                            text = "Payment"
                                        },
                                        body = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIBody
                                        {
                                            text = "Tap the button below to pay for your order."
                                        },
                                        footer = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIFooter
                                        {
                                            text = "Thank You."
                                        },
                                        action = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIAction
                                        {
                                            name = "cta_url",
                                            parameters = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIParameters
                                            {
                                                display_text = "Pay Now",
                                                url = link
                                            }
                                        }
                                    }
                                };

                                var payload = JsonConvert.SerializeObject(apiRequest);
                                var whatsappUtilFunction = new WhatsappUtils();
                                var messageResponse = whatsappUtilFunction.sendMessage(requestWaUrl, sendGridToken, payload);

                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " SEND PAYMENT LINK WA RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(messageResponse));

                                var spUpdateResObj = await _OrderServices.updatePaymentLink(req.userid, req.orderId, "paypal", "paypal", link);

                            }
                        }
                        else if (gatewayID == "RAZORPAY")
                        {

                            var spGeneratePayinLinkResObj = await _OrderServices.generatePayinLink(req.userid, req.orderId, orderAmount, "order_payment_link");

                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "BUY Subscription PlanS " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(spGeneratePayinLinkResObj));


                            if (spGeneratePayinLinkResObj.Count() > 0)
                            {
                                var spGeneratePayinLinkResObj1 = spGeneratePayinLinkResObj.First();

                                if (spGeneratePayinLinkResObj1.Id == "Y")
                                {
                                    var paramArr2 = spGeneratePayinLinkResObj1.Extra.Split("|");
                                    var refId = paramArr2[0];
                                    var provider = paramArr2[1];
                                    // var gatewayID = paramArr2[2];
                                    var requestUrl = "https://payin.remittpe.com/api/Intent/generateIntent";
                                    var apiRequest = new PayinLinkGenerateRequest
                                    {
                                        amount = orderAmount,
                                        customerMobile = "9168805979",
                                        customerName = "Suhas",
                                        merchantId = "1033",
                                        merchantSecret = "920bce32ab64d80bc14e2e1ba49813b994f8cb0a",
                                        referenceId = refId
                                    };
                                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "BUY Subscription PlanS " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(apiRequest));

                                    var apiPayload = JsonConvert.SerializeObject(apiRequest);
                                    var BASIC_AUTH = "c3VwcG9ydEBhbmxvb2suY29tOnM1eTJUaWxzSnFKRGdKNUw=";
                                    var apiResponse = utilFunction.PostMethod1(requestUrl, BASIC_AUTH, apiPayload);

                                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "BUY Subscription PlanS " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse);

                                    var apiResponseDecoded = JsonConvert.DeserializeObject<GeneratePayinLinkAPIResponse>(apiResponse);

                                    if (apiResponseDecoded.upiIntent != null && apiResponseDecoded.upiIntent.Length > 5)
                                    {
                                        string upiintent = apiResponseDecoded.upiIntent;

                                        var link = upiintent;
                                        response.ResponseCode = "00";
                                        response.ResponseMessage = "PAYMENT LINK SEND SUCCESSFULLY";
                                        response.Response = new GeneratePaymentIntentResponse
                                        {
                                            paymentLink = link,
                                        };

                                        //  https://graph.facebook.com/v17.0/114303904624110/messages
                                        var requestWaUrl = "https://graph.facebook.com/v17.0/" + phoneNumberId + "/messages";
                                        var sendGridToken = metaToken;

                                        decimal subtotal = Convert.ToDecimal(orderAmount);
                                        decimal deliveryFee2 = 5.00M;
                                        decimal taxes = 0.60M;
                                        decimal otherFees = 0.0M;
                                        decimal total = subtotal + deliveryFee2 + taxes + otherFees;

                                        string orderSummary = orderUtils.createOrderSummary(discount, couponCode, subtotal, couponCodeDiscount, loyaltyPointsOff, deliveryFee, deliveryDistance, taxes, total, orderId);


                                        var apiRequest2 = new SendPaymentLinkAPIRequest
                                        {
                                            messaging_product = "whatsapp",
                                            recipient_type = "individual",
                                            to = req.custMobile,
                                            type = "interactive",
                                            interactive = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIInteractive
                                            {
                                                type = "cta_url",
                                                header = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIHeader
                                                {
                                                    type = "text",
                                                    text = "Payment"
                                                },
                                                body = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIBody
                                                {
                                                    text = orderSummary
                                                },
                                                /*
                                                footer = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIFooter
                                                {
                                                    text = "Thank You."
                                                },
                                                */
                                                action = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIAction
                                                {
                                                    name = "cta_url",
                                                    parameters = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIParameters
                                                    {
                                                        display_text = "Pay Now",
                                                        url = link
                                                    }
                                                }
                                            }
                                        };

                                        var payload = JsonConvert.SerializeObject(apiRequest2);
                                        var whatsappUtilFunction = new WhatsappUtils();
                                        var messageResponse = whatsappUtilFunction.sendMessage(requestWaUrl, sendGridToken, payload);

                                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " SEND PAYMENT LINK WA RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(messageResponse));

                                        var spUpdateResObj = await _OrderServices.updatePaymentLink(req.userid, req.orderId, "razorpay", "razorpay", link);
                                    }

                                }

                            }
                        }
                        else if (gatewayID == "PHONEPE")
                        {

                            var spGeneratePayinLinkResObj = await _OrderServices.generatePayinLink(req.userid, req.orderId, orderAmount, "order_payment_link");

                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "BUY Subscription PlanS " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(spGeneratePayinLinkResObj));


                            if (spGeneratePayinLinkResObj.Count() > 0)
                            {
                                var spGeneratePayinLinkResObj1 = spGeneratePayinLinkResObj.First();

                                if (spGeneratePayinLinkResObj1.Id == "Y")
                                {
                                    var paramArr2 = spGeneratePayinLinkResObj1.Extra.Split("|");
                                    var refId = paramArr2[0];
                                    var provider = paramArr2[1];
                                    // var gatewayID = paramArr2[2];
                                    var requestUrl = "https://payin.remittpe.com/api/Intent/generateIntent";
                                    var apiRequest = new PayinLinkGenerateRequest
                                    {
                                        amount = orderAmount,
                                        customerMobile = "9168805979",
                                        customerName = "Suhas",
                                        merchantId = "1033",
                                        merchantSecret = "920bce32ab64d80bc14e2e1ba49813b994f8cb0a",
                                        referenceId = refId,
                                        return_link = "https://anlook.com/Dashboard"
                                    };
                                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "BUY Subscription PlanS " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(apiRequest));

                                    var apiPayload = JsonConvert.SerializeObject(apiRequest);
                                    var BASIC_AUTH = "cGd1c2VybmV3OlRlc3RAMTIzNDU=";
                                    var apiResponse = utilFunction.PostMethod1(requestUrl, BASIC_AUTH, apiPayload);

                                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "BUY Subscription PlanS " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse);

                                    var apiResponseDecoded = JsonConvert.DeserializeObject<GeneratePayinLinkAPIResponse>(apiResponse);

                                    if (apiResponseDecoded.upiIntent != null && apiResponseDecoded.upiIntent.Length > 5)
                                    {
                                        string upiintent = apiResponseDecoded.upiIntent;

                                        var link = upiintent;
                                        response.ResponseCode = "00";
                                        response.ResponseMessage = "PAYMENT LINK SEND SUCCESSFULLY";
                                        response.Response = new GeneratePaymentIntentResponse
                                        {
                                            paymentLink = link,
                                        };

                                        //  https://graph.facebook.com/v17.0/114303904624110/messages
                                        var requestWaUrl = "https://graph.facebook.com/v17.0/" + phoneNumberId + "/messages";
                                        var sendGridToken = metaToken;

                                        decimal subtotal = Convert.ToDecimal(orderAmount);
                                        // decimal deliveryFee = 19.00M;
                                        decimal taxes = 0.0M;
                                        decimal otherFees = 0.0M;
                                        decimal total = subtotal + Convert.ToDecimal(deliveryFee) + taxes + otherFees - Convert.ToDecimal(discount);

                                        string orderSummary = orderUtils.createOrderSummary(discount, couponCode, subtotal, couponCodeDiscount, loyaltyPointsOff, deliveryFee, deliveryDistance, taxes, total, orderId);


                                        var apiRequest2 = new SendPaymentLinkAPIRequest
                                        {
                                            messaging_product = "whatsapp",
                                            recipient_type = "individual",
                                            to = req.custMobile,
                                            type = "interactive",
                                            interactive = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIInteractive
                                            {
                                                type = "cta_url",
                                                /*
                                                header = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIHeader
                                                {
                                                    type = "text",
                                                    text = "Payment"
                                                },
                                                */
                                                body = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIBody
                                                {
                                                    text = orderSummary
                                                },
                                                /*
                                                footer = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIFooter
                                                {
                                                    text = "Thank You."
                                                },
                                                */
                                                action = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIAction
                                                {
                                                    name = "cta_url",
                                                    parameters = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIParameters
                                                    {
                                                        display_text = "Pay Now",
                                                        url = link
                                                    }
                                                }
                                            }
                                        };

                                        var payload = JsonConvert.SerializeObject(apiRequest2);
                                        var whatsappUtilFunction = new WhatsappUtils();
                                        var messageResponse = whatsappUtilFunction.sendMessage(requestWaUrl, sendGridToken, payload);

                                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " PHONEPE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(messageResponse));

                                        var spUpdateResObj = await _OrderServices.updatePaymentLink(req.userid, req.orderId, "phonepe", "phonepe", link);

                                        var messageToSave = WhatsappUtils.RemoveEmojis(orderSummary);

                                        await _OrderServices.insertWhatsappConversationV3(phoneNumberId, req.custMobile, messageToSave, "", "1", "text", "");

                                        await _OrderServices.insertWhatsappConversationV3(phoneNumberId, req.custMobile, "Pay Now", "", "1", "button", "");
                                    }

                                }

                            }
                        }
                        else if (gatewayID == "PHONEPE2")
                        {

                            var spGeneratePayinLinkResObj = await _OrderServices.generatePayinLink(req.userid, req.orderId, orderAmount, "order_payment_link");

                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " PHONEPE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(spGeneratePayinLinkResObj));


                            if (spGeneratePayinLinkResObj.Count() > 0)
                            {
                                var spGeneratePayinLinkResObj1 = spGeneratePayinLinkResObj.First();

                                if (spGeneratePayinLinkResObj1.Id == "Y")
                                {
                                    var paramArr2 = spGeneratePayinLinkResObj1.Extra.Split("|");
                                    var refId = paramArr2[0];
                                    var provider = paramArr2[1];
                                    // var gatewayID = paramArr2[2];
                                    var requestUrl = "https://bumppy.in/payment_gateway/phonepe_pg/v1/request.php";
                                    var apiRequest = new PayinLinkGenerateRequest
                                    {
                                        amount = payAmount,
                                        customerMobile = "9168805979",
                                        customerName = "Suhas",
                                        merchantId = "1033",
                                        merchantSecret = "920bce32ab64d80bc14e2e1ba49813b994f8cb0a",
                                        referenceId = refId
                                    };
                                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "PHONEPE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(apiRequest));

                                    var apiPayload = JsonConvert.SerializeObject(apiRequest);
                                    var BASIC_AUTH = "c3VwcG9ydEBhbmxvb2suY29tOnM1eTJUaWxzSnFKRGdKNUw=";
                                    var apiResponse = utilFunction.PostMethod1(requestUrl, BASIC_AUTH, apiPayload);

                                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "PHONEPE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse);

                                    var apiResponseDecoded = JsonConvert.DeserializeObject<GeneratePayinLinkAPIResponse>(apiResponse);

                                    if (apiResponseDecoded.upiIntent != null && apiResponseDecoded.upiIntent.Length > 5)
                                    {
                                        string upiintent = apiResponseDecoded.upiIntent;

                                        var link = upiintent;
                                        response.ResponseCode = "00";
                                        response.ResponseMessage = "PAYMENT LINK SEND SUCCESSFULLY";
                                        response.Response = new GeneratePaymentIntentResponse
                                        {
                                            paymentLink = link,
                                        };

                                        //  https://graph.facebook.com/v17.0/114303904624110/messages
                                        var requestWaUrl = "https://graph.facebook.com/v17.0/" + phoneNumberId + "/messages";
                                        var sendGridToken = metaToken;

                                        decimal subtotal = Convert.ToDecimal(orderAmount);
                                        // decimal deliveryFee = 19.00M;
                                        decimal taxes = 0.0M;
                                        decimal otherFees = 0.0M;
                                        decimal total = subtotal + Convert.ToDecimal(deliveryFee) + taxes + otherFees - Convert.ToDecimal(discount);

                                        string orderSummary = orderUtils.createOrderSummary(discount, couponCode, subtotal, couponCodeDiscount, loyaltyPointsOff, deliveryFee, deliveryDistance, taxes, total, orderId);


                                        var apiRequest2 = new SendPaymentLinkAPIRequest
                                        {
                                            messaging_product = "whatsapp",
                                            recipient_type = "individual",
                                            to = req.custMobile,
                                            type = "interactive",
                                            interactive = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIInteractive
                                            {
                                                type = "cta_url",
                                                /*
                                                header = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIHeader
                                                {
                                                    type = "text",
                                                    text = "Payment"
                                                },
                                                */
                                                body = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIBody
                                                {
                                                    text = orderSummary
                                                },
                                                /*
                                                footer = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIFooter
                                                {
                                                    text = "Thank You."
                                                },
                                                */
                                                action = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIAction
                                                {
                                                    name = "cta_url",
                                                    parameters = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIParameters
                                                    {
                                                        display_text = "Pay Now",
                                                        url = link
                                                    }
                                                }
                                            }
                                        };

                                        var payload = JsonConvert.SerializeObject(apiRequest2);
                                        var whatsappUtilFunction = new WhatsappUtils();
                                        var messageResponse = whatsappUtilFunction.sendMessage(requestWaUrl, sendGridToken, payload);

                                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " PHONEPE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(messageResponse));

                                        var spUpdateResObj = await _OrderServices.updatePaymentLink(req.userid, req.orderId, "phonepe", "phonepe", link);

                                        var messageToSave = WhatsappUtils.RemoveEmojis(orderSummary);

                                        await _OrderServices.insertWhatsappConversationV3(phoneNumberId, req.custMobile, messageToSave, "", "1", "text", "");

                                        await _OrderServices.insertWhatsappConversationV3(phoneNumberId, req.custMobile, "Pay Now", "", "1", "button", "");
                                    }

                                }

                            }
                        }
                        return Ok(response);

                    }
                    response.ResponseMessage = spResObj1.Message;
                    response.Response = spResObj1;
                }

                return Ok(response);
            }
            catch (Exception ex)
            {
                response.ResponseMessage = ex.Message;

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " EXCEPTION GENERATE PAYMENT LINK " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok(response);
        }

        [HttpPost]
        [Route("v2.0/generatePaymentIntent")]
        public async Task<IActionResult> generatePaymentIntentV2(GeneratePaymentIntentRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Payment Link Failure", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
            try
            {

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _OrderServices.authorization(authHeader, IpAddress);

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


                var spResObj = await _OrderServices.generatePaymentLinkV2(req.userid, req.orderId);

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.First();
                    string userIdNew = req.userid;
                    await _webSocketManager.SendMessageToRoom(userIdNew + "_order_room_v1", "System", "New Order Received");
                    await _webSocketManager.SendMessageToRoom("anlook_issues_v1", "System", "New Order Received");


                    if (spResObj1.Id == "Y")
                    {
                        var paramArr = spResObj1.Extra.Split("|");
                        var orderAmount = paramArr[0];
                        var phoneNumberId = paramArr[1];
                        var metaToken = paramArr[2];
                        var courtyCode = paramArr[3];
                        var gatewayID = paramArr[4];
                        var orderId = paramArr[5];
                        var gatewayAuth = paramArr[6];
                        var gatewayClient = paramArr[7];
                        var deliveryFee = paramArr[8];
                        var totalAmount = paramArr[9];
                        var payAmount = paramArr[10];
                        var discount = paramArr[11];
                        var payAmountFinal = paramArr[12];
                        var couponCodeDiscount = paramArr[13];
                        var couponCode = paramArr[14];
                        var loyaltyPointsOff = paramArr[15];
                        var virtualAccount = paramArr[16];
                        var deliveryDistance = paramArr[17];
                        var orderTaxPayable = paramArr[18];

                        /*
                        if (req.custMobile=="919168805979" || req.custMobile == "919168805979" || req.custMobile.StartsWith("1"))
                        {
                            gatewayID = "PAYPAL";
                            courtyCode = "US";
                        }
                        */

                        if (gatewayID == "BUMPPY")
                        {




                            if (virtualAccount == "")
                            {
                                UtilFunction utilFunction = new UtilFunction();
                                var requestUrl = "https://apitranxt.paynnow.com/api/Account/Login";
                                var reqBody = new PaynnowLoginRequest
                                {
                                    email = "support@anlook.com",
                                    password = "lnk3CsCtnfViLhV@2JZ"
                                };

                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " GENERATE PAYMENT LINK PAYNNOW LOGIN REQUEST " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(reqBody));


                                String jsonPayload = JsonConvert.SerializeObject(reqBody);

                                string jsonResponse = utilFunction.PostMethod2(requestUrl, "", jsonPayload);

                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " GENERATE PAYMENT LINK PAYNNOW LOGIN RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(jsonResponse));

                                var apiResponse = JsonConvert.DeserializeObject<PaynnowLoginResponse>(jsonResponse);

                                if (apiResponse.accessToken != null)
                                {
                                    var requestUrlVirtual = "https://apitranxt.paynnow.com/api/VirtualInfo/CreateVirtualAccount";

                                    var reqBodyVirtual = new GetWalletRechargeVirtualAPIRequest2
                                    {
                                        aadharNo = "602949137215",
                                        // accountNo = "1939104000032300",
                                        beneficiaryName = "Anlook",
                                        // ifscCode = "IBKL0001939",
                                        mobileNo = req.custMobile,
                                        // modeallowed = "IMPS",
                                        panNo = "KWNPS3415Q"

                                    };

                                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " GENERATE PAYMENT LINK PAYNNOW VIRTUAL ACCOUNT REQUEST URL " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(requestUrlVirtual));
                                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " GENERATE PAYMENT LINK PAYNNOW VIRTUAL ACCOUNT REQUEST " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(reqBodyVirtual));


                                    string jsonPayloadForVirtual = JsonConvert.SerializeObject(reqBodyVirtual);

                                    string jsonResponseForVirtual = utilFunction.PostMethod1(requestUrlVirtual, apiResponse.accessToken, jsonPayloadForVirtual);

                                    var apiResponseForVirtual = JsonConvert.DeserializeObject<GetWalletRechargeVirtualAPIResponse>(jsonResponseForVirtual);

                                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " GENERATE PAYMENT LINK PAYNNOW VIRTUAL ACCOUNT RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(apiResponseForVirtual));
                                    if (apiResponseForVirtual.status == 200)
                                    {
                                        decimal subtotal = Convert.ToDecimal(orderAmount);
                                        // decimal deliveryFee = 19.00M;
                                        decimal taxes = Convert.ToDecimal(orderTaxPayable);
                                        decimal otherFees = 0.0M;
                                        // decimal total = subtotal + Convert.ToDecimal(deliveryFee) + taxes + otherFees - Convert.ToDecimal(discount);
                                        decimal total = subtotal + Convert.ToDecimal(deliveryFee) + taxes + otherFees - Convert.ToDecimal(discount) - Convert.ToDecimal(couponCodeDiscount) - Convert.ToDecimal(loyaltyPointsOff);

                                        var virtualName = "ANLOOK";
                                        var virtualId = apiResponseForVirtual.data.accountno + "@yesbankltd";
                                        var link = "upi://pay?pa=" + virtualId + "&tn=" + apiResponseForVirtual.data.accountno + "&am=" + total + "&mam=" + total + "&pn=" + virtualName + "&mode=16&mc=7322&tr=" + req.orderId;
                                        // string upiintent = apiResponseDecoded.upiIntent;


                                        //  https://graph.facebook.com/v17.0/114303904624110/messages
                                        var requestWaUrl = "https://graph.facebook.com/v17.0/" + phoneNumberId + "/messages";
                                        var sendGridToken = metaToken;


                                        // var link = upiintent;
                                        response.ResponseCode = "00";
                                        response.ResponseMessage = "PAYMENT LINK SEND SUCCESSFULLY";
                                        response.Response = new GeneratePaymentIntentResponse
                                        {
                                            paymentLink = link,
                                        };
                                        var spUpdateResObj = await _OrderServices.updatePaymentLink(req.userid, req.orderId, apiResponseForVirtual.data.accountno, apiResponseForVirtual.data.ifsccode, link);
                                    }
                                }
                            }
                            else
                            {
                                decimal subtotal = Convert.ToDecimal(orderAmount);
                                // decimal deliveryFee = 19.00M;
                                decimal taxes = 0.0M;
                                decimal otherFees = 0.0M;
                                // decimal total = subtotal + Convert.ToDecimal(deliveryFee) + taxes + otherFees - Convert.ToDecimal(discount);
                                decimal total = subtotal + Convert.ToDecimal(deliveryFee) + taxes + otherFees - Convert.ToDecimal(discount) - Convert.ToDecimal(couponCodeDiscount) - Convert.ToDecimal(loyaltyPointsOff);

                                var virtualName = "ANLOOK";
                                var virtualId = virtualAccount + "@yesbankltd";
                                var link = "upi://pay?pa=" + virtualId + "&tn=" + virtualAccount + "&am=" + total + "&mam=" + total + "&pn=" + virtualName + "&mode=16&mc=7322&tr=" + req.orderId;
                                // string upiintent = apiResponseDecoded.upiIntent;


                                //  https://graph.facebook.com/v17.0/114303904624110/messages
                                var requestWaUrl = "https://graph.facebook.com/v17.0/" + phoneNumberId + "/messages";
                                var sendGridToken = metaToken;

                                // var link = upiintent;
                                response.ResponseCode = "00";
                                response.ResponseMessage = "PAYMENT LINK SEND SUCCESSFULLY";
                                response.Response = new GeneratePaymentIntentResponse
                                {
                                    paymentLink = link,
                                };
                            }



                        }
                        else if (gatewayID == "PAYPAL")
                        {
                            UtilFunction utilFunction = new UtilFunction();

                            var BASIC_AUTH = "QVdWMFluVnBvclFBSVJvS2dUbEc5cFM3LVFwSnRPZG1XbkFVSjE5X293VHVNTEVNTzJCdjNEellFV3FfWjRkcDRUZFNuT3FFVHlXeFRkdDM6RVAxZ0ZhR0h6N2s3YXdacFU0RnZwMFpOZjBUYmwyTUJPNXNKVGVHM0ktU1hvVG1JZEpBSGRzS3hIUktvaGJ5b3AxX0xSSU4zNFU5bVFmSUc=";

                            var requestUrl = "https://api-m.paypal.com/v1/oauth2/token";

                            string jsonResponse = utilFunction.PostMethod5(requestUrl, BASIC_AUTH);

                            var apiResponse = JsonConvert.DeserializeObject<PaypalOrderGenerateTokenResponse>(jsonResponse);

                            if (apiResponse.access_token != null && apiResponse.access_token.Length > 0)
                            {

                                var requestUrl2 = "https://api-m.paypal.com/v2/checkout/orders";

                                var reqBody = new PaypalOrderGenerateRequest
                                {
                                    intent = "CAPTURE",
                                    purchase_units = new List<PaypalOrderGeneratePurchaseUnit>
                                    {
                                        new PaypalOrderGeneratePurchaseUnit
                                        {
                                            amount = new PaypalOrderGenerateAmount
                                            {
                                                currency_code = courtyCode=="IN"?"INR":"USD",
                                                value = orderAmount
                                            }
                                        }
                                    }
                                };

                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " GENERATE PAYMENT LINK PAYNNOW LOGIN REQUEST " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(reqBody));


                                String jsonPayload = JsonConvert.SerializeObject(reqBody);

                                string jsonResponse2 = utilFunction.PostMethod1(requestUrl2, apiResponse.access_token, jsonPayload);

                                //  string jsonResponse = utilFunction.PostMethod2(requestUrl, "QVV2OHJyY19QLUViUDJFMG1wYjQ5QlY3ckZ0M1Vzci12ZFVaTzhWR09ualJlaEdIQlhrU3pjaHIzN1NZRjJHTmRRRllTcDcyamg1UVVoekc6RU1uQVdlMDZpb0d0b3VKczdnTFlUOWNoSzktMmpKLS03TUtSWHBJOEZlc21ZXzJLcC1kXzdhQ3FmZjdNOW1vRUpCdnVYb0JPNGNsS3RZMHY=", jsonPayload);

                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " GENERATE PAYMENT LINK PAYNNOW LOGIN RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(jsonResponse));

                                var apiResponse2 = JsonConvert.DeserializeObject<PaypalOrderGenerateResponse>(jsonResponse2);

                                if (apiResponse2.status == "CREATED")
                                {
                                    var virtualName = "ANLOOK";
                                    var virtualId = "paypal";
                                    var link = apiResponse2.links[1].href;
                                    response.ResponseCode = "00";
                                    response.ResponseMessage = "PAYMENT LINK SEND SUCCESSFULLY";
                                    response.Response = new GeneratePaymentIntentResponse
                                    {

                                        paymentLink = link,
                                    };

                                    //  https://graph.facebook.com/v17.0/114303904624110/messages
                                    var requestWaUrl = "https://graph.facebook.com/v17.0/" + phoneNumberId + "/messages";
                                    var sendGridToken = metaToken;

                                    var apiRequest = new SendPaymentLinkAPIRequest
                                    {
                                        messaging_product = "whatsapp",
                                        recipient_type = "individual",
                                        to = req.custMobile,
                                        type = "interactive",
                                        interactive = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIInteractive
                                        {
                                            type = "cta_url",
                                            header = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIHeader
                                            {
                                                type = "text",
                                                text = "Payment"
                                            },
                                            body = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIBody
                                            {
                                                text = "Tap the button below to pay for your order."
                                            },
                                            footer = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIFooter
                                            {
                                                text = "Thank You."
                                            },
                                            action = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIAction
                                            {
                                                name = "cta_url",
                                                parameters = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIParameters
                                                {
                                                    display_text = "Pay Now",
                                                    url = link
                                                }
                                            }
                                        }
                                    };

                                    var payload = JsonConvert.SerializeObject(apiRequest);
                                    var whatsappUtilFunction = new WhatsappUtils();
                                    var messageResponse = whatsappUtilFunction.sendMessage(requestWaUrl, sendGridToken, payload);

                                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " SEND PAYMENT LINK WA RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(messageResponse));

                                    var spUpdateResObj = await _OrderServices.updatePaymentLink(req.userid, req.orderId, "paypal", "paypal", link);

                                }
                            }


                        }
                        else if (gatewayID == "PAYPAL2")
                        {
                            UtilFunction utilFunction = new UtilFunction();
                            var requestUrl = "https://api-m.sandbox.paypal.com/v2/checkout/orders";
                            var reqBody = new PaypalOrderGenerateRequest
                            {
                                intent = "CAPTURE",
                                purchase_units = new List<PaypalOrderGeneratePurchaseUnit>
                                {
                                    new PaypalOrderGeneratePurchaseUnit
                                    {
                                        amount = new PaypalOrderGenerateAmount
                                        {
                                            currency_code = courtyCode=="IN"?"INR":"USD",
                                            value = orderAmount
                                        }
                                    }
                                }
                            };

                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " GENERATE PAYMENT LINK PAYNNOW LOGIN REQUEST " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(reqBody));


                            String jsonPayload = JsonConvert.SerializeObject(reqBody);

                            string jsonResponse = utilFunction.PostMethod2(requestUrl, "QWMxay1PR3o4YmE1UmtTWDRZaUVyNGk3anBuQzRHN3BQcWtkYUNpLS1MSkluaFpLME0tR21HdE90Y3hCWXdSYndJaS14QmwyTzJwLW5GTzY6RUswckVQak1sdGxmX1JDOWEzWjk1a0xQblZaR1FZdnU5MVNyZEVFOWRkNmZ2bXA0STVvZHNuMFF2M2VuNTNKcmZ6SE9TdUhCQ0FBd1hDOTA=", jsonPayload);

                            //  string jsonResponse = utilFunction.PostMethod2(requestUrl, "QVV2OHJyY19QLUViUDJFMG1wYjQ5QlY3ckZ0M1Vzci12ZFVaTzhWR09ualJlaEdIQlhrU3pjaHIzN1NZRjJHTmRRRllTcDcyamg1UVVoekc6RU1uQVdlMDZpb0d0b3VKczdnTFlUOWNoSzktMmpKLS03TUtSWHBJOEZlc21ZXzJLcC1kXzdhQ3FmZjdNOW1vRUpCdnVYb0JPNGNsS3RZMHY=", jsonPayload);

                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " GENERATE PAYMENT LINK PAYNNOW LOGIN RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(jsonResponse));

                            var apiResponse = JsonConvert.DeserializeObject<PaypalOrderGenerateResponse>(jsonResponse);

                            if (apiResponse.status == "CREATED")
                            {
                                var virtualName = "ANLOOK";
                                var virtualId = "paypal";
                                var link = apiResponse.links[1].href;
                                response.ResponseCode = "00";
                                response.ResponseMessage = "PAYMENT LINK SEND SUCCESSFULLY";
                                response.Response = new GeneratePaymentIntentResponse
                                {

                                    paymentLink = link,
                                };

                                //  https://graph.facebook.com/v17.0/114303904624110/messages
                                var requestWaUrl = "https://graph.facebook.com/v17.0/" + phoneNumberId + "/messages";
                                var sendGridToken = metaToken;

                                var apiRequest = new SendPaymentLinkAPIRequest
                                {
                                    messaging_product = "whatsapp",
                                    recipient_type = "individual",
                                    to = req.custMobile,
                                    type = "interactive",
                                    interactive = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIInteractive
                                    {
                                        type = "cta_url",
                                        header = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIHeader
                                        {
                                            type = "text",
                                            text = "Payment"
                                        },
                                        body = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIBody
                                        {
                                            text = "Tap the button below to pay for your order."
                                        },
                                        footer = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIFooter
                                        {
                                            text = "Thank You."
                                        },
                                        action = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIAction
                                        {
                                            name = "cta_url",
                                            parameters = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIParameters
                                            {
                                                display_text = "Pay Now",
                                                url = link
                                            }
                                        }
                                    }
                                };

                                var payload = JsonConvert.SerializeObject(apiRequest);
                                var whatsappUtilFunction = new WhatsappUtils();
                                var messageResponse = whatsappUtilFunction.sendMessage(requestWaUrl, sendGridToken, payload);

                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " SEND PAYMENT LINK WA RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(messageResponse));

                                var spUpdateResObj = await _OrderServices.updatePaymentLink(req.userid, req.orderId, "paypal", "paypal", link);

                            }
                        }
                        else if (gatewayID == "RAZORPAY")
                        {

                            var spGeneratePayinLinkResObj = await _OrderServices.generatePayinLink(req.userid, req.orderId, orderAmount, "order_payment_link");

                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "BUY Subscription PlanS " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(spGeneratePayinLinkResObj));


                            if (spGeneratePayinLinkResObj.Count() > 0)
                            {
                                var spGeneratePayinLinkResObj1 = spGeneratePayinLinkResObj.First();

                                if (spGeneratePayinLinkResObj1.Id == "Y")
                                {
                                    var paramArr2 = spGeneratePayinLinkResObj1.Extra.Split("|");
                                    var refId = paramArr2[0];
                                    var provider = paramArr2[1];
                                    // var gatewayID = paramArr2[2];
                                    var requestUrl = "https://payin.remittpe.com/api/Intent/generateIntent";
                                    var apiRequest = new PayinLinkGenerateRequest
                                    {
                                        amount = orderAmount,
                                        customerMobile = "9168805979",
                                        customerName = "Suhas",
                                        merchantId = "1033",
                                        merchantSecret = "920bce32ab64d80bc14e2e1ba49813b994f8cb0a",
                                        referenceId = refId
                                    };
                                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "BUY Subscription PlanS " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(apiRequest));

                                    var apiPayload = JsonConvert.SerializeObject(apiRequest);
                                    var BASIC_AUTH = "c3VwcG9ydEBhbmxvb2suY29tOnM1eTJUaWxzSnFKRGdKNUw=";
                                    var apiResponse = utilFunction.PostMethod1(requestUrl, BASIC_AUTH, apiPayload);

                                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "BUY Subscription PlanS " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse);

                                    var apiResponseDecoded = JsonConvert.DeserializeObject<GeneratePayinLinkAPIResponse>(apiResponse);

                                    if (apiResponseDecoded.upiIntent != null && apiResponseDecoded.upiIntent.Length > 5)
                                    {
                                        string upiintent = apiResponseDecoded.upiIntent;

                                        var link = upiintent;
                                        response.ResponseCode = "00";
                                        response.ResponseMessage = "PAYMENT LINK SEND SUCCESSFULLY";
                                        response.Response = new GeneratePaymentIntentResponse
                                        {
                                            paymentLink = link,
                                        };

                                        //  https://graph.facebook.com/v17.0/114303904624110/messages
                                        var requestWaUrl = "https://graph.facebook.com/v17.0/" + phoneNumberId + "/messages";
                                        var sendGridToken = metaToken;

                                        decimal subtotal = Convert.ToDecimal(orderAmount);
                                        decimal deliveryFee2 = 5.00M;
                                        decimal taxes = 0.60M;
                                        decimal otherFees = 0.0M;
                                        decimal total = subtotal + deliveryFee2 + taxes + otherFees;

                                        string orderSummary = $"🧾 **Order Summary**:\n" +
                                                              $"- 🛒 Subtotal: Rs.{subtotal:F2}\n" +
                                                              $"- 🚚 Delivery Fee: Rs.{deliveryFee:F2}\n" +
                                                              $"- 💰 Taxes: Rs.{taxes:F2}\n" +
                                                              $"- 🏷️ Other Fees: Rs.{otherFees:F2}\n" +
                                                              "----------------------\n" +
                                                              $"**💵 Total: Rs.{total:F2}**";

                                        var apiRequest2 = new SendPaymentLinkAPIRequest
                                        {
                                            messaging_product = "whatsapp",
                                            recipient_type = "individual",
                                            to = req.custMobile,
                                            type = "interactive",
                                            interactive = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIInteractive
                                            {
                                                type = "cta_url",
                                                header = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIHeader
                                                {
                                                    type = "text",
                                                    text = "Payment"
                                                },
                                                body = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIBody
                                                {
                                                    text = orderSummary
                                                },
                                                /*
                                                footer = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIFooter
                                                {
                                                    text = "Thank You."
                                                },
                                                */
                                                action = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIAction
                                                {
                                                    name = "cta_url",
                                                    parameters = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIParameters
                                                    {
                                                        display_text = "Pay Now",
                                                        url = link
                                                    }
                                                }
                                            }
                                        };

                                        var payload = JsonConvert.SerializeObject(apiRequest2);
                                        var whatsappUtilFunction = new WhatsappUtils();
                                        var messageResponse = whatsappUtilFunction.sendMessage(requestWaUrl, sendGridToken, payload);

                                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " SEND PAYMENT LINK WA RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(messageResponse));

                                        var spUpdateResObj = await _OrderServices.updatePaymentLink(req.userid, req.orderId, "razorpay", "razorpay", link);
                                    }

                                }

                            }
                        }
                        else if (gatewayID == "PHONEPE")
                        {

                            var spGeneratePayinLinkResObj = await _OrderServices.generatePayinLink(req.userid, req.orderId, orderAmount, "order_payment_link");

                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "BUY Subscription PlanS " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(spGeneratePayinLinkResObj));


                            if (spGeneratePayinLinkResObj.Count() > 0)
                            {
                                var spGeneratePayinLinkResObj1 = spGeneratePayinLinkResObj.First();

                                if (spGeneratePayinLinkResObj1.Id == "Y")
                                {
                                    var paramArr2 = spGeneratePayinLinkResObj1.Extra.Split("|");
                                    var refId = paramArr2[0];
                                    var provider = paramArr2[1];
                                    // var gatewayID = paramArr2[2];
                                    var requestUrl = "https://payin.remittpe.com/api/Intent/generateIntent";
                                    var apiRequest = new PayinLinkGenerateRequest
                                    {
                                        amount = orderAmount,
                                        customerMobile = "9168805979",
                                        customerName = "Suhas",
                                        merchantId = "1033",
                                        merchantSecret = "920bce32ab64d80bc14e2e1ba49813b994f8cb0a",
                                        referenceId = refId,
                                        return_link = "https://anlook.com/Dashboard"
                                    };
                                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "BUY Subscription PlanS " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(apiRequest));

                                    var apiPayload = JsonConvert.SerializeObject(apiRequest);
                                    var BASIC_AUTH = "cGd1c2VybmV3OlRlc3RAMTIzNDU=";
                                    var apiResponse = utilFunction.PostMethod1(requestUrl, BASIC_AUTH, apiPayload);

                                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "BUY Subscription PlanS " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse);

                                    var apiResponseDecoded = JsonConvert.DeserializeObject<GeneratePayinLinkAPIResponse>(apiResponse);

                                    if (apiResponseDecoded.upiIntent != null && apiResponseDecoded.upiIntent.Length > 5)
                                    {
                                        string upiintent = apiResponseDecoded.upiIntent;

                                        var link = upiintent;
                                        response.ResponseCode = "00";
                                        response.ResponseMessage = "PAYMENT LINK SEND SUCCESSFULLY";
                                        response.Response = new GeneratePaymentIntentResponse
                                        {
                                            paymentLink = link,
                                        };

                                        //  https://graph.facebook.com/v17.0/114303904624110/messages
                                        var requestWaUrl = "https://graph.facebook.com/v17.0/" + phoneNumberId + "/messages";
                                        var sendGridToken = metaToken;

                                        decimal subtotal = Convert.ToDecimal(orderAmount);
                                        // decimal deliveryFee = 19.00M;
                                        decimal taxes = 0.0M;
                                        decimal otherFees = 0.0M;
                                        decimal total = subtotal + Convert.ToDecimal(deliveryFee) + taxes + otherFees - Convert.ToDecimal(discount);

                                        string orderSummary = $"🧾 **Order Summary**:\n" +
                                                              $"- 🛒 Subtotal: Rs.{subtotal:F2}\n" +
                                                              $"- 💰 Discount: Rs.{discount:F2}\n" +
                                                              $"- 🚚 Delivery Fee: Rs.{deliveryFee:F2}\n" +
                                                              $"- 💰 Taxes: Rs.{taxes:F2}\n" +
                                                              // $"- 🏷️ Other Fees: Rs.{otherFees:F2}\n" +
                                                              "----------------------\n" +
                                                              $"**💵 Total: Rs.{total:F2}**";

                                        var apiRequest2 = new SendPaymentLinkAPIRequest
                                        {
                                            messaging_product = "whatsapp",
                                            recipient_type = "individual",
                                            to = req.custMobile,
                                            type = "interactive",
                                            interactive = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIInteractive
                                            {
                                                type = "cta_url",
                                                /*
                                                header = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIHeader
                                                {
                                                    type = "text",
                                                    text = "Payment"
                                                },
                                                */
                                                body = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIBody
                                                {
                                                    text = orderSummary
                                                },
                                                /*
                                                footer = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIFooter
                                                {
                                                    text = "Thank You."
                                                },
                                                */
                                                action = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIAction
                                                {
                                                    name = "cta_url",
                                                    parameters = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIParameters
                                                    {
                                                        display_text = "Pay Now",
                                                        url = link
                                                    }
                                                }
                                            }
                                        };

                                        var payload = JsonConvert.SerializeObject(apiRequest2);
                                        var whatsappUtilFunction = new WhatsappUtils();
                                        var messageResponse = whatsappUtilFunction.sendMessage(requestWaUrl, sendGridToken, payload);

                                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " PHONEPE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(messageResponse));

                                        var spUpdateResObj = await _OrderServices.updatePaymentLink(req.userid, req.orderId, "phonepe", "phonepe", link);

                                        var messageToSave = WhatsappUtils.RemoveEmojis(orderSummary);

                                        await _OrderServices.insertWhatsappConversationV3(phoneNumberId, req.custMobile, messageToSave, "", "1", "text", "");

                                        await _OrderServices.insertWhatsappConversationV3(phoneNumberId, req.custMobile, "Pay Now", "", "1", "button", "");
                                    }

                                }

                            }
                        }
                        else if (gatewayID == "PHONEPE_FLOW")
                        {

                            var spGeneratePayinLinkResObj = await _OrderServices.generatePayinLink(req.userid, req.orderId, orderAmount, "order_payment_link");

                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "BUY Subscription PlanS " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(spGeneratePayinLinkResObj));


                            if (spGeneratePayinLinkResObj.Count() > 0)
                            {
                                var spGeneratePayinLinkResObj1 = spGeneratePayinLinkResObj.First();

                                if (spGeneratePayinLinkResObj1.Id == "Y")
                                {
                                    var paramArr2 = spGeneratePayinLinkResObj1.Extra.Split("|");
                                    var refId = paramArr2[0];
                                    var provider = paramArr2[1];
                                    // var gatewayID = paramArr2[2];
                                    var requestUrl = "https://payin.remittpe.com/api/Intent/generateIntent";
                                    var apiRequest = new PayinLinkGenerateRequest
                                    {
                                        amount = orderAmount,
                                        customerMobile = "9168805979",
                                        customerName = "Suhas",
                                        merchantId = "1033",
                                        merchantSecret = "920bce32ab64d80bc14e2e1ba49813b994f8cb0a",
                                        referenceId = refId,
                                        return_link = "https://anlook.com/Dashboard"
                                    };
                                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "BUY Subscription PlanS " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(apiRequest));

                                    var apiPayload = JsonConvert.SerializeObject(apiRequest);
                                    var BASIC_AUTH = "cGd1c2VybmV3OlRlc3RAMTIzNDU=";
                                    var apiResponse = utilFunction.PostMethod1(requestUrl, BASIC_AUTH, apiPayload);

                                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "BUY Subscription PlanS " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse);

                                    var apiResponseDecoded = JsonConvert.DeserializeObject<GeneratePayinLinkAPIResponse>(apiResponse);

                                    if (apiResponseDecoded.upiIntent != null && apiResponseDecoded.upiIntent.Length > 5)
                                    {
                                        string upiintent = apiResponseDecoded.upiIntent;

                                        // var link = "https://razorpay.com/auth";
                                        response.ResponseCode = "00";
                                        response.ResponseMessage = "PAYMENT LINK SEND SUCCESSFULLY";
                                        response.Response = new GeneratePaymentIntentResponse
                                        {
                                            paymentLink = upiintent,
                                        };

                                        var spOrderObj = await _OrderServices.getPrintReceiptDataV3(req.orderId);

                                        if (spOrderObj.Count() > 0)
                                        {
                                            var spOrderObj1 = spOrderObj.ToList();

                                            var groupedList = spOrderObj1.GroupBy(m => m.orderid)
                                             .Select(g => new GetCatalogOrdersSPResponse2
                                             {
                                                 id = g.First().id,
                                                 customer_mobile = g.First().customer_mobile,
                                                 orderType = g.First().orderType,
                                                 daily_order_id = g.First().daily_order_id,
                                                 fk_catalog_id = g.First().fk_catalog_id,
                                                 customer_name = g.First().customer_name,
                                                 fk_user_id = g.First().fk_user_id,
                                                 latitude = g.First().latitude,
                                                 longitude = g.First().longitude,
                                                 order_date = g.First().order_date,
                                                 update = g.First().update,
                                                 vendor_response = g.First().vendor_response,
                                                 currency = g.First().currency,
                                                 orderid = g.First().orderid,
                                                 status = g.First().status,
                                                 time = g.First().time,
                                                 remark = g.First().remark,
                                                 address_json = g.First().address_json,
                                                 address_line = g.First().address_line,
                                                 totalOrderPrice = g.First().totalOrderPrice,
                                                 charges = g.First().charges,
                                                 gst = g.First().gst,
                                                 payment_status = g.First().payment_status,
                                                 pay_amount = g.First().pay_amount,
                                                 delivery_person_name = g.First().delivery_person_name,
                                                 delivery_person_number = g.First().delivery_person_number,
                                                 kitchen_note = g.First().kitchen_note,
                                                 delivery_fee = g.First().delivery_fee,
                                                 discount_amount = g.First().discount_amount,
                                                 discount_percentage = g.First().discount_percentage,
                                                 other_fee = g.First().other_fee,
                                                 table_no = g.First().table_no,
                                                 subtotal = g.First().subtotal,
                                                 items = g.Select(m => new GetCatalogOrdersSPResponseItem
                                                 {
                                                     id = m.id,
                                                     item_price = m.item_price,
                                                     product_id = m.product_id,
                                                     quantity = m.quantity,
                                                     total_price = m.total_price,
                                                     item_id = m.item_id,
                                                     item_name = m.item_name

                                                 }).ToList()
                                             }).ToList();

                                            var item = groupedList[0];

                                            var items = item.items.Select(it => new ReviewOrderMetaFlowItem
                                            {
                                                retailer_id = req.orderId,
                                                name = it.item_name,
                                                amount = new ReviewOrderMetaFlowAmount
                                                {
                                                    value = it.item_price,
                                                    offset = 100
                                                },
                                                sale_amount = new ReviewOrderMetaFlowSaleAmount
                                                {
                                                    value = it.item_price,
                                                    offset = 100
                                                },
                                                quantity = it.quantity
                                            }).ToList();


                                            ReviewOrderMetaFlow apiReviewRequest = new ReviewOrderMetaFlow
                                            {
                                                messaging_product = "whatsapp",
                                                recipient_type = "individual",
                                                to = req.custMobile,
                                                type = "interactive",
                                                interactive = new ReviewOrderMetaFlowInteractive
                                                {
                                                    type = "order_details",
                                                    header = new ReviewOrderMetaFlowHeader
                                                    {
                                                        type = "image",
                                                        image = new ReviewOrderMetaFlowImage
                                                        {
                                                            link = "https://upload.wikimedia.org/wikipedia/commons/thumb/3/3b/Home_made_sour_dough_bread.jpg/640px-Home_made_sour_dough_bread.jpg"
                                                        }
                                                    },
                                                    body = new ReviewOrderMetaFlowBody
                                                    {
                                                        text = "Thank you for your order! 🎊 We’re excited to let you know that your order has been confirmed and is now being processed."
                                                    },
                                                    action = new ReviewOrderMetaFlowAction
                                                    {
                                                        name = "review_and_pay",
                                                        parameters = new ReviewOrderMetaFlowParameters
                                                        {
                                                            reference_id = req.orderId,
                                                            type = "digital-goods",
                                                            payment_type = "upi",
                                                            payment_settings = new List<ReviewOrderMetaFlowPaymentSetting>
                                                            {
                                                                new ReviewOrderMetaFlowPaymentSetting
                                                                {
                                                                    type = "payment_link",
                                                                    payment_link = new ReviewOrderMetaFlowPaymentLink
                                                                    {
                                                                        uri = upiintent
                                                                    }
                                                                }
                                                            },
                                                            currency = "INR",
                                                            total_amount = new ReviewOrderMetaFlowTotalAmount
                                                            {
                                                                value = item.totalOrderPrice,
                                                                offset = 100
                                                            },
                                                            order = new ReviewOrderMetaFlowOrder
                                                            {
                                                                status = "pending",
                                                                items = items,
                                                                subtotal = new ReviewOrderMetaFlowSubtotal
                                                                {
                                                                    value = item.subtotal,
                                                                    offset = 100
                                                                },
                                                                tax = new ReviewOrderMetaFlowTax
                                                                {
                                                                    value = "0",
                                                                    offset = 100,
                                                                    description = "other charges"
                                                                },
                                                                shipping = new ReviewOrderMetaFlowShipping
                                                                {
                                                                    value = item.delivery_fee,
                                                                    offset = 100,
                                                                    description = "delivery charge"
                                                                },
                                                                discount = new ReviewOrderMetaFlowDiscount
                                                                {
                                                                    value = 0,
                                                                    offset = 100,
                                                                    description = "coupons",
                                                                    discount_program_name = "optional_text"
                                                                }
                                                            }
                                                        }
                                                    }
                                                }
                                            };


                                            var spCredentialsObj = await _OrderServices.getWhatsappCredentials(req.userid, "");

                                            if (spCredentialsObj.Count() > 0)
                                            {
                                                var spCredentialsObj1 = spCredentialsObj.First();
                                                var requestWaUrl = "https://graph.facebook.com/v17.0/" + spCredentialsObj1.phone_no_id + "/messages";
                                                var sendGridToken = spCredentialsObj1.token;
                                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " META API REQUEST " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(apiReviewRequest));

                                                var utilFunction = new WhatsappUtils();
                                                var payload = JsonConvert.SerializeObject(apiReviewRequest);

                                                var apiResponse2 = utilFunction.sendMessage(requestWaUrl, sendGridToken, payload);

                                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " META API RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse2);


                                                var responseObj = JsonConvert.DeserializeObject<ExecuteTemplateApiResponse>(apiResponse2);

                                                var trackId = responseObj.messages[0].id;
                                            }

                                            response.ResponseCode = "00";
                                            response.ResponseMessage = "Order Details Fetched Successfully";
                                            response.Response = groupedList;

                                        }

                                        // CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " PHONEPE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(messageResponse));

                                        var spUpdateResObj = await _OrderServices.updatePaymentLink(req.userid, req.orderId, "phonepe", "phonepe", upiintent);

                                        // var messageToSave = WhatsappUtils.RemoveEmojis(orderSummary);

                                        // await _OrderServices.insertWhatsappConversationV3(phoneNumberId, req.custMobile, messageToSave, "", "1", "text", "");

                                        await _OrderServices.insertWhatsappConversationV3(phoneNumberId, req.custMobile, "Pay Now", "", "1", "button", "");
                                    }

                                }

                            }
                        }
                        else if (gatewayID == "PHONEPE3")
                        {

                            var spGeneratePayinLinkResObj = await _OrderServices.generatePayinLink(req.userid, req.orderId, orderAmount, "order_payment_link");

                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " PHONEPE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(spGeneratePayinLinkResObj));


                            if (spGeneratePayinLinkResObj.Count() > 0)
                            {
                                var spGeneratePayinLinkResObj1 = spGeneratePayinLinkResObj.First();

                                if (spGeneratePayinLinkResObj1.Id == "Y")
                                {
                                    var paramArr2 = spGeneratePayinLinkResObj1.Extra.Split("|");
                                    var refId = paramArr2[0];
                                    var provider = paramArr2[1];
                                    // var gatewayID = paramArr2[2];
                                    var requestUrl = "https://bumppy.in/payment_gateway/phonepe_pg/v1/request.php";
                                    var apiRequest = new PayinLinkGenerateRequest
                                    {
                                        amount = payAmount,
                                        customerMobile = "9168805979",
                                        customerName = "Suhas",
                                        merchantId = "1033",
                                        merchantSecret = "920bce32ab64d80bc14e2e1ba49813b994f8cb0a",
                                        referenceId = refId
                                    };
                                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "PHONEPE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(apiRequest));

                                    var apiPayload = JsonConvert.SerializeObject(apiRequest);
                                    var BASIC_AUTH = "c3VwcG9ydEBhbmxvb2suY29tOnM1eTJUaWxzSnFKRGdKNUw=";
                                    var apiResponse = utilFunction.PostMethod1(requestUrl, BASIC_AUTH, apiPayload);

                                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "PHONEPE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse);

                                    var apiResponseDecoded = JsonConvert.DeserializeObject<GeneratePayinLinkAPIResponse>(apiResponse);

                                    if (true || (apiResponseDecoded.upiIntent != null && apiResponseDecoded.upiIntent.Length > 5))
                                    {
                                        // string upiintent = apiResponseDecoded.upiIntent;

                                        var link = "https://razorpay.com/auth";
                                        response.ResponseCode = "00";
                                        response.ResponseMessage = "PAYMENT LINK SEND SUCCESSFULLY";
                                        response.Response = new GeneratePaymentIntentResponse
                                        {
                                            paymentLink = link,
                                        };

                                        var spOrderObj = await _OrderServices.getPrintReceiptDataV3(req.orderId);

                                        if (spOrderObj.Count() > 0)
                                        {
                                            var spOrderObj1 = spOrderObj.ToList();

                                            var groupedList = spOrderObj1.GroupBy(m => m.orderid)
                                             .Select(g => new GetCatalogOrdersSPResponse2
                                             {
                                                 id = g.First().id,
                                                 customer_mobile = g.First().customer_mobile,
                                                 orderType = g.First().orderType,
                                                 daily_order_id = g.First().daily_order_id,
                                                 fk_catalog_id = g.First().fk_catalog_id,
                                                 customer_name = g.First().customer_name,
                                                 fk_user_id = g.First().fk_user_id,
                                                 latitude = g.First().latitude,
                                                 longitude = g.First().longitude,
                                                 order_date = g.First().order_date,
                                                 update = g.First().update,
                                                 vendor_response = g.First().vendor_response,
                                                 currency = g.First().currency,
                                                 orderid = g.First().orderid,
                                                 status = g.First().status,
                                                 time = g.First().time,
                                                 remark = g.First().remark,
                                                 address_json = g.First().address_json,
                                                 address_line = g.First().address_line,
                                                 totalOrderPrice = g.First().totalOrderPrice,
                                                 charges = g.First().charges,
                                                 gst = g.First().gst,
                                                 payment_status = g.First().payment_status,
                                                 pay_amount = g.First().pay_amount,
                                                 delivery_person_name = g.First().delivery_person_name,
                                                 delivery_person_number = g.First().delivery_person_number,
                                                 kitchen_note = g.First().kitchen_note,
                                                 delivery_fee = g.First().delivery_fee,
                                                 discount_amount = g.First().discount_amount,
                                                 discount_percentage = g.First().discount_percentage,
                                                 other_fee = g.First().other_fee,
                                                 table_no = g.First().table_no,
                                                 subtotal = g.First().subtotal,
                                                 items = g.Select(m => new GetCatalogOrdersSPResponseItem
                                                 {
                                                     id = m.id,
                                                     item_price = m.item_price,
                                                     product_id = m.product_id,
                                                     quantity = m.quantity,
                                                     total_price = m.total_price,
                                                     item_id = m.item_id,
                                                     item_name = m.item_name

                                                 }).ToList()
                                             }).ToList();

                                            var item = groupedList[0];

                                            var items = item.items.Select(it => new ReviewOrderMetaFlowItem
                                            {
                                                retailer_id = req.orderId,
                                                name = it.item_name,
                                                amount = new ReviewOrderMetaFlowAmount
                                                {
                                                    value = it.item_price,
                                                    offset = 100
                                                },
                                                sale_amount = new ReviewOrderMetaFlowSaleAmount
                                                {
                                                    value = it.item_price,
                                                    offset = 100
                                                },
                                                quantity = it.quantity
                                            }).ToList();


                                            ReviewOrderMetaFlow apiReviewRequest = new ReviewOrderMetaFlow
                                            {
                                                messaging_product = "whatsapp",
                                                recipient_type = "individual",
                                                to = req.custMobile,
                                                type = "interactive",
                                                interactive = new ReviewOrderMetaFlowInteractive
                                                {
                                                    type = "order_details",
                                                    header = new ReviewOrderMetaFlowHeader
                                                    {
                                                        type = "image",
                                                        image = new ReviewOrderMetaFlowImage
                                                        {
                                                            link = "https://upload.wikimedia.org/wikipedia/commons/thumb/3/3b/Home_made_sour_dough_bread.jpg/640px-Home_made_sour_dough_bread.jpg"
                                                        }
                                                    },
                                                    body = new ReviewOrderMetaFlowBody
                                                    {
                                                        text = "Thank you for your order! 🎊 We’re excited to let you know that your order has been confirmed and is now being processed."
                                                    },
                                                    action = new ReviewOrderMetaFlowAction
                                                    {
                                                        name = "review_and_pay",
                                                        parameters = new ReviewOrderMetaFlowParameters
                                                        {
                                                            reference_id = req.orderId,
                                                            type = "digital-goods",
                                                            payment_type = "upi",
                                                            payment_settings = new List<ReviewOrderMetaFlowPaymentSetting>
                                                            {
                                                                new ReviewOrderMetaFlowPaymentSetting
                                                                {
                                                                    type = "payment_link",
                                                                    payment_link = new ReviewOrderMetaFlowPaymentLink
                                                                    {
                                                                        uri = link
                                                                    }
                                                                }
                                                            },
                                                            currency = "INR",
                                                            total_amount = new ReviewOrderMetaFlowTotalAmount
                                                            {
                                                                value = item.totalOrderPrice,
                                                                offset = 100
                                                            },
                                                            order = new ReviewOrderMetaFlowOrder
                                                            {
                                                                status = "pending",
                                                                items = items,
                                                                subtotal = new ReviewOrderMetaFlowSubtotal
                                                                {
                                                                    value = item.subtotal,
                                                                    offset = 100
                                                                },
                                                                tax = new ReviewOrderMetaFlowTax
                                                                {
                                                                    value = "0",
                                                                    offset = 100,
                                                                    description = "other charges"
                                                                },
                                                                shipping = new ReviewOrderMetaFlowShipping
                                                                {
                                                                    value = item.delivery_fee,
                                                                    offset = 100,
                                                                    description = "delivery charge"
                                                                },
                                                                discount = new ReviewOrderMetaFlowDiscount
                                                                {
                                                                    value = 0,
                                                                    offset = 100,
                                                                    description = "coupons",
                                                                    discount_program_name = "optional_text"
                                                                }
                                                            }
                                                        }
                                                    }
                                                }
                                            };


                                            var spCredentialsObj = await _OrderServices.getWhatsappCredentials(req.userid, "");

                                            if (spCredentialsObj.Count() > 0)
                                            {
                                                var spCredentialsObj1 = spCredentialsObj.First();
                                                var requestWaUrl = "https://graph.facebook.com/v17.0/" + spCredentialsObj1.phone_no_id + "/messages";
                                                var sendGridToken = spCredentialsObj1.token;
                                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " META API REQUEST " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(apiReviewRequest));

                                                var utilFunction = new WhatsappUtils();
                                                var payload = JsonConvert.SerializeObject(apiReviewRequest);

                                                var apiResponse2 = utilFunction.sendMessage(requestWaUrl, sendGridToken, payload);

                                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " META API RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse2);


                                                var responseObj = JsonConvert.DeserializeObject<ExecuteTemplateApiResponse>(apiResponse2);

                                                var trackId = responseObj.messages[0].id;
                                            }

                                            response.ResponseCode = "00";
                                            response.ResponseMessage = "Order Details Fetched Successfully";
                                            response.Response = groupedList;

                                        }

                                        // CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " PHONEPE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(messageResponse));

                                        var spUpdateResObj = await _OrderServices.updatePaymentLink(req.userid, req.orderId, "phonepe", "phonepe", link);

                                        // var messageToSave = WhatsappUtils.RemoveEmojis(orderSummary);

                                        // await _OrderServices.insertWhatsappConversationV3(phoneNumberId, req.custMobile, messageToSave, "", "1", "text", "");

                                        await _OrderServices.insertWhatsappConversationV3(phoneNumberId, req.custMobile, "Pay Now", "", "1", "button", "");
                                    }

                                }

                            }
                        }
                        else if (gatewayID == "PHONEPE2")
                        {

                            var spGeneratePayinLinkResObj = await _OrderServices.generatePayinLink(req.userid, req.orderId, orderAmount, "order_payment_link");

                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " PHONEPE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(spGeneratePayinLinkResObj));


                            if (spGeneratePayinLinkResObj.Count() > 0)
                            {
                                var spGeneratePayinLinkResObj1 = spGeneratePayinLinkResObj.First();

                                if (spGeneratePayinLinkResObj1.Id == "Y")
                                {
                                    var paramArr2 = spGeneratePayinLinkResObj1.Extra.Split("|");
                                    var refId = paramArr2[0];
                                    var provider = paramArr2[1];
                                    // var gatewayID = paramArr2[2];
                                    var requestUrl = "https://bumppy.in/payment_gateway/phonepe_pg/v1/request.php";
                                    var apiRequest = new PayinLinkGenerateRequest
                                    {
                                        amount = payAmount,
                                        customerMobile = "9168805979",
                                        customerName = "Suhas",
                                        merchantId = "1033",
                                        merchantSecret = "920bce32ab64d80bc14e2e1ba49813b994f8cb0a",
                                        referenceId = refId
                                    };
                                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "PHONEPE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(apiRequest));

                                    var apiPayload = JsonConvert.SerializeObject(apiRequest);
                                    var BASIC_AUTH = "c3VwcG9ydEBhbmxvb2suY29tOnM1eTJUaWxzSnFKRGdKNUw=";
                                    var apiResponse = utilFunction.PostMethod1(requestUrl, BASIC_AUTH, apiPayload);

                                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "PHONEPE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse);

                                    var apiResponseDecoded = JsonConvert.DeserializeObject<GeneratePayinLinkAPIResponse>(apiResponse);

                                    if (apiResponseDecoded.upiIntent != null && apiResponseDecoded.upiIntent.Length > 5)
                                    {
                                        string upiintent = apiResponseDecoded.upiIntent;

                                        var link = upiintent;
                                        response.ResponseCode = "00";
                                        response.ResponseMessage = "PAYMENT LINK SEND SUCCESSFULLY";
                                        response.Response = new GeneratePaymentIntentResponse
                                        {
                                            paymentLink = link,
                                        };

                                        //  https://graph.facebook.com/v17.0/114303904624110/messages
                                        var requestWaUrl = "https://graph.facebook.com/v17.0/" + phoneNumberId + "/messages";
                                        var sendGridToken = metaToken;

                                        decimal subtotal = Convert.ToDecimal(orderAmount);
                                        // decimal deliveryFee = 19.00M;
                                        decimal taxes = 0.0M;
                                        decimal otherFees = 0.0M;
                                        decimal total = subtotal + Convert.ToDecimal(deliveryFee) + taxes + otherFees - Convert.ToDecimal(discount);

                                        string orderSummary = $"🧾 **Order Summary**:\n" +
                                                              $"- 🛒 Subtotal: Rs.{subtotal:F2}\n" +
                                                              $"- 💰 Discount: Rs.{discount:F2}\n" +
                                                              $"- 🚚 Delivery Fee: Rs.{deliveryFee:F2}\n" +
                                                              $"- 💰 Taxes: Rs.{taxes:F2}\n" +
                                                              // $"- 🏷️ Other Fees: Rs.{otherFees:F2}\n" +
                                                              "----------------------\n" +
                                                              $"**💵 Total: Rs.{total:F2}**";

                                        var apiRequest2 = new SendPaymentLinkAPIRequest
                                        {
                                            messaging_product = "whatsapp",
                                            recipient_type = "individual",
                                            to = req.custMobile,
                                            type = "interactive",
                                            interactive = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIInteractive
                                            {
                                                type = "cta_url",
                                                /*
                                                header = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIHeader
                                                {
                                                    type = "text",
                                                    text = "Payment"
                                                },
                                                */
                                                body = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIBody
                                                {
                                                    text = orderSummary
                                                },
                                                /*
                                                footer = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIFooter
                                                {
                                                    text = "Thank You."
                                                },
                                                */
                                                action = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIAction
                                                {
                                                    name = "cta_url",
                                                    parameters = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIParameters
                                                    {
                                                        display_text = "Pay Now",
                                                        url = link
                                                    }
                                                }
                                            }
                                        };

                                        var payload = JsonConvert.SerializeObject(apiRequest2);
                                        var whatsappUtilFunction = new WhatsappUtils();
                                        var messageResponse = whatsappUtilFunction.sendMessage(requestWaUrl, sendGridToken, payload);

                                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " PHONEPE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(messageResponse));

                                        var spUpdateResObj = await _OrderServices.updatePaymentLink(req.userid, req.orderId, "phonepe", "phonepe", link);

                                        var messageToSave = WhatsappUtils.RemoveEmojis(orderSummary);

                                        await _OrderServices.insertWhatsappConversationV3(phoneNumberId, req.custMobile, messageToSave, "", "1", "text", "");

                                        await _OrderServices.insertWhatsappConversationV3(phoneNumberId, req.custMobile, "Pay Now", "", "1", "button", "");
                                    }

                                }

                            }
                        }
                        else if (gatewayID == "RAZORPAY_GATEWAY")
                        {

                            var spGeneratePayinLinkResObj = await _OrderServices.generatePayinLink(req.userid, req.orderId, orderAmount, "order_payment_link");

                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "BUY Subscription PlanS " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(spGeneratePayinLinkResObj));


                            if (spGeneratePayinLinkResObj.Count() > 0)
                            {
                                var spGeneratePayinLinkResObj1 = spGeneratePayinLinkResObj.First();

                                if (spGeneratePayinLinkResObj1.Id == "Y")
                                {
                                    var paramArr2 = spGeneratePayinLinkResObj1.Extra.Split("|");
                                    var refId = paramArr2[0];
                                    var provider = paramArr2[1];
                                    // var gatewayID = paramArr2[2];
                                    var requestUrl = "https://payin.remittpe.com/api/Intent/v2/generateIntent";
                                    var apiRequest = new PayinLinkGenerateRequest
                                    {
                                        amount = orderAmount,
                                        customerMobile = "9168805979",
                                        customerName = "Suhas",
                                        merchantId = "1033",
                                        merchantSecret = "920bce32ab64d80bc14e2e1ba49813b994f8cb0a",
                                        referenceId = refId
                                    };
                                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "BUY Subscription PlanS " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(apiRequest));

                                    var apiPayload = JsonConvert.SerializeObject(apiRequest);
                                    var BASIC_AUTH = "c3VwcG9ydEBhbmxvb2suY29tOnM1eTJUaWxzSnFKRGdKNUw=";
                                    var apiResponse = utilFunction.PostMethod1(requestUrl, BASIC_AUTH, apiPayload);

                                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "BUY Subscription PlanS " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse);

                                    var apiResponseDecoded = JsonConvert.DeserializeObject<GeneratePayinLinkAPIResponse>(apiResponse);

                                    if (apiResponseDecoded.upiIntent != null && apiResponseDecoded.upiIntent.Length > 5)
                                    {
                                        string upiintent = apiResponseDecoded.upiIntent;

                                        var link = upiintent;
                                        response.ResponseCode = "00";
                                        response.ResponseMessage = "PAYMENT LINK SEND SUCCESSFULLY";
                                        response.Response = new GeneratePaymentIntentResponse
                                        {
                                            paymentLink = link,
                                        };

                                        var spOrderObj = await _OrderServices.getPrintReceiptDataV3(req.orderId);

                                        if (spOrderObj.Count() > 0)
                                        {
                                            var spOrderObj1 = spOrderObj.ToList();

                                            var groupedList = spOrderObj1.GroupBy(m => m.orderid)
                                             .Select(g => new GetCatalogOrdersSPResponse2
                                             {
                                                 id = g.First().id,
                                                 customer_mobile = g.First().customer_mobile,
                                                 orderType = g.First().orderType,
                                                 daily_order_id = g.First().daily_order_id,
                                                 fk_catalog_id = g.First().fk_catalog_id,
                                                 customer_name = g.First().customer_name,
                                                 fk_user_id = g.First().fk_user_id,
                                                 latitude = g.First().latitude,
                                                 longitude = g.First().longitude,
                                                 order_date = g.First().order_date,
                                                 update = g.First().update,
                                                 vendor_response = g.First().vendor_response,
                                                 currency = g.First().currency,
                                                 orderid = g.First().orderid,
                                                 status = g.First().status,
                                                 time = g.First().time,
                                                 remark = g.First().remark,
                                                 address_json = g.First().address_json,
                                                 address_line = g.First().address_line,
                                                 totalOrderPrice = g.First().totalOrderPrice,
                                                 charges = g.First().charges,
                                                 gst = g.First().gst,
                                                 payment_status = g.First().payment_status,
                                                 pay_amount = g.First().pay_amount,
                                                 delivery_person_name = g.First().delivery_person_name,
                                                 delivery_person_number = g.First().delivery_person_number,
                                                 kitchen_note = g.First().kitchen_note,
                                                 delivery_fee = g.First().delivery_fee,
                                                 discount_amount = g.First().discount_amount,
                                                 discount_percentage = g.First().discount_percentage,
                                                 other_fee = g.First().other_fee,
                                                 table_no = g.First().table_no,
                                                 subtotal = g.First().subtotal,
                                                 items = g.Select(m => new GetCatalogOrdersSPResponseItem
                                                 {
                                                     id = m.id,
                                                     item_price = m.item_price,
                                                     product_id = m.product_id,
                                                     quantity = m.quantity,
                                                     total_price = m.total_price,
                                                     item_id = m.item_id,
                                                     item_name = m.item_name

                                                 }).ToList()
                                             }).ToList();

                                            var item = groupedList[0];

                                            var items = item.items.Select(it => new ReviewOrderMetaFlowItem
                                            {
                                                retailer_id = req.orderId,
                                                name = it.item_name,
                                                amount = new ReviewOrderMetaFlowAmount
                                                {
                                                    value = it.item_price,
                                                    offset = 100
                                                },
                                                sale_amount = new ReviewOrderMetaFlowSaleAmount
                                                {
                                                    value = it.item_price,
                                                    offset = 100
                                                },
                                                quantity = it.quantity
                                            }).ToList();

                                            string message = "Thank you for your order! 🎊 We’re excited to let you know that your order has been confirmed and is now being processed.";
                                            string messageToSave = "Thank you for your order! We’re excited to let you know that your order has been confirmed and is now being processed.";
                                            ReviewOrderMetaFlow apiReviewRequest = new ReviewOrderMetaFlow
                                            {
                                                messaging_product = "whatsapp",
                                                recipient_type = "individual",
                                                to = req.custMobile,
                                                type = "interactive",
                                                interactive = new ReviewOrderMetaFlowInteractive
                                                {
                                                    type = "order_details",
                                                    header = new ReviewOrderMetaFlowHeader
                                                    {
                                                        type = "image",
                                                        image = new ReviewOrderMetaFlowImage
                                                        {
                                                            link = "https://upload.wikimedia.org/wikipedia/commons/thumb/3/3b/Home_made_sour_dough_bread.jpg/640px-Home_made_sour_dough_bread.jpg"
                                                        }
                                                    },
                                                    body = new ReviewOrderMetaFlowBody
                                                    {
                                                        text = message
                                                    },
                                                    action = new ReviewOrderMetaFlowAction
                                                    {
                                                        name = "review_and_pay",
                                                        parameters = new ReviewOrderMetaFlowParameters
                                                        {
                                                            reference_id = req.orderId,
                                                            type = "digital-goods",
                                                            payment_type = "upi",
                                                            payment_settings = new List<ReviewOrderMetaFlowPaymentSetting>
                                                            {
                                                                new ReviewOrderMetaFlowPaymentSetting
                                                                {
                                                                    type = "payment_link",
                                                                    payment_link = new ReviewOrderMetaFlowPaymentLink
                                                                    {
                                                                        uri = link
                                                                    }
                                                                }
                                                            },
                                                            currency = "INR",
                                                            total_amount = new ReviewOrderMetaFlowTotalAmount
                                                            {
                                                                value = item.totalOrderPrice,
                                                                offset = 100
                                                            },
                                                            order = new ReviewOrderMetaFlowOrder
                                                            {
                                                                status = "pending",
                                                                items = items,
                                                                subtotal = new ReviewOrderMetaFlowSubtotal
                                                                {
                                                                    value = item.subtotal,
                                                                    offset = 100
                                                                },
                                                                tax = new ReviewOrderMetaFlowTax
                                                                {
                                                                    value = "0",
                                                                    offset = 100,
                                                                    description = "other charges"
                                                                },
                                                                shipping = new ReviewOrderMetaFlowShipping
                                                                {
                                                                    value = item.delivery_fee,
                                                                    offset = 100,
                                                                    description = "delivery charge"
                                                                },
                                                                discount = new ReviewOrderMetaFlowDiscount
                                                                {
                                                                    value = 0,
                                                                    offset = 100,
                                                                    description = "coupons",
                                                                    discount_program_name = "optional_text"
                                                                }
                                                            }
                                                        }
                                                    }
                                                }
                                            };


                                            var spCredentialsObj = await _OrderServices.getWhatsappCredentials(req.userid, "");

                                            if (spCredentialsObj.Count() > 0)
                                            {
                                                var spCredentialsObj1 = spCredentialsObj.First();
                                                var requestWaUrl = "https://graph.facebook.com/v17.0/" + spCredentialsObj1.phone_no_id + "/messages";
                                                var sendGridToken = spCredentialsObj1.token;
                                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " META API REQUEST " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(apiReviewRequest));

                                                var utilFunction = new WhatsappUtils();
                                                var payload = JsonConvert.SerializeObject(apiReviewRequest);

                                                var apiResponse2 = utilFunction.sendMessage(requestWaUrl, sendGridToken, payload);

                                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " META API RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse2);


                                                var responseObj = JsonConvert.DeserializeObject<ExecuteTemplateApiResponse>(apiResponse2);

                                                var trackId = responseObj.messages[0].id;
                                                var totalQuantity = 0;

                                                foreach (var orderItem in spOrderObj1)
                                                {
                                                    totalQuantity += Convert.ToInt32(orderItem.quantity);
                                                }
                                                var messageToSave2 = JsonConvert.SerializeObject(new OrderReviewPayloadResponse
                                                {
                                                    message = messageToSave,
                                                    itemName = spOrderObj1[0].item_name,
                                                    orderId = spOrderObj1[0].orderid,
                                                    quantity = totalQuantity,
                                                    total = spOrderObj1[0].totalOrderPrice,
                                                });

                                                var spRes = await _OrderServices.insertWhatsappConversationV3(phoneNumberId, req.custMobile, messageToSave2, "", "1", "order_review", "");

                                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " ORDER REVIEW SP RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + spRes);

                                                // var spRes1 = await _OrderServices.insertWhatsappConversationV3(phoneNumberId, req.custMobile, "Review and pay", "", "1", "button", "");

                                                // CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " SP RESPONSE 2 " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + spRes1);

                                                // var spRes2 = await _OrderServices.insertWhatsappConversationV3(phoneNumberId, req.custMobile, "Pay now", "", "1", "button", "");

                                                // CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " SP RESPONSE 3 " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + spRes2);
                                            }

                                            response.ResponseCode = "00";
                                            response.ResponseMessage = "Order Details Fetched Successfully";
                                            response.Response = groupedList;

                                        }

                                        // CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " PHONEPE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(messageResponse));

                                        var spUpdateResObj = await _OrderServices.updatePaymentLink(req.userid, req.orderId, "razorpay", "razorpay", link);

                                    }

                                }

                            }
                        }
                        return Ok(response);

                    }
                    response.ResponseMessage = spResObj1.Message;
                    response.Response = spResObj1;
                }

                return Ok(response);
            }
            catch (Exception ex)
            {
                response.ResponseMessage = ex.Message;

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " EXCEPTION GENERATE PAYMENT LINK " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok(response);
        }


        [HttpPost]
        [Route("generatePaymentIntentSave")]
        public async Task<IActionResult> generatePaymentIntentSave(GeneratePaymentIntentRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Payment Link Failure", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
            try
            {

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _OrderServices.authorization(authHeader, IpAddress);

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

                var spResObj = await _OrderServices.generatePaymentLink(req.userid, req.orderId);

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.First();

                    await _webSocketManager.SendMessageToRoom("order_room_v1", "System", "New Order Received");


                    if (spResObj1.Id == "Y")
                    {
                        var paramArr = spResObj1.Extra.Split("|");
                        var orderAmount = paramArr[0];
                        var phoneNumberId = paramArr[1];
                        var metaToken = paramArr[2];
                        var courtyCode = paramArr[3];
                        var gatewayID = paramArr[4];
                        var orderId = paramArr[5];
                        var gatewayAuth = paramArr[6];
                        var gatewayClient = paramArr[7];
                        var deliveryFee = paramArr[8];
                        var totalAmount = paramArr[9];
                        var payAmount = paramArr[10];
                        var discount = paramArr[11];

                        /*
                        if (req.custMobile=="919168805979" || req.custMobile == "919168805979" || req.custMobile.StartsWith("1"))
                        {
                            gatewayID = "PAYPAL";
                            courtyCode = "US";
                        }
                        */

                        if (gatewayID == "BUMPPY")
                        {
                            UtilFunction utilFunction = new UtilFunction();
                            var requestUrl = "https://apitranxt.paynnow.com/api/Account/Login";
                            var reqBody = new PaynnowLoginRequest
                            {
                                email = "support@anlook.com",
                                password = "lnk3CsCtnfViLhV@2JZ"
                            };

                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " GENERATE PAYMENT LINK PAYNNOW LOGIN REQUEST " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(reqBody));


                            String jsonPayload = JsonConvert.SerializeObject(reqBody);

                            string jsonResponse = utilFunction.PostMethod2(requestUrl, "", jsonPayload);

                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " GENERATE PAYMENT LINK PAYNNOW LOGIN RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(jsonResponse));

                            var apiResponse = JsonConvert.DeserializeObject<PaynnowLoginResponse>(jsonResponse);

                            if (apiResponse.accessToken != null)
                            {
                                var requestUrlVirtual = "https://apitranxt.paynnow.com/api/VirtualInfo/CreateVirtualAccount";

                                var reqBodyVirtual = new GetWalletRechargeVirtualAPIRequest2
                                {
                                    aadharNo = "602949137215",
                                    // accountNo = "1939104000032300",
                                    beneficiaryName = "Anlook",
                                    // ifscCode = "IBKL0001939",
                                    mobileNo = req.custMobile,
                                    // modeallowed = "IMPS",
                                    panNo = "KWNPS3415Q"

                                };

                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " GENERATE PAYMENT LINK PAYNNOW VIRTUAL ACCOUNT REQUEST URL " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(requestUrlVirtual));
                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " GENERATE PAYMENT LINK PAYNNOW VIRTUAL ACCOUNT REQUEST " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(reqBodyVirtual));


                                string jsonPayloadForVirtual = JsonConvert.SerializeObject(reqBodyVirtual);

                                string jsonResponseForVirtual = utilFunction.PostMethod1(requestUrlVirtual, apiResponse.accessToken, jsonPayloadForVirtual);

                                var apiResponseForVirtual = JsonConvert.DeserializeObject<GetWalletRechargeVirtualAPIResponse>(jsonResponseForVirtual);

                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " GENERATE PAYMENT LINK PAYNNOW VIRTUAL ACCOUNT RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(apiResponseForVirtual));
                                if (apiResponseForVirtual.status == 200)
                                {
                                    decimal subtotal = Convert.ToDecimal(orderAmount);
                                    // decimal deliveryFee = 19.00M;
                                    decimal taxes = 0.0M;
                                    decimal otherFees = 0.0M;
                                    decimal total = subtotal + Convert.ToDecimal(deliveryFee) + taxes + otherFees - Convert.ToDecimal(discount);

                                    var virtualName = "ANLOOK";
                                    var virtualId = apiResponseForVirtual.data.accountno + "@yesbankltd";
                                    var link = "upi://pay?pa=" + virtualId + "&tn=" + apiResponseForVirtual.data.accountno + "&am=" + total + "&mam=" + total + "&pn=" + virtualName + "&mode=16&mc=7322&tr=" + req.orderId;
                                   // string upiintent = apiResponseDecoded.upiIntent;

                                    // var link = upiintent;
                                    response.ResponseCode = "00";
                                    response.ResponseMessage = "PAYMENT LINK SEND SUCCESSFULLY";
                                    response.Response = new GeneratePaymentIntentResponse
                                    {
                                        paymentLink = link,
                                    };

                                    //  https://graph.facebook.com/v17.0/114303904624110/messages
                                    var requestWaUrl = "https://graph.facebook.com/v17.0/" + phoneNumberId + "/messages";
                                    var sendGridToken = metaToken;

                                 

                                    string orderSummary = $"🧾 **Order Summary**:\n" +
                                                          $"- 🛒 Subtotal: Rs.{subtotal:F2}\n" +
                                                          $"- 💰 Discount: Rs.{discount:F2}\n" +
                                                          $"- 🚚 Delivery Fee: Rs.{deliveryFee:F2}\n" +
                                                          $"- 💰 Taxes: Rs.{taxes:F2}\n" +
                                                          // $"- 🏷️ Other Fees: Rs.{otherFees:F2}\n" +
                                                          "----------------------\n" +
                                                          $"**💵 Total: Rs.{total:F2}**";

                                    var apiRequest2 = new SendPaymentLinkAPIRequest
                                    {
                                        messaging_product = "whatsapp",
                                        recipient_type = "individual",
                                        to = req.custMobile,
                                        type = "interactive",
                                        interactive = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIInteractive
                                        {
                                            type = "cta_url",
                                            /*
                                            header = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIHeader
                                            {
                                                type = "text",
                                                text = "Payment"
                                            },
                                            */
                                            body = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIBody
                                            {
                                                text = orderSummary
                                            },
                                            /*
                                            footer = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIFooter
                                            {
                                                text = "Thank You."
                                            },
                                            */
                                            action = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIAction
                                            {
                                                name = "cta_url",
                                                parameters = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIParameters
                                                {
                                                    display_text = "Pay Now",
                                                    url = link
                                                }
                                            }
                                        }
                                    };

                                    var payload = JsonConvert.SerializeObject(apiRequest2);
                                    var whatsappUtilFunction = new WhatsappUtils();
                                    var messageResponse = whatsappUtilFunction.sendMessage(requestWaUrl, sendGridToken, payload);

                                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " PHONEPE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(messageResponse));

                                    var spUpdateResObj = await _OrderServices.updatePaymentLink(req.userid, req.orderId, apiResponseForVirtual.data.accountno, apiResponseForVirtual.data.ifsccode, link);

                                    var messageToSave = WhatsappUtils.RemoveEmojis(orderSummary);

                                    await _OrderServices.insertWhatsappConversationV3(phoneNumberId, req.custMobile, messageToSave, "", "1", "text", "");

                                    await _OrderServices.insertWhatsappConversationV3(phoneNumberId, req.custMobile, "Pay Now", "", "1", "button", "");

                                }
                            }
                        }
                        else if (gatewayID == "PAYPAL")
                        {
                            UtilFunction utilFunction = new UtilFunction();

                            var BASIC_AUTH = "QVdWMFluVnBvclFBSVJvS2dUbEc5cFM3LVFwSnRPZG1XbkFVSjE5X293VHVNTEVNTzJCdjNEellFV3FfWjRkcDRUZFNuT3FFVHlXeFRkdDM6RVAxZ0ZhR0h6N2s3YXdacFU0RnZwMFpOZjBUYmwyTUJPNXNKVGVHM0ktU1hvVG1JZEpBSGRzS3hIUktvaGJ5b3AxX0xSSU4zNFU5bVFmSUc=";

                            var requestUrl = "https://api-m.paypal.com/v1/oauth2/token";

                            string jsonResponse = utilFunction.PostMethod5(requestUrl, BASIC_AUTH);

                            var apiResponse = JsonConvert.DeserializeObject<PaypalOrderGenerateTokenResponse>(jsonResponse);

                            if(apiResponse.access_token!= null && apiResponse.access_token.Length > 0)
                            {

                                var requestUrl2 = "https://api-m.paypal.com/v2/checkout/orders";
                                
                                var reqBody = new PaypalOrderGenerateRequest
                                {
                                    intent = "CAPTURE",
                                    purchase_units = new List<PaypalOrderGeneratePurchaseUnit>
                                    {
                                        new PaypalOrderGeneratePurchaseUnit
                                        {
                                            amount = new PaypalOrderGenerateAmount
                                            {
                                                currency_code = courtyCode=="IN"?"INR":"USD",
                                                value = orderAmount
                                            }
                                        }
                                    }
                                };

                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " GENERATE PAYMENT LINK PAYNNOW LOGIN REQUEST " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(reqBody));


                                String jsonPayload = JsonConvert.SerializeObject(reqBody);

                                string jsonResponse2 = utilFunction.PostMethod1(requestUrl2, apiResponse.access_token, jsonPayload);

                                //  string jsonResponse = utilFunction.PostMethod2(requestUrl, "QVV2OHJyY19QLUViUDJFMG1wYjQ5QlY3ckZ0M1Vzci12ZFVaTzhWR09ualJlaEdIQlhrU3pjaHIzN1NZRjJHTmRRRllTcDcyamg1UVVoekc6RU1uQVdlMDZpb0d0b3VKczdnTFlUOWNoSzktMmpKLS03TUtSWHBJOEZlc21ZXzJLcC1kXzdhQ3FmZjdNOW1vRUpCdnVYb0JPNGNsS3RZMHY=", jsonPayload);

                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " GENERATE PAYMENT LINK PAYNNOW LOGIN RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(jsonResponse));

                                var apiResponse2 = JsonConvert.DeserializeObject<PaypalOrderGenerateResponse>(jsonResponse2);

                                if (apiResponse2.status == "CREATED")
                                {
                                    var virtualName = "ANLOOK";
                                    var virtualId = "paypal";
                                    var link = apiResponse2.links[1].href;
                                    response.ResponseCode = "00";
                                    response.ResponseMessage = "PAYMENT LINK SEND SUCCESSFULLY";
                                    response.Response = new GeneratePaymentIntentResponse
                                    {

                                        paymentLink = link,
                                    };

                                    //  https://graph.facebook.com/v17.0/114303904624110/messages
                                    var requestWaUrl = "https://graph.facebook.com/v17.0/" + phoneNumberId + "/messages";
                                    var sendGridToken = metaToken;

                                    var apiRequest = new SendPaymentLinkAPIRequest
                                    {
                                        messaging_product = "whatsapp",
                                        recipient_type = "individual",
                                        to = req.custMobile,
                                        type = "interactive",
                                        interactive = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIInteractive
                                        {
                                            type = "cta_url",
                                            header = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIHeader
                                            {
                                                type = "text",
                                                text = "Payment"
                                            },
                                            body = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIBody
                                            {
                                                text = "Tap the button below to pay for your order."
                                            },
                                            footer = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIFooter
                                            {
                                                text = "Thank You."
                                            },
                                            action = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIAction
                                            {
                                                name = "cta_url",
                                                parameters = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIParameters
                                                {
                                                    display_text = "Pay Now",
                                                    url = link
                                                }
                                            }
                                        }
                                    };

                                    var payload = JsonConvert.SerializeObject(apiRequest);
                                    var whatsappUtilFunction = new WhatsappUtils();
                                    var messageResponse = whatsappUtilFunction.sendMessage(requestWaUrl, sendGridToken, payload);

                                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " SEND PAYMENT LINK WA RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(messageResponse));

                                    var spUpdateResObj = await _OrderServices.updatePaymentLink(req.userid, req.orderId, "paypal", "paypal", link);

                                }
                            }

 
                        }
                        else if(gatewayID == "PAYPAL2")
                        {
                            UtilFunction utilFunction = new UtilFunction();
                            var requestUrl = "https://api-m.sandbox.paypal.com/v2/checkout/orders";
                            var reqBody = new PaypalOrderGenerateRequest
                            {
                                intent = "CAPTURE",
                                purchase_units = new List<PaypalOrderGeneratePurchaseUnit>
                                {
                                    new PaypalOrderGeneratePurchaseUnit
                                    {
                                        amount = new PaypalOrderGenerateAmount
                                        {
                                            currency_code = courtyCode=="IN"?"INR":"USD",
                                            value = orderAmount
                                        }
                                    }
                                }
                            };

                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " GENERATE PAYMENT LINK PAYNNOW LOGIN REQUEST " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(reqBody));


                            String jsonPayload = JsonConvert.SerializeObject(reqBody);

                            string jsonResponse = utilFunction.PostMethod2(requestUrl, "QWMxay1PR3o4YmE1UmtTWDRZaUVyNGk3anBuQzRHN3BQcWtkYUNpLS1MSkluaFpLME0tR21HdE90Y3hCWXdSYndJaS14QmwyTzJwLW5GTzY6RUswckVQak1sdGxmX1JDOWEzWjk1a0xQblZaR1FZdnU5MVNyZEVFOWRkNmZ2bXA0STVvZHNuMFF2M2VuNTNKcmZ6SE9TdUhCQ0FBd1hDOTA=", jsonPayload);

                            //  string jsonResponse = utilFunction.PostMethod2(requestUrl, "QVV2OHJyY19QLUViUDJFMG1wYjQ5QlY3ckZ0M1Vzci12ZFVaTzhWR09ualJlaEdIQlhrU3pjaHIzN1NZRjJHTmRRRllTcDcyamg1UVVoekc6RU1uQVdlMDZpb0d0b3VKczdnTFlUOWNoSzktMmpKLS03TUtSWHBJOEZlc21ZXzJLcC1kXzdhQ3FmZjdNOW1vRUpCdnVYb0JPNGNsS3RZMHY=", jsonPayload);

                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " GENERATE PAYMENT LINK PAYNNOW LOGIN RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(jsonResponse));

                            var apiResponse = JsonConvert.DeserializeObject<PaypalOrderGenerateResponse>(jsonResponse);

                            if (apiResponse.status == "CREATED")
                            {
                                var virtualName = "ANLOOK";
                                var virtualId = "paypal";
                                var link = apiResponse.links[1].href;
                                response.ResponseCode = "00";
                                response.ResponseMessage = "PAYMENT LINK SEND SUCCESSFULLY";
                                response.Response = new GeneratePaymentIntentResponse
                                {

                                    paymentLink = link,
                                };

                                //  https://graph.facebook.com/v17.0/114303904624110/messages
                                var requestWaUrl = "https://graph.facebook.com/v17.0/" + phoneNumberId + "/messages";
                                var sendGridToken = metaToken;

                                var apiRequest = new SendPaymentLinkAPIRequest
                                {
                                    messaging_product = "whatsapp",
                                    recipient_type = "individual",
                                    to = req.custMobile,
                                    type = "interactive",
                                    interactive = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIInteractive
                                    {
                                        type = "cta_url",
                                        header = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIHeader
                                        {
                                            type = "text",
                                            text = "Payment"
                                        },
                                        body = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIBody
                                        {
                                            text = "Tap the button below to pay for your order."
                                        },
                                        footer = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIFooter
                                        {
                                            text = "Thank You."
                                        },
                                        action = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIAction
                                        {
                                            name = "cta_url",
                                            parameters = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIParameters
                                            {
                                                display_text = "Pay Now",
                                                url = link
                                            }
                                        }
                                    }
                                };

                                var payload = JsonConvert.SerializeObject(apiRequest);
                                var whatsappUtilFunction = new WhatsappUtils();
                                var messageResponse = whatsappUtilFunction.sendMessage(requestWaUrl, sendGridToken, payload);

                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " SEND PAYMENT LINK WA RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(messageResponse));

                                var spUpdateResObj = await _OrderServices.updatePaymentLink(req.userid, req.orderId, "paypal", "paypal", link);

                            }
                        }
                        else if (gatewayID == "RAZORPAY")
                        {

                            var spGeneratePayinLinkResObj = await _OrderServices.generatePayinLink(req.userid, req.orderId, orderAmount, "order_payment_link");

                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "BUY Subscription PlanS " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(spGeneratePayinLinkResObj));


                            if (spGeneratePayinLinkResObj.Count() > 0)
                            {
                                var spGeneratePayinLinkResObj1 = spGeneratePayinLinkResObj.First();

                                if (spGeneratePayinLinkResObj1.Id == "Y")
                                {
                                    var paramArr2 = spGeneratePayinLinkResObj1.Extra.Split("|");
                                    var refId = paramArr2[0];
                                    var provider = paramArr2[1];
                                    // var gatewayID = paramArr2[2];
                                    var requestUrl = "https://payin.remittpe.com/api/Intent/generateIntent";
                                    var apiRequest = new PayinLinkGenerateRequest
                                    {
                                        amount = orderAmount,
                                        customerMobile = "9168805979",
                                        customerName = "Suhas",
                                        merchantId = "1033",
                                        merchantSecret = "920bce32ab64d80bc14e2e1ba49813b994f8cb0a",
                                        referenceId = refId
                                    };
                                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "BUY Subscription PlanS " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(apiRequest));

                                    var apiPayload = JsonConvert.SerializeObject(apiRequest);
                                    var BASIC_AUTH = "c3VwcG9ydEBhbmxvb2suY29tOnM1eTJUaWxzSnFKRGdKNUw=";
                                    var apiResponse = utilFunction.PostMethod1(requestUrl, BASIC_AUTH, apiPayload);

                                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "BUY Subscription PlanS " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse);

                                    var apiResponseDecoded = JsonConvert.DeserializeObject<GeneratePayinLinkAPIResponse>(apiResponse);

                                    if(apiResponseDecoded.upiIntent!= null && apiResponseDecoded.upiIntent.Length > 5)
                                    {
                                        string upiintent = apiResponseDecoded.upiIntent;

                                        var link = upiintent;
                                        response.ResponseCode = "00";
                                        response.ResponseMessage = "PAYMENT LINK SEND SUCCESSFULLY";
                                        response.Response = new GeneratePaymentIntentResponse
                                        {
                                            paymentLink = link,
                                        };

                                        //  https://graph.facebook.com/v17.0/114303904624110/messages
                                        var requestWaUrl = "https://graph.facebook.com/v17.0/" + phoneNumberId + "/messages";
                                        var sendGridToken = metaToken;

                                        decimal subtotal = Convert.ToDecimal(orderAmount);
                                        decimal deliveryFee2 = 5.00M;
                                        decimal taxes = 0.60M;
                                        decimal otherFees = 0.0M;
                                        decimal total = subtotal + deliveryFee2 + taxes + otherFees;

                                        string orderSummary = $"🧾 **Order Summary**:\n" +
                                                              $"- 🛒 Subtotal: Rs.{subtotal:F2}\n" +
                                                              $"- 🚚 Delivery Fee: Rs.{deliveryFee:F2}\n" +
                                                              $"- 💰 Taxes: Rs.{taxes:F2}\n" +
                                                              $"- 🏷️ Other Fees: Rs.{otherFees:F2}\n" +
                                                              "----------------------\n" +
                                                              $"**💵 Total: Rs.{total:F2}**";

                                        var apiRequest2 = new SendPaymentLinkAPIRequest
                                        {
                                            messaging_product = "whatsapp",
                                            recipient_type = "individual",
                                            to = req.custMobile,
                                            type = "interactive",
                                            interactive = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIInteractive
                                            {
                                                type = "cta_url",
                                                header = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIHeader
                                                {
                                                    type = "text",
                                                    text = "Payment"
                                                },
                                                body = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIBody
                                                {
                                                    text = orderSummary
                                                },
                                                /*
                                                footer = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIFooter
                                                {
                                                    text = "Thank You."
                                                },
                                                */
                                                action = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIAction
                                                {
                                                    name = "cta_url",
                                                    parameters = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIParameters
                                                    {
                                                        display_text = "Pay Now",
                                                        url = link
                                                    }
                                                }
                                            }
                                        };

                                        var payload = JsonConvert.SerializeObject(apiRequest2);
                                        var whatsappUtilFunction = new WhatsappUtils();
                                        var messageResponse = whatsappUtilFunction.sendMessage(requestWaUrl, sendGridToken, payload);

                                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " SEND PAYMENT LINK WA RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(messageResponse));

                                        var spUpdateResObj = await _OrderServices.updatePaymentLink(req.userid, req.orderId, "razorpay", "razorpay", link);
                                    }

                                }

                            }
                        }
                        else if (gatewayID == "PHONEPE")
                        {

                            var spGeneratePayinLinkResObj = await _OrderServices.generatePayinLink(req.userid, req.orderId, orderAmount, "order_payment_link");

                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "BUY Subscription PlanS " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(spGeneratePayinLinkResObj));


                            if (spGeneratePayinLinkResObj.Count() > 0)
                            {
                                var spGeneratePayinLinkResObj1 = spGeneratePayinLinkResObj.First();

                                if (spGeneratePayinLinkResObj1.Id == "Y")
                                {
                                    var paramArr2 = spGeneratePayinLinkResObj1.Extra.Split("|");
                                    var refId = paramArr2[0];
                                    var provider = paramArr2[1];
                                    // var gatewayID = paramArr2[2];
                                    var requestUrl = "https://payin.remittpe.com/api/Intent/generateIntent";
                                    var apiRequest = new PayinLinkGenerateRequest
                                    {
                                        amount = orderAmount,
                                        customerMobile = "9168805979",
                                        customerName = "Suhas",
                                        merchantId = "1033",
                                        merchantSecret = "920bce32ab64d80bc14e2e1ba49813b994f8cb0a",
                                        referenceId = refId,
                                        return_link = "https://anlook.com/Dashboard"
                                    };
                                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "BUY Subscription PlanS " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(apiRequest));

                                    var apiPayload = JsonConvert.SerializeObject(apiRequest);
                                    var BASIC_AUTH = "cGd1c2VybmV3OlRlc3RAMTIzNDU=";
                                    var apiResponse = utilFunction.PostMethod1(requestUrl, BASIC_AUTH, apiPayload);

                                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "BUY Subscription PlanS " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse);

                                    var apiResponseDecoded = JsonConvert.DeserializeObject<GeneratePayinLinkAPIResponse>(apiResponse);

                                    if (apiResponseDecoded.upiIntent != null && apiResponseDecoded.upiIntent.Length > 5)
                                    {
                                        string upiintent = apiResponseDecoded.upiIntent;

                                        var link = upiintent;
                                        response.ResponseCode = "00";
                                        response.ResponseMessage = "PAYMENT LINK SEND SUCCESSFULLY";
                                        response.Response = new GeneratePaymentIntentResponse
                                        {
                                            paymentLink = link,
                                        };

                                        //  https://graph.facebook.com/v17.0/114303904624110/messages
                                        var requestWaUrl = "https://graph.facebook.com/v17.0/" + phoneNumberId + "/messages";
                                        var sendGridToken = metaToken;

                                        decimal subtotal = Convert.ToDecimal(orderAmount);
                                        // decimal deliveryFee = 19.00M;
                                        decimal taxes = 0.0M;
                                        decimal otherFees = 0.0M;
                                        decimal total = subtotal + Convert.ToDecimal(deliveryFee) + taxes + otherFees - Convert.ToDecimal(discount);

                                        string orderSummary = $"🧾 **Order Summary**:\n" +
                                                              $"- 🛒 Subtotal: Rs.{subtotal:F2}\n" +
                                                              $"- 💰 Discount: Rs.{discount:F2}\n" +
                                                              $"- 🚚 Delivery Fee: Rs.{deliveryFee:F2}\n" +
                                                              $"- 💰 Taxes: Rs.{taxes:F2}\n" +
                                                              // $"- 🏷️ Other Fees: Rs.{otherFees:F2}\n" +
                                                              "----------------------\n" +
                                                              $"**💵 Total: Rs.{total:F2}**";

                                        var apiRequest2 = new SendPaymentLinkAPIRequest
                                        {
                                            messaging_product = "whatsapp",
                                            recipient_type = "individual",
                                            to = req.custMobile,
                                            type = "interactive",
                                            interactive = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIInteractive
                                            {
                                                type = "cta_url",
                                                /*
                                                header = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIHeader
                                                {
                                                    type = "text",
                                                    text = "Payment"
                                                },
                                                */
                                                body = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIBody
                                                {
                                                    text = orderSummary
                                                },
                                                /*
                                                footer = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIFooter
                                                {
                                                    text = "Thank You."
                                                },
                                                */
                                                action = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIAction
                                                {
                                                    name = "cta_url",
                                                    parameters = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIParameters
                                                    {
                                                        display_text = "Pay Now",
                                                        url = link
                                                    }
                                                }
                                            }
                                        };

                                        var payload = JsonConvert.SerializeObject(apiRequest2);
                                        var whatsappUtilFunction = new WhatsappUtils();
                                        var messageResponse = whatsappUtilFunction.sendMessage(requestWaUrl, sendGridToken, payload);

                                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " PHONEPE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(messageResponse));

                                        var spUpdateResObj = await _OrderServices.updatePaymentLink(req.userid, req.orderId, "phonepe", "phonepe", link);

                                        var messageToSave = WhatsappUtils.RemoveEmojis(orderSummary);

                                        await _OrderServices.insertWhatsappConversationV3(phoneNumberId, req.custMobile, messageToSave, "", "1", "text", "");

                                        await _OrderServices.insertWhatsappConversationV3(phoneNumberId, req.custMobile, "Pay Now", "", "1", "button", "");
                                    }

                                }

                            }
                        }
                        else if (gatewayID == "PHONEPE_FLOW")
                        {

                            var spGeneratePayinLinkResObj = await _OrderServices.generatePayinLink(req.userid, req.orderId, orderAmount, "order_payment_link");

                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "BUY Subscription PlanS " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(spGeneratePayinLinkResObj));


                            if (spGeneratePayinLinkResObj.Count() > 0)
                            {
                                var spGeneratePayinLinkResObj1 = spGeneratePayinLinkResObj.First();

                                if (spGeneratePayinLinkResObj1.Id == "Y")
                                {
                                    var paramArr2 = spGeneratePayinLinkResObj1.Extra.Split("|");
                                    var refId = paramArr2[0];
                                    var provider = paramArr2[1];
                                    // var gatewayID = paramArr2[2];
                                    var requestUrl = "https://payin.remittpe.com/api/Intent/generateIntent";
                                    var apiRequest = new PayinLinkGenerateRequest
                                    {
                                        amount = orderAmount,
                                        customerMobile = "9168805979",
                                        customerName = "Suhas",
                                        merchantId = "1033",
                                        merchantSecret = "920bce32ab64d80bc14e2e1ba49813b994f8cb0a",
                                        referenceId = refId,
                                        return_link = "https://anlook.com/Dashboard"
                                    };
                                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "BUY Subscription PlanS " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(apiRequest));

                                    var apiPayload = JsonConvert.SerializeObject(apiRequest);
                                    var BASIC_AUTH = "cGd1c2VybmV3OlRlc3RAMTIzNDU=";
                                    var apiResponse = utilFunction.PostMethod1(requestUrl, BASIC_AUTH, apiPayload);

                                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "BUY Subscription PlanS " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse);

                                    var apiResponseDecoded = JsonConvert.DeserializeObject<GeneratePayinLinkAPIResponse>(apiResponse);

                                    if (apiResponseDecoded.upiIntent != null && apiResponseDecoded.upiIntent.Length > 5)
                                    {
                                        string upiintent = apiResponseDecoded.upiIntent;

                                        // var link = "https://razorpay.com/auth";
                                        response.ResponseCode = "00";
                                        response.ResponseMessage = "PAYMENT LINK SEND SUCCESSFULLY";
                                        response.Response = new GeneratePaymentIntentResponse
                                        {
                                            paymentLink = upiintent,
                                        };

                                        var spOrderObj = await _OrderServices.getPrintReceiptDataV3(req.orderId);

                                        if (spOrderObj.Count() > 0)
                                        {
                                            var spOrderObj1 = spOrderObj.ToList();

                                            var groupedList = spOrderObj1.GroupBy(m => m.orderid)
                                             .Select(g => new GetCatalogOrdersSPResponse2
                                             {
                                                 id = g.First().id,
                                                 customer_mobile = g.First().customer_mobile,
                                                 orderType = g.First().orderType,
                                                 daily_order_id = g.First().daily_order_id,
                                                 fk_catalog_id = g.First().fk_catalog_id,
                                                 customer_name = g.First().customer_name,
                                                 fk_user_id = g.First().fk_user_id,
                                                 latitude = g.First().latitude,
                                                 longitude = g.First().longitude,
                                                 order_date = g.First().order_date,
                                                 update = g.First().update,
                                                 vendor_response = g.First().vendor_response,
                                                 currency = g.First().currency,
                                                 orderid = g.First().orderid,
                                                 status = g.First().status,
                                                 time = g.First().time,
                                                 remark = g.First().remark,
                                                 address_json = g.First().address_json,
                                                 address_line = g.First().address_line,
                                                 totalOrderPrice = g.First().totalOrderPrice,
                                                 charges = g.First().charges,
                                                 gst = g.First().gst,
                                                 payment_status = g.First().payment_status,
                                                 pay_amount = g.First().pay_amount,
                                                 delivery_person_name = g.First().delivery_person_name,
                                                 delivery_person_number = g.First().delivery_person_number,
                                                 kitchen_note = g.First().kitchen_note,
                                                 delivery_fee = g.First().delivery_fee,
                                                 discount_amount = g.First().discount_amount,
                                                 discount_percentage = g.First().discount_percentage,
                                                 other_fee = g.First().other_fee,
                                                 table_no = g.First().table_no,
                                                 subtotal = g.First().subtotal,
                                                 items = g.Select(m => new GetCatalogOrdersSPResponseItem
                                                 {
                                                     id = m.id,
                                                     item_price = m.item_price,
                                                     product_id = m.product_id,
                                                     quantity = m.quantity,
                                                     total_price = m.total_price,
                                                     item_id = m.item_id,
                                                     item_name = m.item_name

                                                 }).ToList()
                                             }).ToList();

                                            var item = groupedList[0];

                                            var items = item.items.Select(it => new ReviewOrderMetaFlowItem
                                            {
                                                retailer_id = req.orderId,
                                                name = it.item_name,
                                                amount = new ReviewOrderMetaFlowAmount
                                                {
                                                    value = it.item_price,
                                                    offset = 100
                                                },
                                                sale_amount = new ReviewOrderMetaFlowSaleAmount
                                                {
                                                    value = it.item_price,
                                                    offset = 100
                                                },
                                                quantity = it.quantity
                                            }).ToList();


                                            ReviewOrderMetaFlow apiReviewRequest = new ReviewOrderMetaFlow
                                            {
                                                messaging_product = "whatsapp",
                                                recipient_type = "individual",
                                                to = req.custMobile,
                                                type = "interactive",
                                                interactive = new ReviewOrderMetaFlowInteractive
                                                {
                                                    type = "order_details",
                                                    header = new ReviewOrderMetaFlowHeader
                                                    {
                                                        type = "image",
                                                        image = new ReviewOrderMetaFlowImage
                                                        {
                                                            link = "https://upload.wikimedia.org/wikipedia/commons/thumb/3/3b/Home_made_sour_dough_bread.jpg/640px-Home_made_sour_dough_bread.jpg"
                                                        }
                                                    },
                                                    body = new ReviewOrderMetaFlowBody
                                                    {
                                                        text = "Thank you for your order! 🎊 We’re excited to let you know that your order has been confirmed and is now being processed."
                                                    },
                                                    action = new ReviewOrderMetaFlowAction
                                                    {
                                                        name = "review_and_pay",
                                                        parameters = new ReviewOrderMetaFlowParameters
                                                        {
                                                            reference_id = req.orderId,
                                                            type = "digital-goods",
                                                            payment_type = "upi",
                                                            payment_settings = new List<ReviewOrderMetaFlowPaymentSetting>
                                                            {
                                                                new ReviewOrderMetaFlowPaymentSetting
                                                                {
                                                                    type = "payment_link",
                                                                    payment_link = new ReviewOrderMetaFlowPaymentLink
                                                                    {
                                                                        uri = upiintent
                                                                    }
                                                                }
                                                            },
                                                            currency = "INR",
                                                            total_amount = new ReviewOrderMetaFlowTotalAmount
                                                            {
                                                                value = item.totalOrderPrice,
                                                                offset = 100
                                                            },
                                                            order = new ReviewOrderMetaFlowOrder
                                                            {
                                                                status = "pending",
                                                                items = items,
                                                                subtotal = new ReviewOrderMetaFlowSubtotal
                                                                {
                                                                    value = item.subtotal,
                                                                    offset = 100
                                                                },
                                                                tax = new ReviewOrderMetaFlowTax
                                                                {
                                                                    value = "0",
                                                                    offset = 100,
                                                                    description = "other charges"
                                                                },
                                                                shipping = new ReviewOrderMetaFlowShipping
                                                                {
                                                                    value = item.delivery_fee,
                                                                    offset = 100,
                                                                    description = "delivery charge"
                                                                },
                                                                discount = new ReviewOrderMetaFlowDiscount
                                                                {
                                                                    value = 0,
                                                                    offset = 100,
                                                                    description = "coupons",
                                                                    discount_program_name = "optional_text"
                                                                }
                                                            }
                                                        }
                                                    }
                                                }
                                            };


                                            var spCredentialsObj = await _OrderServices.getWhatsappCredentials(req.userid, "");

                                            if (spCredentialsObj.Count() > 0)
                                            {
                                                var spCredentialsObj1 = spCredentialsObj.First();
                                                var requestWaUrl = "https://graph.facebook.com/v17.0/" + spCredentialsObj1.phone_no_id + "/messages";
                                                var sendGridToken = spCredentialsObj1.token;
                                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " META API REQUEST " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(apiReviewRequest));

                                                var utilFunction = new WhatsappUtils();
                                                var payload = JsonConvert.SerializeObject(apiReviewRequest);

                                                var apiResponse2 = utilFunction.sendMessage(requestWaUrl, sendGridToken, payload);

                                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " META API RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse2);


                                                var responseObj = JsonConvert.DeserializeObject<ExecuteTemplateApiResponse>(apiResponse2);

                                                var trackId = responseObj.messages[0].id;
                                            }

                                            response.ResponseCode = "00";
                                            response.ResponseMessage = "Order Details Fetched Successfully";
                                            response.Response = groupedList;

                                        }

                                        // CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " PHONEPE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(messageResponse));

                                        var spUpdateResObj = await _OrderServices.updatePaymentLink(req.userid, req.orderId, "phonepe", "phonepe", upiintent);

                                        // var messageToSave = WhatsappUtils.RemoveEmojis(orderSummary);

                                        // await _OrderServices.insertWhatsappConversationV3(phoneNumberId, req.custMobile, messageToSave, "", "1", "text", "");

                                        await _OrderServices.insertWhatsappConversationV3(phoneNumberId, req.custMobile, "Pay Now", "", "1", "button", "");
                                    }

                                }

                            }
                        }
                        else if (gatewayID == "PHONEPE3")
                        {

                            var spGeneratePayinLinkResObj = await _OrderServices.generatePayinLink(req.userid, req.orderId, orderAmount, "order_payment_link");

                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " PHONEPE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(spGeneratePayinLinkResObj));


                            if (spGeneratePayinLinkResObj.Count() > 0)
                            {
                                var spGeneratePayinLinkResObj1 = spGeneratePayinLinkResObj.First();

                                if (spGeneratePayinLinkResObj1.Id == "Y")
                                {
                                    var paramArr2 = spGeneratePayinLinkResObj1.Extra.Split("|");
                                    var refId = paramArr2[0];
                                    var provider = paramArr2[1];
                                    // var gatewayID = paramArr2[2];
                                    var requestUrl = "https://bumppy.in/payment_gateway/phonepe_pg/v1/request.php";
                                    var apiRequest = new PayinLinkGenerateRequest
                                    {
                                        amount = payAmount,
                                        customerMobile = "9168805979",
                                        customerName = "Suhas",
                                        merchantId = "1033",
                                        merchantSecret = "920bce32ab64d80bc14e2e1ba49813b994f8cb0a",
                                        referenceId = refId
                                    };
                                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "PHONEPE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(apiRequest));

                                    var apiPayload = JsonConvert.SerializeObject(apiRequest);
                                    var BASIC_AUTH = "c3VwcG9ydEBhbmxvb2suY29tOnM1eTJUaWxzSnFKRGdKNUw=";
                                    var apiResponse = utilFunction.PostMethod1(requestUrl, BASIC_AUTH, apiPayload);

                                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "PHONEPE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse);

                                    var apiResponseDecoded = JsonConvert.DeserializeObject<GeneratePayinLinkAPIResponse>(apiResponse);

                                    if (true || (apiResponseDecoded.upiIntent != null && apiResponseDecoded.upiIntent.Length > 5))
                                    {
                                        // string upiintent = apiResponseDecoded.upiIntent;

                                        var link = "https://razorpay.com/auth";
                                        response.ResponseCode = "00";
                                        response.ResponseMessage = "PAYMENT LINK SEND SUCCESSFULLY";
                                        response.Response = new GeneratePaymentIntentResponse
                                        {
                                            paymentLink = link,
                                        };

                                        var spOrderObj = await _OrderServices.getPrintReceiptDataV3(req.orderId);

                                        if (spOrderObj.Count() > 0)
                                        {
                                            var spOrderObj1 = spOrderObj.ToList();

                                            var groupedList = spOrderObj1.GroupBy(m => m.orderid)
                                             .Select(g => new GetCatalogOrdersSPResponse2
                                             {
                                                 id = g.First().id,
                                                 customer_mobile = g.First().customer_mobile,
                                                 orderType = g.First().orderType,
                                                 daily_order_id = g.First().daily_order_id,
                                                 fk_catalog_id = g.First().fk_catalog_id,
                                                 customer_name = g.First().customer_name,
                                                 fk_user_id = g.First().fk_user_id,
                                                 latitude = g.First().latitude,
                                                 longitude = g.First().longitude,
                                                 order_date = g.First().order_date,
                                                 update = g.First().update,
                                                 vendor_response = g.First().vendor_response,
                                                 currency = g.First().currency,
                                                 orderid = g.First().orderid,
                                                 status = g.First().status,
                                                 time = g.First().time,
                                                 remark = g.First().remark,
                                                 address_json = g.First().address_json,
                                                 address_line = g.First().address_line,
                                                 totalOrderPrice = g.First().totalOrderPrice,
                                                 charges = g.First().charges,
                                                 gst = g.First().gst,
                                                 payment_status = g.First().payment_status,
                                                 pay_amount = g.First().pay_amount,
                                                 delivery_person_name = g.First().delivery_person_name,
                                                 delivery_person_number = g.First().delivery_person_number,
                                                 kitchen_note = g.First().kitchen_note,
                                                 delivery_fee = g.First().delivery_fee,
                                                 discount_amount = g.First().discount_amount,
                                                 discount_percentage = g.First().discount_percentage,
                                                 other_fee = g.First().other_fee,
                                                 table_no = g.First().table_no,
                                                 subtotal = g.First().subtotal,
                                                 items = g.Select(m => new GetCatalogOrdersSPResponseItem
                                                 {
                                                     id = m.id,
                                                     item_price = m.item_price,
                                                     product_id = m.product_id,
                                                     quantity = m.quantity,
                                                     total_price = m.total_price,
                                                     item_id = m.item_id,
                                                     item_name = m.item_name

                                                 }).ToList()
                                             }).ToList();

                                            var item = groupedList[0];

                                            var items = item.items.Select(it => new ReviewOrderMetaFlowItem
                                            {
                                                retailer_id = req.orderId,
                                                name = it.item_name,
                                                amount = new ReviewOrderMetaFlowAmount
                                                {
                                                    value = it.item_price,
                                                    offset = 100
                                                },
                                                sale_amount = new ReviewOrderMetaFlowSaleAmount
                                                {
                                                    value = it.item_price,
                                                    offset = 100
                                                },
                                                quantity = it.quantity
                                            }).ToList();


                                            ReviewOrderMetaFlow apiReviewRequest = new ReviewOrderMetaFlow
                                            {
                                                messaging_product = "whatsapp",
                                                recipient_type = "individual",
                                                to = req.custMobile,
                                                type = "interactive",
                                                interactive = new ReviewOrderMetaFlowInteractive
                                                {
                                                    type = "order_details",
                                                    header = new ReviewOrderMetaFlowHeader
                                                    {
                                                        type = "image",
                                                        image = new ReviewOrderMetaFlowImage
                                                        {
                                                            link = "https://upload.wikimedia.org/wikipedia/commons/thumb/3/3b/Home_made_sour_dough_bread.jpg/640px-Home_made_sour_dough_bread.jpg"
                                                        }
                                                    },
                                                    body = new ReviewOrderMetaFlowBody
                                                    {
                                                        text = "Thank you for your order! 🎊 We’re excited to let you know that your order has been confirmed and is now being processed."
                                                    },
                                                    action = new ReviewOrderMetaFlowAction
                                                    {
                                                        name = "review_and_pay",
                                                        parameters = new ReviewOrderMetaFlowParameters
                                                        {
                                                            reference_id = req.orderId,
                                                            type = "digital-goods",
                                                            payment_type = "upi",
                                                            payment_settings = new List<ReviewOrderMetaFlowPaymentSetting>
                                                            {
                                                                new ReviewOrderMetaFlowPaymentSetting
                                                                {
                                                                    type = "payment_link",
                                                                    payment_link = new ReviewOrderMetaFlowPaymentLink
                                                                    {
                                                                        uri = link
                                                                    }
                                                                }
                                                            },
                                                            currency = "INR",
                                                            total_amount = new ReviewOrderMetaFlowTotalAmount
                                                            {
                                                                value = item.totalOrderPrice,
                                                                offset = 100
                                                            },
                                                            order = new ReviewOrderMetaFlowOrder
                                                            {
                                                                status = "pending",
                                                                items = items,
                                                                subtotal = new ReviewOrderMetaFlowSubtotal
                                                                {
                                                                    value = item.subtotal,
                                                                    offset = 100
                                                                },
                                                                tax = new ReviewOrderMetaFlowTax
                                                                {
                                                                    value = "0",
                                                                    offset = 100,
                                                                    description = "other charges"
                                                                },
                                                                shipping = new ReviewOrderMetaFlowShipping
                                                                {
                                                                    value = item.delivery_fee,
                                                                    offset = 100,
                                                                    description = "delivery charge"
                                                                },
                                                                discount = new ReviewOrderMetaFlowDiscount
                                                                {
                                                                    value = 0,
                                                                    offset = 100,
                                                                    description = "coupons",
                                                                    discount_program_name = "optional_text"
                                                                }
                                                            }
                                                        }
                                                    }
                                                }
                                            };


                                            var spCredentialsObj = await _OrderServices.getWhatsappCredentials(req.userid, "");

                                            if (spCredentialsObj.Count() > 0)
                                            {
                                                var spCredentialsObj1 = spCredentialsObj.First();
                                                var requestWaUrl = "https://graph.facebook.com/v17.0/" + spCredentialsObj1.phone_no_id + "/messages";
                                                var sendGridToken = spCredentialsObj1.token;
                                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " META API REQUEST " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(apiReviewRequest));

                                                var utilFunction = new WhatsappUtils();
                                                var payload = JsonConvert.SerializeObject(apiReviewRequest);

                                                var apiResponse2 = utilFunction.sendMessage(requestWaUrl, sendGridToken, payload);

                                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " META API RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse2);


                                                var responseObj = JsonConvert.DeserializeObject<ExecuteTemplateApiResponse>(apiResponse2);

                                                var trackId = responseObj.messages[0].id;
                                            }

                                            response.ResponseCode = "00";
                                            response.ResponseMessage = "Order Details Fetched Successfully";
                                            response.Response = groupedList;

                                        }

                                        // CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " PHONEPE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(messageResponse));

                                        var spUpdateResObj = await _OrderServices.updatePaymentLink(req.userid, req.orderId, "phonepe", "phonepe", link);

                                        // var messageToSave = WhatsappUtils.RemoveEmojis(orderSummary);

                                        // await _OrderServices.insertWhatsappConversationV3(phoneNumberId, req.custMobile, messageToSave, "", "1", "text", "");

                                        await _OrderServices.insertWhatsappConversationV3(phoneNumberId, req.custMobile, "Pay Now", "", "1", "button", "");
                                    }

                                }

                            }
                        }
                        else if (gatewayID == "PHONEPE2")
                        {

                            var spGeneratePayinLinkResObj = await _OrderServices.generatePayinLink(req.userid, req.orderId, orderAmount, "order_payment_link");

                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " PHONEPE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(spGeneratePayinLinkResObj));


                            if (spGeneratePayinLinkResObj.Count() > 0)
                            {
                                var spGeneratePayinLinkResObj1 = spGeneratePayinLinkResObj.First();

                                if (spGeneratePayinLinkResObj1.Id == "Y")
                                {
                                    var paramArr2 = spGeneratePayinLinkResObj1.Extra.Split("|");
                                    var refId = paramArr2[0];
                                    var provider = paramArr2[1];
                                    // var gatewayID = paramArr2[2];
                                    var requestUrl = "https://bumppy.in/payment_gateway/phonepe_pg/v1/request.php";
                                    var apiRequest = new PayinLinkGenerateRequest
                                    {
                                        amount = payAmount,
                                        customerMobile = "9168805979",
                                        customerName = "Suhas",
                                        merchantId = "1033",
                                        merchantSecret = "920bce32ab64d80bc14e2e1ba49813b994f8cb0a",
                                        referenceId = refId
                                    };
                                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "PHONEPE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(apiRequest));

                                    var apiPayload = JsonConvert.SerializeObject(apiRequest);
                                    var BASIC_AUTH = "c3VwcG9ydEBhbmxvb2suY29tOnM1eTJUaWxzSnFKRGdKNUw=";
                                    var apiResponse = utilFunction.PostMethod1(requestUrl, BASIC_AUTH, apiPayload);

                                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "PHONEPE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse);

                                    var apiResponseDecoded = JsonConvert.DeserializeObject<GeneratePayinLinkAPIResponse>(apiResponse);

                                    if (apiResponseDecoded.upiIntent != null && apiResponseDecoded.upiIntent.Length > 5)
                                    {
                                        string upiintent = apiResponseDecoded.upiIntent;

                                        var link = upiintent;
                                        response.ResponseCode = "00";
                                        response.ResponseMessage = "PAYMENT LINK SEND SUCCESSFULLY";
                                        response.Response = new GeneratePaymentIntentResponse
                                        {
                                            paymentLink = link,
                                        };

                                        //  https://graph.facebook.com/v17.0/114303904624110/messages
                                        var requestWaUrl = "https://graph.facebook.com/v17.0/" + phoneNumberId + "/messages";
                                        var sendGridToken = metaToken;

                                        decimal subtotal = Convert.ToDecimal(orderAmount);
                                        // decimal deliveryFee = 19.00M;
                                        decimal taxes = 0.0M;
                                        decimal otherFees = 0.0M;
                                        decimal total = subtotal + Convert.ToDecimal(deliveryFee) + taxes + otherFees - Convert.ToDecimal(discount);

                                        string orderSummary = $"🧾 **Order Summary**:\n" +
                                                              $"- 🛒 Subtotal: Rs.{subtotal:F2}\n" +
                                                              $"- 💰 Discount: Rs.{discount:F2}\n" +
                                                              $"- 🚚 Delivery Fee: Rs.{deliveryFee:F2}\n" +
                                                              $"- 💰 Taxes: Rs.{taxes:F2}\n" +
                                                              // $"- 🏷️ Other Fees: Rs.{otherFees:F2}\n" +
                                                              "----------------------\n" +
                                                              $"**💵 Total: Rs.{total:F2}**";

                                        var apiRequest2 = new SendPaymentLinkAPIRequest
                                        {
                                            messaging_product = "whatsapp",
                                            recipient_type = "individual",
                                            to = req.custMobile,
                                            type = "interactive",
                                            interactive = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIInteractive
                                            {
                                                type = "cta_url",
                                                /*
                                                header = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIHeader
                                                {
                                                    type = "text",
                                                    text = "Payment"
                                                },
                                                */
                                                body = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIBody
                                                {
                                                    text = orderSummary
                                                },
                                                /*
                                                footer = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIFooter
                                                {
                                                    text = "Thank You."
                                                },
                                                */
                                                action = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIAction
                                                {
                                                    name = "cta_url",
                                                    parameters = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIParameters
                                                    {
                                                        display_text = "Pay Now",
                                                        url = link
                                                    }
                                                }
                                            }
                                        };

                                        var payload = JsonConvert.SerializeObject(apiRequest2);
                                        var whatsappUtilFunction = new WhatsappUtils();
                                        var messageResponse = whatsappUtilFunction.sendMessage(requestWaUrl, sendGridToken, payload);

                                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " PHONEPE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(messageResponse));

                                        var spUpdateResObj = await _OrderServices.updatePaymentLink(req.userid, req.orderId, "phonepe", "phonepe", link);

                                        var messageToSave = WhatsappUtils.RemoveEmojis(orderSummary);

                                        await _OrderServices.insertWhatsappConversationV3(phoneNumberId, req.custMobile, messageToSave, "", "1", "text", "");

                                        await _OrderServices.insertWhatsappConversationV3(phoneNumberId, req.custMobile, "Pay Now", "", "1", "button", "");
                                    }

                                }

                            }
                        }
                        else if (gatewayID == "RAZORPAY_GATEWAY")
                        {

                            var spGeneratePayinLinkResObj = await _OrderServices.generatePayinLink(req.userid, req.orderId, orderAmount, "order_payment_link");

                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "BUY Subscription PlanS " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(spGeneratePayinLinkResObj));


                            if (spGeneratePayinLinkResObj.Count() > 0)
                            {
                                var spGeneratePayinLinkResObj1 = spGeneratePayinLinkResObj.First();

                                if (spGeneratePayinLinkResObj1.Id == "Y")
                                {
                                    var paramArr2 = spGeneratePayinLinkResObj1.Extra.Split("|");
                                    var refId = paramArr2[0];
                                    var provider = paramArr2[1];
                                    // var gatewayID = paramArr2[2];
                                    var requestUrl = "https://payin.remittpe.com/api/Intent/v2/generateIntent";
                                    var apiRequest = new PayinLinkGenerateRequest
                                    {
                                        amount = orderAmount,
                                        customerMobile = "9168805979",
                                        customerName = "Suhas",
                                        merchantId = "1033",
                                        merchantSecret = "920bce32ab64d80bc14e2e1ba49813b994f8cb0a",
                                        referenceId = refId
                                    };
                                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "BUY Subscription PlanS " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(apiRequest));

                                    var apiPayload = JsonConvert.SerializeObject(apiRequest);
                                    var BASIC_AUTH = "c3VwcG9ydEBhbmxvb2suY29tOnM1eTJUaWxzSnFKRGdKNUw=";
                                    var apiResponse = utilFunction.PostMethod1(requestUrl, BASIC_AUTH, apiPayload);

                                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "BUY Subscription PlanS " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse);

                                    var apiResponseDecoded = JsonConvert.DeserializeObject<GeneratePayinLinkAPIResponse>(apiResponse);

                                    if (apiResponseDecoded.upiIntent != null && apiResponseDecoded.upiIntent.Length > 5)
                                    {
                                        string upiintent = apiResponseDecoded.upiIntent;

                                        var link = upiintent;
                                        response.ResponseCode = "00";
                                        response.ResponseMessage = "PAYMENT LINK SEND SUCCESSFULLY";
                                        response.Response = new GeneratePaymentIntentResponse
                                        {
                                            paymentLink = link,
                                        };

                                        var spOrderObj = await _OrderServices.getPrintReceiptDataV3(req.orderId);

                                        if (spOrderObj.Count() > 0)
                                        {
                                            var spOrderObj1 = spOrderObj.ToList();

                                            var groupedList = spOrderObj1.GroupBy(m => m.orderid)
                                             .Select(g => new GetCatalogOrdersSPResponse2
                                             {
                                                 id = g.First().id,
                                                 customer_mobile = g.First().customer_mobile,
                                                 orderType = g.First().orderType,
                                                 daily_order_id = g.First().daily_order_id,
                                                 fk_catalog_id = g.First().fk_catalog_id,
                                                 customer_name = g.First().customer_name,
                                                 fk_user_id = g.First().fk_user_id,
                                                 latitude = g.First().latitude,
                                                 longitude = g.First().longitude,
                                                 order_date = g.First().order_date,
                                                 update = g.First().update,
                                                 vendor_response = g.First().vendor_response,
                                                 currency = g.First().currency,
                                                 orderid = g.First().orderid,
                                                 status = g.First().status,
                                                 time = g.First().time,
                                                 remark = g.First().remark,
                                                 address_json = g.First().address_json,
                                                 address_line = g.First().address_line,
                                                 totalOrderPrice = g.First().totalOrderPrice,
                                                 charges = g.First().charges,
                                                 gst = g.First().gst,
                                                 payment_status = g.First().payment_status,
                                                 pay_amount = g.First().pay_amount,
                                                 delivery_person_name = g.First().delivery_person_name,
                                                 delivery_person_number = g.First().delivery_person_number,
                                                 kitchen_note = g.First().kitchen_note,
                                                 delivery_fee = g.First().delivery_fee,
                                                 discount_amount = g.First().discount_amount,
                                                 discount_percentage = g.First().discount_percentage,
                                                 other_fee = g.First().other_fee,
                                                 table_no = g.First().table_no,
                                                 subtotal = g.First().subtotal,
                                                 items = g.Select(m => new GetCatalogOrdersSPResponseItem
                                                 {
                                                     id = m.id,
                                                     item_price = m.item_price,
                                                     product_id = m.product_id,
                                                     quantity = m.quantity,
                                                     total_price = m.total_price,
                                                     item_id = m.item_id,
                                                     item_name = m.item_name

                                                 }).ToList()
                                             }).ToList();

                                            var item = groupedList[0];

                                            var items = item.items.Select(it => new ReviewOrderMetaFlowItem
                                            {
                                                retailer_id = req.orderId,
                                                name = it.item_name,
                                                amount = new ReviewOrderMetaFlowAmount
                                                {
                                                    value = it.item_price,
                                                    offset = 100
                                                },
                                                sale_amount = new ReviewOrderMetaFlowSaleAmount
                                                {
                                                    value = it.item_price,
                                                    offset = 100
                                                },
                                                quantity = it.quantity
                                            }).ToList();

                                            string message = "Thank you for your order! 🎊 We’re excited to let you know that your order has been confirmed and is now being processed.";
                                            string messageToSave = "Thank you for your order! We’re excited to let you know that your order has been confirmed and is now being processed.";
                                            ReviewOrderMetaFlow apiReviewRequest = new ReviewOrderMetaFlow
                                            {
                                                messaging_product = "whatsapp",
                                                recipient_type = "individual",
                                                to = req.custMobile,
                                                type = "interactive",
                                                interactive = new ReviewOrderMetaFlowInteractive
                                                {
                                                    type = "order_details",
                                                    header = new ReviewOrderMetaFlowHeader
                                                    {
                                                        type = "image",
                                                        image = new ReviewOrderMetaFlowImage
                                                        {
                                                            link = "https://upload.wikimedia.org/wikipedia/commons/thumb/3/3b/Home_made_sour_dough_bread.jpg/640px-Home_made_sour_dough_bread.jpg"
                                                        }
                                                    },
                                                    body = new ReviewOrderMetaFlowBody
                                                    {
                                                        text = message
                                                    },
                                                    action = new ReviewOrderMetaFlowAction
                                                    {
                                                        name = "review_and_pay",
                                                        parameters = new ReviewOrderMetaFlowParameters
                                                        {
                                                            reference_id = req.orderId,
                                                            type = "digital-goods",
                                                            payment_type = "upi",
                                                            payment_settings = new List<ReviewOrderMetaFlowPaymentSetting>
                                                            {
                                                                new ReviewOrderMetaFlowPaymentSetting
                                                                {
                                                                    type = "payment_link",
                                                                    payment_link = new ReviewOrderMetaFlowPaymentLink
                                                                    {
                                                                        uri = link
                                                                    }
                                                                }
                                                            },
                                                            currency = "INR",
                                                            total_amount = new ReviewOrderMetaFlowTotalAmount
                                                            {
                                                                value = item.totalOrderPrice,
                                                                offset = 100
                                                            },
                                                            order = new ReviewOrderMetaFlowOrder
                                                            {
                                                                status = "pending",
                                                                items = items,
                                                                subtotal = new ReviewOrderMetaFlowSubtotal
                                                                {
                                                                    value = item.subtotal,
                                                                    offset = 100
                                                                },
                                                                tax = new ReviewOrderMetaFlowTax
                                                                {
                                                                    value = "0",
                                                                    offset = 100,
                                                                    description = "other charges"
                                                                },
                                                                shipping = new ReviewOrderMetaFlowShipping
                                                                {
                                                                    value = item.delivery_fee,
                                                                    offset = 100,
                                                                    description = "delivery charge"
                                                                },
                                                                discount = new ReviewOrderMetaFlowDiscount
                                                                {
                                                                    value = 0,
                                                                    offset = 100,
                                                                    description = "coupons",
                                                                    discount_program_name = "optional_text"
                                                                }
                                                            }
                                                        }
                                                    }
                                                }
                                            };


                                            var spCredentialsObj = await _OrderServices.getWhatsappCredentials(req.userid, "");

                                            if (spCredentialsObj.Count() > 0)
                                            {
                                                var spCredentialsObj1 = spCredentialsObj.First();
                                                var requestWaUrl = "https://graph.facebook.com/v17.0/" + spCredentialsObj1.phone_no_id + "/messages";
                                                var sendGridToken = spCredentialsObj1.token;
                                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " META API REQUEST " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(apiReviewRequest));

                                                var utilFunction = new WhatsappUtils();
                                                var payload = JsonConvert.SerializeObject(apiReviewRequest);

                                                var apiResponse2 = utilFunction.sendMessage(requestWaUrl, sendGridToken, payload);

                                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " META API RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse2);


                                                var responseObj = JsonConvert.DeserializeObject<ExecuteTemplateApiResponse>(apiResponse2);

                                                var trackId = responseObj.messages[0].id;
                                                var totalQuantity = 0;

                                                foreach(var orderItem in spOrderObj1)
                                                {
                                                    totalQuantity += Convert.ToInt32(orderItem.quantity);
                                                }
                                                var messageToSave2 = JsonConvert.SerializeObject(new OrderReviewPayloadResponse
                                                {
                                                    message = messageToSave,
                                                    itemName = spOrderObj1[0].item_name,
                                                    orderId = spOrderObj1[0].orderid,
                                                    quantity = totalQuantity,
                                                    total = spOrderObj1[0].totalOrderPrice,
                                                });

                                                var spRes = await _OrderServices.insertWhatsappConversationV3(phoneNumberId, req.custMobile, messageToSave2, "", "1", "order_review", "");

                                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " ORDER REVIEW SP RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + spRes);

                                                // var spRes1 = await _OrderServices.insertWhatsappConversationV3(phoneNumberId, req.custMobile, "Review and pay", "", "1", "button", "");

                                                // CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " SP RESPONSE 2 " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + spRes1);

                                                // var spRes2 = await _OrderServices.insertWhatsappConversationV3(phoneNumberId, req.custMobile, "Pay now", "", "1", "button", "");

                                                // CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " SP RESPONSE 3 " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + spRes2);
                                            }

                                            response.ResponseCode = "00";
                                            response.ResponseMessage = "Order Details Fetched Successfully";
                                            response.Response = groupedList;

                                        }

                                        // CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " PHONEPE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(messageResponse));

                                        var spUpdateResObj = await _OrderServices.updatePaymentLink(req.userid, req.orderId, "razorpay", "razorpay", link);

                                    }

                                }

                            }
                        }
                        return Ok(response);

                    }
                    response.ResponseMessage = spResObj1.Message;
                    response.Response = spResObj1;
                }

                return Ok(response);
            }
            catch (Exception ex)
            {
                response.ResponseMessage = ex.Message;

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " EXCEPTION GENERATE PAYMENT LINK " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok(response);
        }

        [HttpPost]
        [Route("generatePaymentIntent2")]
        public async Task<IActionResult> generatePaymentIntent2(GeneratePaymentIntentRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "User Invitation Failed", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
            try
            {

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _OrderServices.authorization(authHeader, IpAddress);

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

                var spResObj = await _OrderServices.generatePaymentLink(req.userid, req.orderId);

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.First();


                    if (spResObj1.Id == "Y")
                    {
                        var paramArr = spResObj1.Extra.Split("|");
                        var orderAmount = paramArr[0];
                        var phoneNumberId = paramArr[1];
                        var metaToken = paramArr[2];

                        //  https://graph.facebook.com/v17.0/114303904624110/messages
                        var requestWaUrl = "https://graph.facebook.com/v17.0/" + phoneNumberId + "/messages";
                        var sendGridToken = metaToken;
                        var link = "https://www.sandbox.paypal.com/checkoutnow?token=6UC71385G1657872C";
                        var apiRequest = new SendPaymentLinkAPIRequest
                        {
                            messaging_product = "whatsapp",
                            recipient_type = "individual",
                            to = req.custMobile,
                            type = "interactive",
                            interactive = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIInteractive
                            {
                                type = "cta_url",
                                header = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIHeader
                                {
                                    type = "text",
                                    text = "Payment"
                                },
                                body = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIBody
                                {
                                    text = "Tap the button below to pay for your order."
                                },
                                footer = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIFooter
                                {
                                    text = "Thank You."
                                },
                                action = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIAction
                                {
                                    name = "cta_url",
                                    parameters = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIParameters
                                    {
                                        display_text = "Pay Now",
                                        url = link
                                    }
                                }
                            }
                        };

                        var payload = JsonConvert.SerializeObject(apiRequest);
                        var whatsappUtilFunction = new WhatsappUtils();
                        var messageResponse = whatsappUtilFunction.sendMessage(requestWaUrl, sendGridToken, payload);

                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " SEND PAYMENT LINK WA RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(messageResponse));

                        // var spUpdateResObj = await _OrderServices.updatePaymentLink(req.userid, req.orderId, apiResponseForVirtual.data.accountno, apiResponseForVirtual.data.ifsccode, link);


                        UtilFunction utilFunction = new UtilFunction();
                        response.ResponseCode = "00";
                        response.ResponseMessage = "PAYMENT LINK SEND SUCCESSFULLY";
                        response.Response = new GeneratePaymentIntentResponse
                        {

                            paymentLink = link,
                        };

                        return Ok(response);

                    }
                    response.ResponseMessage = spResObj1.Message;
                    response.Response = spResObj1;
                }

                return Ok(response);
            }
            catch (Exception ex)
            {
                response.ResponseMessage = ex.Message;

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " EXCEPTION GENERATE PAYMENT LINK " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok(response);
        }

        [HttpPost]
        [Route("paymentCapture")]
        public async Task<IActionResult> paymentCapture(VirtualRechargeWebhookRequest.Root req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "FAILED" };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
            try
            {

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " paymentCapture " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));

                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var userName = User.Identity?.Name;


                String methodofpay = req.payload.payment.entity.method.ToString();

               // string 

                if (methodofpay == "NEFT" || methodofpay == "IMPS")
                {
                    //var entity = payment["entity"];
                    var virtual_account = req.account_id;
                    var entityAccount = req.account_id;
                    var bank_transfer = methodofpay;
                    var entityTransfer = req.payload.payment.entity.entity.ToString(); ;
                    var payer_bank_account = req.payload.payment.entity.bank.ToString();
                    //entity["id"].ToString() + "," + entity["method"].ToString() +
                    VAProperty2 objP = new VAProperty2();

                    //|virtual_account,Uvatravel,R1257|IMPS,106312038832,bt_GiUb0T99ifPXuJ,7911611325,ANKITSHARMA,Kotak Mahindra Bank,KKBK0000000

                    objP.virtualbankaccount = req.account_id;
                    objP.bene_name = "ANLOOK";
                    objP.mode = methodofpay;
                    objP.utrno = req.payload.payment.entity.id.ToString();
                    objP.razorid = req.account_id.ToString();
                    objP.sender_accno = req.payload.payment.entity.bank.ToString();
                    objP.sender_name = req.payload.payment.entity.email.ToString();
                    objP.sender_bank = "";
                    objP.sender_ifsc = req.payload.payment.entity.contact.ToString();
                    objP.fullresponse = JsonConvert.SerializeObject(req);
                    objP.amount = Convert.ToDecimal(req.payload.payment.entity.amount.ToString());

                    var objGetPropertyMembers = await _OrderServices.orderPaymentCaptured(objP.utrno, objP.razorid, methodofpay, objP.sender_accno + " | " + objP.sender_ifsc, Convert.ToString(objP.amount), JsonConvert.SerializeObject(req));

                }
                else
                {

                    //var entity = payment["entity"];
                    var virtual_account = req.account_id;
                    var entityAccount = req.account_id;

                    VAProperty2 objP = new VAProperty2();
                    objP.virtualbankaccount = req.account_id;
                    objP.bene_name = "ANLOOK";
                    objP.mode = methodofpay;
                    objP.utrno = req.payload.payment.entity.id.ToString();
                    objP.razorid = req.account_id.ToString();
                    objP.sender_accno = req.payload.payment.entity.bank.ToString();
                    objP.sender_name = req.payload.payment.entity.email.ToString();
                    objP.sender_bank = "";
                    objP.sender_ifsc = req.payload.payment.entity.contact.ToString();
                    objP.fullresponse = JsonConvert.SerializeObject(req);
                    objP.amount = Convert.ToDecimal(req.payload.payment.entity.amount.ToString());

                    var saveDbResponse = await _OrderServices.orderPaymentCaptured(objP.utrno, objP.razorid, methodofpay, objP.sender_accno + " | " + objP.sender_ifsc, Convert.ToString(objP.amount), JsonConvert.SerializeObject(req));


                    if (saveDbResponse.Count() > 0)
                    {
                        var saveDbResponse1 = saveDbResponse.First();
                        if (saveDbResponse1.Id == "Y")
                        {

                            var deliveryParams = saveDbResponse1.Extra.ToString().Split("|");
                            var orderId = deliveryParams[0];
                            var taskName = deliveryParams[1];
                            var merchantId = deliveryParams[2];
                            var taskLatitude = deliveryParams[3];
                            var taskLongitude = deliveryParams[4];
                            var merchantLatitude = deliveryParams[5];
                            var merchantLongitude = deliveryParams[6];
                            var custMobile = deliveryParams[7];
                            var custEmail = deliveryParams[8];
                            var custName = deliveryParams[9];
                            var deliveryDate = deliveryParams[10];
                            var deliveryAddress = deliveryParams[11];
                            var merchantName = deliveryParams[12];
                            var merchantMobile = deliveryParams[13];
                            var merchantAddress = deliveryParams[14];
                            var orderAmount = deliveryParams[15];
                            var restaurantName = deliveryParams[16];
                            var deliveryPartner = deliveryParams[17];
                            var userid = deliveryParams[18];
                            var orderType = deliveryParams[19];
                            var dailyOrderId = deliveryParams[20];

                            string userIdNew = userid;
                            await _webSocketManager.SendMessageToRoom(userIdNew + "_order_update_master_v1", "System", "Payment Received For Order #"+orderId);

                            if(orderType== "takeway" || orderType == "takeaway" || orderType == "car_order")
                            {

                            }
                            else
                            {
                                if (deliveryPartner == "PACKKY")
                                {
                                    Dictionary<string, string> request = new Dictionary<string, string>
                                        {
                                            { "action", "addTask" },
                                            { "task_id", "" },
                                            { "order_id", orderId },
                                            { "task_lat",taskLatitude },
                                            { "task_lng", taskLongitude },
                                            { "dropoff_lat", merchantLatitude },
                                            { "dropoff_lng", merchantLongitude },
                                            { "task_description", taskName },
                                            { "trans_type", "delivery" },
                                            { "contact_number", custMobile },
                                            { "email_address", custEmail },
                                            { "customer_name", custName },
                                            { "delivery_date", deliveryDate },
                                            { "delivery_address", deliveryAddress },
                                            { "dropoff_merchant", merchantId },
                                            { "dropoff_contact_name", merchantName },
                                            { "dropoff_contact_number", merchantMobile },
                                            { "drop_address", merchantAddress },
                                            { "team_id", "" },
                                            { "driver_id", "" },
                                            { "YII_CSRF_TOKEN", "9ef1824266febe42ca03b7449061873e7eb39cb1" },
                                            { "total_w_tax", orderAmount }
                                        };

                                    var orderUtils = new OrderUtils();
                                    var SESSION_ID = this._configKeys.Value.PACKKY_SESSION_ID;

                                    // var deliveryCreateResponse = orderUtils.createTaskPeckky("https://chaafo.com/driver/ajax/addTask", request, SESSION_ID);

                                    var requestUrl = "https://chaafo.com/driver/api/addTask?api_key=788a0242c32bd3a6eb47b52bf9fe0f5c&task_id=&order_id=" + orderId + "&task_lat=" + taskLatitude + "&task_lng=" + taskLongitude + "&dropoff_lat=" + merchantLatitude + "&dropoff_lng=" + merchantLongitude + "&task_description=" + taskName + "&trans_type=delivery&contact_number=" + custMobile + "&email_address=" + custEmail + "&customer_name=" + custName + "&delivery_date=" + deliveryDate + "&delivery_address=" + deliveryAddress + "&dropoff_merchant=" + merchantId + "&dropoff_contact_name=" + merchantName + "&dropoff_contact_number=" + merchantMobile + "&drop_address=" + merchantAddress + "&team_id=&driver_id=&total_w_tax=" + orderAmount + "&dropoff_merchant_name=" + restaurantName;

                                    UtilFunction utilFunction = new UtilFunction();

                                    var apiResponse = utilFunction.GetMethod(requestUrl);

                                    await _webSocketManager.SendMessageToRoom(userIdNew + "_order_update_master_v1", "System", "Order with OrderId #" + orderId + " Assigned to Packky");




                                    // New Packky
                                    var deliveryRequest = new CreateDeliveryPackkyRequest
                                    {
                                        customerMobile = custMobile,
                                        customerName = custName,
                                        deliveryAddress = deliveryAddress,
                                        deliveryDate = deliveryDate,
                                        deliveryLatitude = "",
                                        deliveryLongitude  = "",
                                        orderId = orderId,
                                        restaurantEmail = "admin@chaafo.com",
                                        restaurantId = userid,
                                        restaurantNumber = merchantMobile,
                                        taskDescription = taskName,
                                        taskType = "delivery",
                                        userType = "merchant",
                                        dailyOrderId = dailyOrderId
                                    };

                                    var deliveryDetails = new DeliveryDetails
                                    {
                                        items = new List<DeliveryDetailsItem>()
                                    };

                                    deliveryRequest.deliveryDetails = deliveryDetails;

                                    var deliveryPayload = JsonConvert.SerializeObject(deliveryRequest);

                                    var deliveryResponse = utilFunction.PostMethod("https://api.packky.com/api/Task/v1.0/createTask", "cGFja2t5QGdtYWlsLmNvbTpaOTBMVE8zNFJUTlFHVDQ5TENJWVJWVFhKRVJaVEtYOA==", deliveryPayload);
                               
                                }
                            }
                        




                            // CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " DELIVERY CREATE RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + deliveryCreateResponse);

                        }




                    }

                    
                }


                return Ok(response);
            }
            catch (Exception ex)
            {
                response.ResponseMessage = ex.Message;
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " EXCEPTION paymentCapture " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok(response);
        }

        [HttpPost]
        [Route("v1.0/assignDeliveryPartner")]
        public async Task<IActionResult> assignDeliveryPartnerV1(AssignDeliveryPartnerRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Orders Not Found", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {
                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " assignDeliveryPartner " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                var userName = User.Identity?.Name;

                var saveDbResponse = await _OrderServices.getOrderDeliveryInfo(req.userid,req.orderId,req.platform);

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " assignDeliveryPartner " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(saveDbResponse));


                if (saveDbResponse.Count() > 0)
                {
                    var saveDbResponse1 = saveDbResponse.First();
                    var orderId = saveDbResponse1.orderId;
                    var taskName = saveDbResponse1.taskName;
                    var merchantId = saveDbResponse1.userId;
                    var taskLatitude = "";
                    var taskLongitude = "";
                    var merchantLatitude = "";
                    var merchantLongitude = "";
                    var custMobile = saveDbResponse1.custMobile;
                    var custEmail = saveDbResponse1.custName;
                    var custName = saveDbResponse1.custName;
                    var deliveryDate = saveDbResponse1.deliveryDate;
                    var deliveryAddress = saveDbResponse1.deliveryAddress;
                    var merchantName = "";
                    var merchantMobile = saveDbResponse1.restaurantMobile;
                    var merchantAddress = "";
                    var orderAmount = "";
                    var restaurantName = saveDbResponse1.restaurantMobile;
                    var deliveryPartner = req.deliveryPartner;
                    var userid = saveDbResponse1.userId;
                    var orderType = saveDbResponse1.orderType;
                    var dailyOrderId = saveDbResponse1.dailyOrderNumber;

                    string userIdNew = userid;
                    // await _webSocketManager.SendMessageToRoom(userIdNew + "_order_update_master_v1", "System", "Payment Received For Order #" + orderId);

                    if (orderType == "takeway" || orderType == "takeaway")
                    {

                    }
                    else
                    {
                        if (deliveryPartner == "packky")
                        {

                            var orderUtils = new OrderUtils();
                            var SESSION_ID = this._configKeys.Value.PACKKY_SESSION_ID;

                            // var deliveryCreateResponse = orderUtils.createTaskPeckky("https://chaafo.com/driver/ajax/addTask", request, SESSION_ID);

                            var requestUrl = "https://chaafo.com/driver/api/addTask?api_key=788a0242c32bd3a6eb47b52bf9fe0f5c&task_id=&order_id=" + orderId + "&task_lat=" + taskLatitude + "&task_lng=" + taskLongitude + "&dropoff_lat=" + merchantLatitude + "&dropoff_lng=" + merchantLongitude + "&task_description=" + taskName + "&trans_type=delivery&contact_number=" + custMobile + "&email_address=" + custEmail + "&customer_name=" + custName + "&delivery_date=" + deliveryDate + "&delivery_address=" + deliveryAddress + "&dropoff_merchant=" + merchantId + "&dropoff_contact_name=" + merchantName + "&dropoff_contact_number=" + merchantMobile + "&drop_address=" + merchantAddress + "&team_id=&driver_id=&total_w_tax=" + orderAmount + "&dropoff_merchant_name=" + restaurantName;

                            UtilFunction utilFunction = new UtilFunction();

                            var apiResponse = utilFunction.GetMethod(requestUrl);

                           //  await _webSocketManager.SendMessageToRoom(userIdNew + "_order_update_master_v1", "System", "Order with OrderId #" + orderId + " Assigned to Packky");




                            // New Packky
                            var deliveryRequest = new CreateDeliveryPackkyRequest
                            {
                                customerMobile = custMobile,
                                customerName = custName,
                                deliveryAddress = deliveryAddress,
                                deliveryDate = deliveryDate,
                                deliveryLatitude = "",
                                deliveryLongitude = "",
                                orderId = orderId,
                                restaurantEmail = "admin@chaafo.com",
                                restaurantId = userid,
                                restaurantNumber = merchantMobile,
                                taskDescription = taskName,
                                taskType = "delivery",
                                userType = "merchant",
                                dailyOrderId = dailyOrderId
                            };

                            var deliveryDetails = new DeliveryDetails
                            {
                                items = new List<DeliveryDetailsItem>()
                            };

                            deliveryRequest.deliveryDetails = deliveryDetails;

                            var deliveryPayload = JsonConvert.SerializeObject(deliveryRequest);

                            var deliveryResponse = utilFunction.PostMethod("https://api.packky.com/api/Task/v1.0/createTask", "cGFja2t5QGdtYWlsLmNvbTpaOTBMVE8zNFJUTlFHVDQ5TENJWVJWVFhKRVJaVEtYOA==", deliveryPayload);

                            response.ResponseCode = "00";
                            response.ResponseMessage = "SUCCESS";
                        }
                    }


                }
                return Ok(response);
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " assignDeliveryPartner " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                response.ResponseMessage = ex.Message;

            }
            return Ok(response);
        }


        [HttpPost]
        [Route("v1.0/getAllOrderData")]
        public async Task<IActionResult> getOrderDataV1(GetOrdersDataRequest req)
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

                var spResObj = await _OrderServices.getOrderDataV1(req.adminId);

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.ToList();

                    GetAllOrdersDataSPResponse orderObj = new GetAllOrdersDataSPResponse();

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
        [Route("v1.0/getOrderAnalytics")]
        public async Task<IActionResult> getOrderAnalyticsV1(GetOrdersAnalyticsRequest req)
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

                var spResObj = await _OrderServices.getOrderDataV1(req.userid);

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.ToList();
                    long accepted = 0, cart = 0, completed = 0, delivered = 0, Paid = 0, ready_for_takeway = 0, received = 0, rejected = 0,totalOrders = 0;
                    decimal acceptedAmount = 0, cartAmount = 0, completedAmount = 0, deliveredAmount = 0, PaidAmount = 0, ready_for_takewayAmount = 0, receivedAmount = 0, rejectedAmount = 0, totalOrdersAmount = 0;

                    foreach (var order in spResObj1)
                    {
                        if(order.status== "accepted")
                        {
                            accepted += 1;
                            totalOrders += 1;

                            acceptedAmount += Convert.ToDecimal(order.totalOrderPrice);
                            totalOrdersAmount += Convert.ToDecimal(order.totalOrderPrice);
                        }
                        else if (order.status == "cart")
                        {
                            cart += 1;
                            // totalOrders += 1;

                            cartAmount += Convert.ToDecimal(order.totalOrderPrice);
                        }
                        else if (order.status == "completed")
                        {
                            completed += 1;
                            totalOrders += 1;

                            completedAmount += Convert.ToDecimal(order.totalOrderPrice);
                            totalOrdersAmount += Convert.ToDecimal(order.totalOrderPrice);
                            if (order.orderType == "home_delivery")
                            {
                                delivered += 1;
                                deliveredAmount += Convert.ToDecimal(order.totalOrderPrice);
                            }
                        }
                        else if (order.status == "delivered")
                        {
                            delivered += 1;
                            totalOrders += 1;

                            deliveredAmount += Convert.ToDecimal(order.totalOrderPrice);
                            totalOrdersAmount += Convert.ToDecimal(order.totalOrderPrice);
                        }
                        else if (order.status == "Paid")
                        {
                            Paid += 1;
                            totalOrders += 1;

                            PaidAmount += Convert.ToDecimal(order.totalOrderPrice);
                            totalOrdersAmount += Convert.ToDecimal(order.totalOrderPrice);
                        }
                        else if (order.status == "ready_for_takeway")
                        {
                            ready_for_takeway += 1;
                            totalOrders += 1;

                            ready_for_takewayAmount += Convert.ToDecimal(order.totalOrderPrice);
                            totalOrdersAmount += Convert.ToDecimal(order.totalOrderPrice);
                        }
                        else if (order.status == "received")
                        {
                            received += 1;
                            totalOrders += 1;

                            receivedAmount += Convert.ToDecimal(order.totalOrderPrice);
                            totalOrdersAmount += Convert.ToDecimal(order.totalOrderPrice);
                        }
                        else if (order.status == "rejected")
                        {
                            rejected += 1;
                            totalOrders += 1;

                            rejectedAmount += Convert.ToDecimal(order.totalOrderPrice);
                            totalOrdersAmount += Convert.ToDecimal(order.totalOrderPrice);
                        }
                    }

                    response.ResponseCode = "00";
                    response.ResponseMessage = "Orders Fetched Successfully";
                    response.Response = new GetOrderAnalyticsResponse2
                    {
                        acceptedOrders = Convert.ToString(accepted),
                        completedOrders = Convert.ToString(completed),
                        deliveredOrders = Convert.ToString(delivered),
                        initiatedOrders = Convert.ToString(cart),
                        paidOrders = Convert.ToString(Paid),
                        readyForTakewayOrders = Convert.ToString(ready_for_takeway),
                        receivedOrders = Convert.ToString(received),
                        rejectedOrders = Convert.ToString(rejected),
                        totalOrders = Convert.ToString(totalOrders),
                        acceptedOrdersAmount = Convert.ToString(acceptedAmount),
                        completedOrdersAmount = Convert.ToString(completedAmount),
                        deliveredOrdersAmount = Convert.ToString(deliveredAmount),
                        initiatedOrdersAmount = Convert.ToString(cartAmount),
                        paidOrdersAmount = Convert.ToString(PaidAmount),
                        readyForTakewayOrdersAmount = Convert.ToString(ready_for_takewayAmount),
                        receivedOrdersAmount = Convert.ToString(receivedAmount),
                        rejectedOrdersAmount = Convert.ToString(rejectedAmount),
                        totalOrdersAmount = Convert.ToString(totalOrdersAmount)
                    };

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
        [Route("addToCart")]
        public async Task<IActionResult> addToCart(PlaceOrderRequest req)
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

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " ADD TO CART REQUEST " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));

                var order = req.items;
                var custMobile = req.custMobile;
                var custName = req.custName;

                var orders = order;
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "ADD TO CART ORDER ITEMS " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(orders));
                var orderId2 = req.orderId;
                // var trackId = responseObj.messages[0].id;
                var insertObjs = new List<InsertCatelogOrderSPResponse>();
                int itemCount = 0;
                decimal orderPrice = 0;
                foreach (var item in orders)
                {
                    response.ResponseCode = "00";
                    response.ResponseCode = "Catalog Inserted";
                    if (item.itemPrice != null && Convert.ToDecimal(item.itemPrice) > 0)
                    {
                        var insertObj = await _OrderServices.addItemToCart(req.userid, item.productId, item.productName, Convert.ToString(item.quantity), Convert.ToString(item.itemPrice), req.currency, custMobile, custName, JsonConvert.SerializeObject(req), orderId2, item.sizeId, "", "add", item.itemImage, item.actualName, item.sizeWords, item.customization);
                        insertObjs.Add(insertObj.First());
                    }
                    
                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " ADD TO CART ORDER SINGLE ITEM " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(item));
                    itemCount += 1;
                    orderPrice += (Convert.ToDecimal(item.quantity) * Convert.ToDecimal(item.itemPrice));
                }

                if (insertObjs.Count() > 0 && insertObjs.First().Extra.Contains("|"))
                {
                    response.ResponseCode = "00";
                    response.ResponseMessage = "SUCCESS";

                }

                return Ok(response);
            }
            catch (Exception ex)
            {
                response.ResponseMessage = ex.Message;

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " EXCEPTION ADD TO CART " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok(response);
        }

        [HttpPost]
        [Route("removeFromCart")]
        public async Task<IActionResult> removeFromCart(PlaceOrderRequest req)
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

                var order = req.items;
                var custMobile = req.custMobile;
                var custName = req.custName;

                var orders = order;
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY ORDER ITEMS " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(orders));
                var orderId2 = req.orderId;
                // var trackId = responseObj.messages[0].id;
                var insertObjs = new List<InsertCatelogOrderSPResponse>();
                int itemCount = 0;
                decimal orderPrice = 0;
                foreach (var item in orders)
                {
                    response.ResponseCode = "00";
                    response.ResponseCode = "Catalog Edited";
                    if (item.itemPrice != null && Convert.ToDecimal(item.itemPrice) > 0) 
                    { 
                        var insertObj = await _OrderServices.removeItemFromCart(req.userid, item.productId, item.productName, Convert.ToString(item.quantity), Convert.ToString(item.itemPrice), req.currency, custMobile, custName, JsonConvert.SerializeObject(req), orderId2, item.sizeId, "", "remove", item.itemImage, item.actualName, item.sizeWords, item.customization);
                        insertObjs.Add(insertObj.First());
                    }
                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY ORDER SINGLE ITEM " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(item));
                    itemCount += 1;
                    orderPrice += (Convert.ToDecimal(item.quantity) * Convert.ToDecimal(item.itemPrice));
                }

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY ORDER SINGLE ITEM " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(insertObjs));

                if (insertObjs.Count() > 0 && insertObjs.First().Extra.Contains("|"))
                {
                    response.ResponseCode = "00";
                    response.ResponseMessage = "SUCCESS";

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
        [Route("removeItemFromCart")]
        public async Task<IActionResult> removeItemFromCart(RemoveItemFromCartRequest req)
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

                var insertObj = await _OrderServices.removeItemFromCart(req.userid, req.itemId, "", "", "", "", "", "", JsonConvert.SerializeObject(req), req.orderId, "", "", "remove_item", "", "", "","");

                if (insertObj.Count() > 0 )
                {
                    var insertObj1 = insertObj.First();

                    if (insertObj1.Id == "Y")
                    {
                        response.ResponseCode = "00";
                        response.ResponseMessage = "SUCCESS";
                    }
                    else
                    {
                        response.ResponseCode = "02";
                        response.ResponseMessage = "Item Deletion Failed";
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
        [Route("clearCart")]
        public async Task<IActionResult> clearCart(ClearCartRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Clear Cart Failed", Response = null };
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

                var orderId2 = req.orderId;
                // var trackId = responseObj.messages[0].id;
                var insertObjs = new List<InsertCatelogOrderSPResponse>();

                var insertObj = await _OrderServices.removeItemFromCart(req.userid, "", "", "", "", "", "", "", JsonConvert.SerializeObject(req), orderId2, "", "", "clear","","","","");

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY ORDER SINGLE ITEM " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(insertObjs));

                if (insertObjs.Count() > 0 && insertObjs.First().Extra.Contains("|"))
                {
                    response.ResponseCode = "00";
                    response.ResponseMessage = "SUCCESS";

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
        [Route("placeOrder")]
        public async Task<IActionResult> placeOrder(PlaceOrderRequest2 req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "00", ResponseMessage = "SUCCESS", Response = null };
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


                var spResObj = await _OrderServices.getPrintReceiptDataV3(req.orderId);

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.First();

                    var custMobile = spResObj1.customer_mobile;
                    var custName = spResObj1.customer_name;

                    var orderId2 = req.orderId;

                    var spCredentialsObj = await _OrderServices.getWhatsappCredentials(spResObj1.fk_user_id, "");

                    if (spCredentialsObj.Count() > 0)
                    {

                        if (spResObj1.orderType == "dining")
                        {
                            var custNameWithoutEmojis = WhatsappUtils.RemoveEmojis(custName);

                            custMobile = custMobile.Replace("+", "");
                            custMobile = custMobile.Replace(" ", "");
                            var saveMessage = await _WhatsappServices.placeOrderV1(req.orderId, "dining", custNameWithoutEmojis, "", "");

                            var spCredentialsObj1 = spCredentialsObj.First();
                            var requestUrl = "https://graph.facebook.com/v17.0/" + spCredentialsObj1.phone_no_id + "/messages";
                            var sendGridToken = spCredentialsObj1.token;

                            var utilFunction = new WhatsappUtils();
                            // var message = "Thank you for your order! We’re preparing your meal and will be with you shortly!";
                            string message = string.Format("Thank you for your order, {0}! Our team is preparing your meal, and it will be served shortly. We hope you enjoy your dining experience!", custName);
                            var payload = utilFunction.createTemplatePayLoads("dinning_order_accepted", new string[] { custMobile, message });

                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " PLACE ORDER " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + payload);

                            var apiResponse = utilFunction.sendMessage(requestUrl, sendGridToken, payload);

                            var responseObj = JsonConvert.DeserializeObject<ExecuteTemplateApiResponse>(apiResponse);

                            var trackId = responseObj.messages[0].id;

                            var orderMessageCountSPRes = await _WhatsappServices.orderMessagesCountV1(spCredentialsObj1.phone_no_id, custMobile);

                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " PLACE ORDER " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(orderMessageCountSPRes));


                            await _WhatsappServices.orderMessagesCountV1(spCredentialsObj1.phone_no_id, custMobile);
                            await _WhatsappServices.insertWhatsappConversationV3(spCredentialsObj1.phone_no_id, custMobile, message, trackId, "1", "text", "");
                            await _WhatsappServices.insertWhatsappConversationV3(spCredentialsObj1.phone_no_id, custMobile, message, trackId, "1", "text", "");
                            var orderTypesArr = new List<string> { "Add Item", "Process Bill" };

                            foreach (var option in orderTypesArr)
                            {
                                await _WhatsappServices.insertWhatsappConversationV3(spCredentialsObj1.phone_no_id, custMobile, option, "", "1", "button", "");

                            }
                        }
                        else if(spResObj1.orderType == "home_delivery")
                        {
                            var spCredentialsObj1 = spCredentialsObj.First();
                            var custNameWithoutEmojis = WhatsappUtils.RemoveEmojis(custName);

                            custMobile = custMobile.Replace("+", "");
                            custMobile = custMobile.Replace(" ", "");
                            var saveMessage = await _WhatsappServices.placeOrderV1(req.orderId, "home_delivery", custNameWithoutEmojis, "", "");

                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY ADDRESS_TRACK " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(saveMessage));

                            if (saveMessage.Count() > 0 && saveMessage.First().Extra.Split("|")[0] != "")
                            {
                                //  https://graph.facebook.com/v17.0/114303904624110/messages
                                var requestUrl = "https://graph.facebook.com/v17.0/" + spCredentialsObj1.phone_no_id + "/messages";
                                var sendGridToken = spCredentialsObj1.token;
                                var address = saveMessage.First().Extra.Split("|")[0];

                                string addressMessage = "Are you wanted to continue with the previously used address: " + address + "?";
                                var apiRequest = new RequestAddressMetaRequest
                                {
                                    messaging_product = "whatsapp",
                                    recipient_type = "individual",
                                    interactive = new RequestAddressMetaInteractive
                                    {
                                        type = "button",
                                        body = new RequestAddressMetaBody
                                        {
                                            text = addressMessage
                                        },
                                        action = new RequestAddressMetaAction
                                        {
                                            buttons = new List<RequestAddressButton>
                                        {
                                            new RequestAddressButton
                                            {
                                                type = "reply",
                                                reply = new RequestAddressButtonReply{
                                                    id = "address-confirm-button",
                                                    title = "Yes"
                                                }
                                            },
                                            new RequestAddressButton
                                            {
                                                type = "reply",
                                                reply = new RequestAddressButtonReply{
                                                    id = "address-change-button",
                                                    title = "Change"
                                                }
                                            }
                                        }
                                        }
                                    },
                                    to = custMobile,
                                    type = "interactive"
                                };

                                var payload = JsonConvert.SerializeObject(apiRequest);
                                var utilFunction = new WhatsappUtils();
                                var apiResponse = utilFunction.sendMessage(requestUrl, sendGridToken, payload);
                                await _WhatsappServices.orderMessagesCountV1(spCredentialsObj1.phone_no_id, custMobile);
                                var responseObj = JsonConvert.DeserializeObject<ExecuteTemplateApiResponse>(apiResponse);

                                var messageId3 = responseObj.messages[0].id;

                                await _WhatsappServices.insertWhatsappConversationV3(spCredentialsObj1.phone_no_id, custMobile, addressMessage, messageId3, "1", "text", "");
                                await _WhatsappServices.insertWhatsappConversationV3(spCredentialsObj1.phone_no_id, custMobile, "Yes", "", "1", "button", "");
                                await _WhatsappServices.insertWhatsappConversationV3(spCredentialsObj1.phone_no_id, custMobile, "Change", "", "1", "button", "");

                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse);

                            }
                            else
                            {
                                //  https://graph.facebook.com/v17.0/114303904624110/messages
                                var requestUrl = "https://graph.facebook.com/v17.0/" + spCredentialsObj1.phone_no_id + "/messages";
                                var sendGridToken = spCredentialsObj1.token;

                                var apiRequest = new RequestAddressMetaRequest
                                {
                                    messaging_product = "whatsapp",
                                    recipient_type = "individual",
                                    interactive = new RequestAddressMetaInteractive
                                    {
                                        type = "address_message",
                                        body = new RequestAddressMetaBody
                                        {
                                            text = "Thanks for your order! Tell us what address you’d like this order delivered to."
                                        },
                                        action = new RequestAddressMetaAction
                                        {
                                            name = "address_message",
                                            parameters = new RequestAddressMetaParameters
                                            {
                                                country = "IN",
                                                values = new RequestAddressMetaValues
                                                {
                                                    name = "",
                                                    phone_number = custMobile
                                                }
                                            }
                                        }
                                    },
                                    to = custMobile,
                                    type = "interactive"
                                };

                                var payload = JsonConvert.SerializeObject(apiRequest);
                                var utilFunction = new WhatsappUtils();
                                var apiResponse = utilFunction.sendMessage(requestUrl, sendGridToken, payload);
                                await _WhatsappServices.orderMessagesCountV1(spCredentialsObj1.phone_no_id, custMobile);

                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse);

                            }

                        }
                        else if (spResObj1.orderType == "takeaway")
                        {
                            var spCredentialsObj1 = spCredentialsObj.First();
                            var custNameWithoutEmojis = WhatsappUtils.RemoveEmojis(custName);

                            custMobile = custMobile.Replace("+", "");
                            custMobile = custMobile.Replace(" ", "");
                            // var saveMessage = await _WhatsappServices.updateOrderType(message.context.id, "home_delivery", custNameWithoutEmojis, "", "");
                            
                            var saveMessage2 = await _WhatsappServices.placeOrderV1(req.orderId, "takeaway", custNameWithoutEmojis, "", "");

                            var saveMessage = await _WhatsappServices.updateOrderType(custMobile, "last_order");

                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(saveMessage));

                            if (saveMessage.Count() > 0 && saveMessage2.First().Id == "Y")
                            {
                                var saveMessage1 = saveMessage.First();
                                var paramArr = saveMessage1.Extra.Split("|");

                                var address = paramArr[0];
                                var orderId = paramArr[1];
                                var custMobile1 = paramArr[2];
                                var custName1 = paramArr[3];
                                var userid = paramArr[4];

                                GeneratePaymentIntentRequest payment = new GeneratePaymentIntentRequest
                                {
                                    custMobile = custMobile1,
                                    orderId = orderId,
                                    custName = custName1,
                                    userid = spCredentialsObj1.userid
                                };
                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK PAYMENT LINK REQUEST " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(payment));

                                // UtilFunction utilFunction2 = new UtilFunction();
                                string paymentApiResponse = utilFunction.PostMethod2(applicationBaseUrl + "/api/Order/generatePaymentIntent", "YW5sb29rQGdtYWlsLmNvbTpBbmxvb2tAMTIzNDU=", JsonConvert.SerializeObject(payment));
                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK PAYMENT LINK RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(paymentApiResponse));

                                var orderMessageCountSPRes = await _WhatsappServices.orderMessagesCountV1(spCredentialsObj1.phone_no_id, custMobile);

                            }
                            else
                            {
                                //  https://graph.facebook.com/v17.0/114303904624110/messages
                                var requestUrl2 = "https://graph.facebook.com/v17.0/" + spCredentialsObj1.phone_no_id + "/messages";
                                var sendGridToken2 = spCredentialsObj1.token;

                                var apiRequest22 = new SendInstantMessageAPIRequest
                                {
                                    messaging_product = "whatsapp",
                                    recipient_type = "individual",
                                    text = new SendInstantMessageAPIRequest.SendInstantMessageAPIText
                                    {
                                        body = "Hello! 👋\nThis order can’t be changed as the order preference has already been selected.",
                                        preview_url = true,
                                    },
                                    to = custMobile,
                                    type = "text"
                                };

                                var payload2 = JsonConvert.SerializeObject(apiRequest22);
                                var utilFunction2 = new WhatsappUtils();
                                var apiResponse2 = utilFunction2.sendMessage(requestUrl2, sendGridToken2, payload2);
                            }

                            /*
                            //  https://graph.facebook.com/v17.0/114303904624110/messages
                            var requestUrl2 = "https://graph.facebook.com/v17.0/" + spCredentialsObj1.phone_no_id + "/messages";
                            var sendGridToken2 = spCredentialsObj1.token;

                            var apiRequest22 = new SendInstantMessageAPIRequest
                            {
                                messaging_product = "whatsapp",
                                recipient_type = "individual",
                                text = new SendInstantMessageAPIRequest.SendInstantMessageAPIText
                                {
                                    body = "Thanks for your order! We've received it and it's being prepared with care. Your delicious meal will be on its way to you soon. Enjoy!",
                                    preview_url = true,
                                },
                                to = custMobile,
                                type = "text"
                            };

                            var payload2 = JsonConvert.SerializeObject(apiRequest22);
                            var utilFunction2 = new WhatsappUtils();
                            var apiResponse2 = utilFunction2.sendMessage(requestUrl2, sendGridToken2, payload2);

                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse2);
                            */

                        }
                        else if (spResObj1.orderType == "car_order")
                        {
                            var spCredentialsObj1 = spCredentialsObj.First();
                            var custNameWithoutEmojis = WhatsappUtils.RemoveEmojis(custName);

                            custMobile = custMobile.Replace("+", "");
                            custMobile = custMobile.Replace(" ", "");
                            // var saveMessage = await _WhatsappServices.updateOrderType(message.context.id, "home_delivery", custNameWithoutEmojis, "", "");

                            var saveMessage2 = await _WhatsappServices.placeOrderV1(req.orderId, "car_order", custNameWithoutEmojis, "", "");

                            var saveMessage = await _WhatsappServices.updateOrderType(custMobile, "last_order");

                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(saveMessage));

                            if (saveMessage.Count() > 0 && saveMessage2.First().Id == "Y")
                            {
                                var saveMessage1 = saveMessage.First();
                                var paramArr = saveMessage1.Extra.Split("|");

                                var address = paramArr[0];
                                var orderId = paramArr[1];
                                var custMobile1 = paramArr[2];
                                var custName1 = paramArr[3];
                                var userid = paramArr[4];

                                var requestUrl = "https://graph.facebook.com/v17.0/" + spCredentialsObj1.phone_no_id + "/messages";
                                var sendGridToken = spCredentialsObj1.token;

                                var apiRequest2 = new SendInstantMessageAPIRequest
                                {
                                    messaging_product = "whatsapp",
                                    recipient_type = "individual",
                                    text = new SendInstantMessageAPIRequest.SendInstantMessageAPIText
                                    {
                                        body = "Please enter the last four digits of your car number.",
                                        preview_url = true,
                                    },
                                    to = custMobile,
                                    type = "text"
                                };

                                var payload = JsonConvert.SerializeObject(apiRequest2);
                                var utilFunction = new WhatsappUtils();

                                var apiResponse = utilFunction.sendMessage(requestUrl, sendGridToken, payload);

                                /*
                                GeneratePaymentIntentRequest payment = new GeneratePaymentIntentRequest
                                {
                                    custMobile = custMobile1,
                                    orderId = orderId,
                                    custName = custName1,
                                    userid = spCredentialsObj1.userid
                                };
                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK PAYMENT LINK REQUEST " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(payment));

                                // UtilFunction utilFunction2 = new UtilFunction();
                                string paymentApiResponse = utilFunction.PostMethod2(applicationBaseUrl + "/api/Order/generatePaymentIntent", "YW5sb29rQGdtYWlsLmNvbTpBbmxvb2tAMTIzNDU=", JsonConvert.SerializeObject(payment));
                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK PAYMENT LINK RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(paymentApiResponse));

                                var orderMessageCountSPRes = await _WhatsappServices.orderMessagesCountV1(spCredentialsObj1.phone_no_id, custMobile);
                                */
                            }
                            else
                            {
                                //  https://graph.facebook.com/v17.0/114303904624110/messages
                                var requestUrl2 = "https://graph.facebook.com/v17.0/" + spCredentialsObj1.phone_no_id + "/messages";
                                var sendGridToken2 = spCredentialsObj1.token;

                                var apiRequest22 = new SendInstantMessageAPIRequest
                                {
                                    messaging_product = "whatsapp",
                                    recipient_type = "individual",
                                    text = new SendInstantMessageAPIRequest.SendInstantMessageAPIText
                                    {
                                        body = "Hello! 👋\nThis order can’t be changed as the order preference has already been selected.",
                                        preview_url = true,
                                    },
                                    to = custMobile,
                                    type = "text"
                                };

                                var payload2 = JsonConvert.SerializeObject(apiRequest22);
                                var utilFunction2 = new WhatsappUtils();
                                var apiResponse2 = utilFunction2.sendMessage(requestUrl2, sendGridToken2, payload2);
                            }

                            /*
                            //  https://graph.facebook.com/v17.0/114303904624110/messages
                            var requestUrl2 = "https://graph.facebook.com/v17.0/" + spCredentialsObj1.phone_no_id + "/messages";
                            var sendGridToken2 = spCredentialsObj1.token;

                            var apiRequest22 = new SendInstantMessageAPIRequest
                            {
                                messaging_product = "whatsapp",
                                recipient_type = "individual",
                                text = new SendInstantMessageAPIRequest.SendInstantMessageAPIText
                                {
                                    body = "Thanks for your order! We've received it and it's being prepared with care. Your delicious meal will be on its way to you soon. Enjoy!",
                                    preview_url = true,
                                },
                                to = custMobile,
                                type = "text"
                            };

                            var payload2 = JsonConvert.SerializeObject(apiRequest22);
                            var utilFunction2 = new WhatsappUtils();
                            var apiResponse2 = utilFunction2.sendMessage(requestUrl2, sendGridToken2, payload2);

                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse2);
                            */

                        }
                        else
                        {

                            var spCredentialsObj1 = spCredentialsObj.First();

                            var spTemplateOrderConfigObj = await _WhatsappServices.getTemplateFromLibrary(spCredentialsObj1.userid, "order_config_types");

                            if (spTemplateOrderConfigObj.Count() > 0)
                            {

                                //  https://graph.facebook.com/v17.0/114303904624110/messages
                                var requestUrl = "https://graph.facebook.com/v17.0/" + spCredentialsObj1.phone_no_id + "/messages";
                                var sendGridToken = spCredentialsObj1.token;


                                var spTemplateOrderConfigObj1 = spTemplateOrderConfigObj.First();
                                var orderTypes = spTemplateOrderConfigObj1.message;

                                var utilFunction = new WhatsappUtils();

                                decimal subtotal = Convert.ToDecimal(spResObj1.total_order_price);
                                // decimal deliveryFee = 19.00M;
                                decimal taxes = 0.0M;

                                string orderSummary = // $"🧾 **Order Summary**:\n" +
                                                      // $"- 🛒 Subtotal: Rs.{subtotal:F2}\n" +
                                                      // $"- 💰 Taxes: Rs.{taxes:F2}\n" +
                                                      // $"- 🏷️ Other Fees: Rs.{otherFees:F2}\n" +
                                                      // "----------------------\n" +
                                                      // $"**💵 Total: Rs.{subtotal:F2}**\n" +
                                                      $"Please select your prefrence";

                                var payload = utilFunction.createTemplatePayLoads("order_type_options_2", new string[] { custMobile, orderTypes , orderSummary }); ;

                                var apiResponse = utilFunction.sendMessage(requestUrl, sendGridToken, payload);

                                var responseObj = JsonConvert.DeserializeObject<ExecuteTemplateApiResponse>(apiResponse);

                                var trackId = responseObj.messages[0].id;

                                await _WhatsappServices.attachOrderTrackingId(orderId2, trackId, "order_type");

                                var orderTypesArr = orderTypes.Split(" | ");
                                if (orderTypesArr.Length > 0)
                                {
                                    await _WhatsappServices.insertWhatsappConversationV3(spCredentialsObj1.phone_no_id, custMobile, "Please Select Your Prefrence", trackId, "1", "text", "");

                                    foreach (var option in orderTypesArr)
                                    {
                                        await _WhatsappServices.insertWhatsappConversationV3(spCredentialsObj1.phone_no_id, custMobile, option, "", "1", "button", "");

                                    }
                                }

                                var orderMessageCountSPRes = await _WhatsappServices.orderMessagesCountV1(spCredentialsObj1.phone_no_id, custMobile);
                                var orderMessageCountSPRes2 = await _WhatsappServices.orderMessagesCountV1(spCredentialsObj1.phone_no_id, custMobile);

                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " PLACE ORDER " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(orderMessageCountSPRes));

                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " META RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(responseObj));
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
        [Route("placeOrderV3")]
        public async Task<IActionResult> placeOrderV3(PlaceOrderRequest req)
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

                var spResObj = await _OrderServices.getPrintReceiptDataV3(req.orderId);

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.ToList();

                    var groupedList = spResObj1.GroupBy(m => m.orderid)
                 .Select(g => new GetCatalogOrdersSPResponse2
                 {
                     id = g.First().id,
                     customer_mobile = g.First().customer_mobile,
                     orderType = g.First().orderType,
                     daily_order_id = g.First().daily_order_id,
                     fk_catalog_id = g.First().fk_catalog_id,
                     customer_name = g.First().customer_name,
                     fk_user_id = g.First().fk_user_id,
                     latitude = g.First().latitude,
                     longitude = g.First().longitude,
                     order_date = g.First().order_date,
                     update = g.First().update,
                     vendor_response = g.First().vendor_response,
                     currency = g.First().currency,
                     orderid = g.First().orderid,
                     status = g.First().status,
                     time = g.First().time,
                     remark = g.First().remark,
                     address_json = g.First().address_json,
                     address_line = g.First().address_line,
                     totalOrderPrice = g.First().totalOrderPrice,
                     charges = g.First().charges,
                     gst = g.First().gst,
                     payment_status = g.First().payment_status,
                     pay_amount = g.First().pay_amount,
                     delivery_person_name = g.First().delivery_person_name,
                     delivery_person_number = g.First().delivery_person_number,
                     kitchen_note = g.First().kitchen_note,
                     delivery_fee = g.First().delivery_fee,
                     discount_amount = g.First().discount_amount,
                     discount_percentage = g.First().discount_percentage,
                     other_fee = g.First().other_fee,
                     table_no = g.First().table_no,
                     subtotal = g.First().subtotal,
                     items = g.Select(m => new GetCatalogOrdersSPResponseItem
                     {
                         id = m.id,
                         item_price = m.item_price,
                         product_id = m.product_id,
                         quantity = m.quantity,
                         total_price = m.total_price,
                         item_id = m.item_id,
                         item_name = m.item_name

                     }).ToList()
                 }).ToList();

                    var item = groupedList[0];

                    var items = item.items.Select(it => new ReviewOrderMetaFlowItem
                    {
                        retailer_id = req.orderId,
                        name = it.item_name,
                        amount = new ReviewOrderMetaFlowAmount
                        {
                            value = it.item_price,
                            offset = 100
                        },
                        sale_amount = new ReviewOrderMetaFlowSaleAmount
                        {
                            value = it.item_price,
                            offset = 100
                        },
                        quantity = it.quantity
                    }).ToList();


                    ReviewOrderMetaFlow apiRequest = new ReviewOrderMetaFlow
                    {
                        messaging_product = "whatsapp",
                        recipient_type = "individual",
                        to = req.custMobile,
                        type = "interactive",
                        interactive = new ReviewOrderMetaFlowInteractive
                        {
                            type = "order_details",
                            header = new ReviewOrderMetaFlowHeader
                            {
                                type = "image",
                                image = new ReviewOrderMetaFlowImage
                                {
                                    link = "https://upload.wikimedia.org/wikipedia/commons/thumb/3/3b/Home_made_sour_dough_bread.jpg/640px-Home_made_sour_dough_bread.jpg"
                                }
                            },
                            body = new ReviewOrderMetaFlowBody
                            {
                                text = "Thank you for your order! 🎊 We’re excited to let you know that your order has been confirmed and is now being processed."
                            },
                            action = new ReviewOrderMetaFlowAction
                            {
                                name = "review_and_pay",
                                parameters = new ReviewOrderMetaFlowParameters
                                {
                                    reference_id = req.orderId,
                                    type = "digital-goods",
                                    payment_type = "upi",
                                    payment_settings = new List<ReviewOrderMetaFlowPaymentSetting>
                                    {
                                        new ReviewOrderMetaFlowPaymentSetting
                                        {
                                            type = "payment_link",
                                            payment_link = new ReviewOrderMetaFlowPaymentLink
                                            {
                                                uri = "https://accounts.razorpay.com/auth"
                                            }
                                        }
                                    },
                                    currency = "INR",
                                    total_amount = new ReviewOrderMetaFlowTotalAmount
                                    {
                                        value = item.subtotal,
                                        offset = 100
                                    },
                                    order = new ReviewOrderMetaFlowOrder
                                    {
                                        status = "pending",
                                        items = items,
                                        subtotal = new ReviewOrderMetaFlowSubtotal
                                        {
                                            value = item.subtotal,
                                            offset = 100
                                        },
                                        tax = new ReviewOrderMetaFlowTax
                                        {
                                            value = "0",
                                            offset = 100,
                                            description = "other charges"
                                        },
                                        shipping = new ReviewOrderMetaFlowShipping
                                        {
                                            value = "0",
                                            offset = 100,
                                            description = "delivery charge"
                                        },
                                        discount = new ReviewOrderMetaFlowDiscount
                                        {
                                            value = 0,
                                            offset = 100,
                                            description = "coupons",
                                            discount_program_name = "optional_text"
                                        }
                                    }
                                }
                            }
                        }
                    };


                    var spCredentialsObj = await _OrderServices.getWhatsappCredentials(req.userid, "");

                    if (spCredentialsObj.Count() > 0)
                    {
                        var spCredentialsObj1 = spCredentialsObj.First();
                        var requestUrl = "https://graph.facebook.com/v17.0/" + spCredentialsObj1.phone_no_id + "/messages";
                        var sendGridToken = spCredentialsObj1.token;
                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " META API REQUEST " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(apiRequest));

                        var utilFunction = new WhatsappUtils();
                        var payload = JsonConvert.SerializeObject(apiRequest);

                        var apiResponse = utilFunction.sendMessage(requestUrl, sendGridToken, payload);

                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " META API RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse);


                        var responseObj = JsonConvert.DeserializeObject<ExecuteTemplateApiResponse>(apiResponse);

                        var trackId = responseObj.messages[0].id;
                    }

                    response.ResponseCode = "00";
                    response.ResponseMessage = "Order Details Fetched Successfully";
                    response.Response = groupedList;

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
        [Route("placeOrderV2")]
        public async Task<IActionResult> placeOrderV2(PlaceOrderRequest req)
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
                if (req.orderId == null)
                {
                    var custMobile2 = "";
                    var orderGenerate = await _WhatsappServices.generateOrder(req.userid, custMobile2);
                    if (orderGenerate.Count() > 0)
                    {
                        req.orderId = orderGenerate.First().Extra;

                        var order = req.items;
                        var custMobile = req.custMobile;
                        var custName = req.custName;
                        var catalogId = "";
                        var orders = order;
                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY ORDER ITEMS " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(orders));
                        var orderId2 = req.orderId;
                        // var trackId = responseObj.messages[0].id;
                        var insertObjs = new List<InsertCatelogOrderSPResponse>();
                        int itemCount = 0;
                        decimal orderPrice = 0;
                        foreach (var item in orders)
                        {
                            response.ResponseCode = "00";
                            response.ResponseCode = "Catalog Inserted";
                            var insertObj = await _OrderServices.insertCatelogOrder(req.userid, item.productId, item.productName, Convert.ToString(item.quantity), Convert.ToString(item.itemPrice), req.currency, custMobile, custName, JsonConvert.SerializeObject(req), orderId2, "", "");
                            insertObjs.Add(insertObj.First());
                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY ORDER SINGLE ITEM " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(item));
                            itemCount += 1;
                            orderPrice += (Convert.ToDecimal(item.quantity) * Convert.ToDecimal(item.itemPrice));
                        }
                        /*
                        var replyTo = "";
                        if (changesValue.messages[0].context != null)
                        {
                            replyTo = changesValue.messages[0].context.id;
                        }
                        string messageText = itemCount + " items \n"
                             + $"Rs. {orderPrice:F2}"
                            + " (estimated total)";
                        await _WhatsappServices.insertWhatsappConversationV3(phoneNumberId, custMobile, messageText, changesValue.messages[0].id, "2", "catelogue_order", replyTo);
                        */


                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY ORDER SINGLE ITEM " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(insertObjs));

                        var spResObj = await _OrderServices.getPrintReceiptDataV3(req.orderId);

                        if (spResObj.Count() > 0)
                        {
                            var spResObj1 = spResObj.ToList();

                            var groupedList = spResObj1.GroupBy(m => m.orderid)
                         .Select(g => new GetCatalogOrdersSPResponse2
                         {
                             id = g.First().id,
                             customer_mobile = g.First().customer_mobile,
                             orderType = g.First().orderType,
                             daily_order_id = g.First().daily_order_id,
                             fk_catalog_id = g.First().fk_catalog_id,
                             customer_name = g.First().customer_name,
                             fk_user_id = g.First().fk_user_id,
                             latitude = g.First().latitude,
                             longitude = g.First().longitude,
                             order_date = g.First().order_date,
                             update = g.First().update,
                             vendor_response = g.First().vendor_response,
                             currency = g.First().currency,
                             orderid = g.First().orderid,
                             status = g.First().status,
                             time = g.First().time,
                             remark = g.First().remark,
                             address_json = g.First().address_json,
                             address_line = g.First().address_line,
                             totalOrderPrice = g.First().subtotal,
                             charges = g.First().charges,
                             gst = g.First().gst,
                             payment_status = g.First().payment_status,
                             pay_amount = g.First().pay_amount,
                             delivery_person_name = g.First().delivery_person_name,
                             delivery_person_number = g.First().delivery_person_number,
                             kitchen_note = g.First().kitchen_note,
                             delivery_fee = g.First().delivery_fee,
                             discount_amount = g.First().discount_amount,
                             discount_percentage = g.First().discount_percentage,
                             other_fee = g.First().other_fee,
                             table_no = g.First().table_no,
                             subtotal = g.First().totalOrderPrice,
                             items = g.Select(m => new GetCatalogOrdersSPResponseItem
                             {
                                 id = m.id,
                                 item_price = m.item_price,
                                 product_id = m.product_id,
                                 quantity = m.quantity,
                                 total_price = m.total_price,
                                 item_id = m.item_id,
                                 item_name = m.item_name

                             }).ToList()
                         }).ToList();

                            var item = groupedList[0];

                            var items = item.items.Select(it => new ReviewOrderMetaFlowItem
                            {
                                retailer_id = req.orderId,
                                name = it.item_name,
                                amount = new ReviewOrderMetaFlowAmount
                                {
                                    value = it.item_price,
                                    offset = 100
                                },
                                sale_amount = new ReviewOrderMetaFlowSaleAmount
                                {
                                    value = it.item_price,
                                    offset = 100
                                },
                                quantity = it.quantity
                            }).ToList();


                            ReviewOrderMetaFlow apiRequest = new ReviewOrderMetaFlow
                            {
                                messaging_product = "whatsapp",
                                recipient_type = "individual",
                                to = req.custMobile,
                                type = "interactive",
                                interactive = new ReviewOrderMetaFlowInteractive
                                {
                                    type = "order_details",
                                    header = new ReviewOrderMetaFlowHeader
                                    {
                                        type = "image",
                                        image = new ReviewOrderMetaFlowImage
                                        {
                                            link = "https://upload.wikimedia.org/wikipedia/commons/thumb/3/3b/Home_made_sour_dough_bread.jpg/640px-Home_made_sour_dough_bread.jpg"
                                        }
                                    },
                                    body = new ReviewOrderMetaFlowBody
                                    {
                                        text = "Thank you for your order! 🎊 We’re excited to let you know that your order has been confirmed and is now being processed."
                                    },
                                    action = new ReviewOrderMetaFlowAction
                                    {
                                        name = "review_and_pay",
                                        parameters = new ReviewOrderMetaFlowParameters
                                        {
                                            reference_id = req.orderId,
                                            type = "digital-goods",
                                            payment_type = "upi",
                                            payment_settings = new List<ReviewOrderMetaFlowPaymentSetting>
                                    {
                                        new ReviewOrderMetaFlowPaymentSetting
                                        {
                                            type = "payment_link",
                                            payment_link = new ReviewOrderMetaFlowPaymentLink
                                            {
                                                uri = "https://accounts.razorpay.com/auth"
                                            }
                                        }
                                    },
                                            currency = "INR",
                                            total_amount = new ReviewOrderMetaFlowTotalAmount
                                            {
                                                value = item.subtotal,
                                                offset = 100
                                            },
                                            order = new ReviewOrderMetaFlowOrder
                                            {
                                                status = "pending",
                                                items = items,
                                                subtotal = new ReviewOrderMetaFlowSubtotal
                                                {
                                                    value = item.subtotal,
                                                    offset = 100
                                                },
                                                tax = new ReviewOrderMetaFlowTax
                                                {
                                                    value = "0",
                                                    offset = 100,
                                                    description = "other charges"
                                                },
                                                shipping = new ReviewOrderMetaFlowShipping
                                                {
                                                    value = "0",
                                                    offset = 100,
                                                    description = "delivery charge"
                                                },
                                                discount = new ReviewOrderMetaFlowDiscount
                                                {
                                                    value = 0,
                                                    offset = 100,
                                                    description = "coupons",
                                                    discount_program_name = "optional_text"
                                                }
                                            }
                                        }
                                    }
                                }
                            };


                            var spCredentialsObj = await _OrderServices.getWhatsappCredentials(req.userid, "");

                            if (spCredentialsObj.Count() > 0)
                            {
                                var spCredentialsObj1 = spCredentialsObj.First();
                                var requestUrl = "https://graph.facebook.com/v17.0/" + spCredentialsObj1.phone_no_id + "/messages";
                                var sendGridToken = spCredentialsObj1.token;
                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " META API REQUEST " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(apiRequest));

                                var utilFunction = new WhatsappUtils();
                                var payload = JsonConvert.SerializeObject(apiRequest);

                                var apiResponse = utilFunction.sendMessage(requestUrl, sendGridToken, payload);

                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " META API RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse);


                                var responseObj = JsonConvert.DeserializeObject<ExecuteTemplateApiResponse>(apiResponse);

                                var trackId = responseObj.messages[0].id;
                            }

                            response.ResponseCode = "00";
                            response.ResponseMessage = "Order Details Fetched Successfully";
                            response.Response = groupedList;

                        }
                    }
                }
                else
                {
                    var order = req.items;
                    var custMobile = req.custMobile;
                    var custName = req.custName;
                    var catalogId = "";
                    var orders = order;
                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY ORDER ITEMS " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(orders));
                    var orderId2 = req.orderId;
                    // var trackId = responseObj.messages[0].id;
                    var insertObjs = new List<InsertCatelogOrderSPResponse>();
                    int itemCount = 0;
                    decimal orderPrice = 0;
                    foreach (var item in orders)
                    {
                        response.ResponseCode = "00";
                        response.ResponseCode = "Catalog Inserted";
                        var insertObj = await _OrderServices.insertCatelogOrder(req.userid, item.productId, item.productName, Convert.ToString(item.quantity), Convert.ToString(item.itemPrice), req.currency, custMobile, custName, JsonConvert.SerializeObject(req), orderId2, "", "");
                        insertObjs.Add(insertObj.First());
                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY ORDER SINGLE ITEM " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(item));
                        itemCount += 1;
                        orderPrice += (Convert.ToDecimal(item.quantity) * Convert.ToDecimal(item.itemPrice));
                    }
                    /*
                    var replyTo = "";
                    if (changesValue.messages[0].context != null)
                    {
                        replyTo = changesValue.messages[0].context.id;
                    }
                    string messageText = itemCount + " items \n"
                         + $"Rs. {orderPrice:F2}"
                        + " (estimated total)";
                    await _WhatsappServices.insertWhatsappConversationV3(phoneNumberId, custMobile, messageText, changesValue.messages[0].id, "2", "catelogue_order", replyTo);
                    */


                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY ORDER SINGLE ITEM " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(insertObjs));

                    var spResObj = await _OrderServices.getPrintReceiptDataV3(req.orderId);

                    if (spResObj.Count() > 0)
                    {
                        var spResObj1 = spResObj.ToList();

                        var groupedList = spResObj1.GroupBy(m => m.orderid)
                     .Select(g => new GetCatalogOrdersSPResponse2
                     {
                         id = g.First().id,
                         customer_mobile = g.First().customer_mobile,
                         orderType = g.First().orderType,
                         daily_order_id = g.First().daily_order_id,
                         fk_catalog_id = g.First().fk_catalog_id,
                         customer_name = g.First().customer_name,
                         fk_user_id = g.First().fk_user_id,
                         latitude = g.First().latitude,
                         longitude = g.First().longitude,
                         order_date = g.First().order_date,
                         update = g.First().update,
                         vendor_response = g.First().vendor_response,
                         currency = g.First().currency,
                         orderid = g.First().orderid,
                         status = g.First().status,
                         time = g.First().time,
                         remark = g.First().remark,
                         address_json = g.First().address_json,
                         address_line = g.First().address_line,
                         totalOrderPrice = g.First().subtotal,
                         charges = g.First().charges,
                         gst = g.First().gst,
                         payment_status = g.First().payment_status,
                         pay_amount = g.First().pay_amount,
                         delivery_person_name = g.First().delivery_person_name,
                         delivery_person_number = g.First().delivery_person_number,
                         kitchen_note = g.First().kitchen_note,
                         delivery_fee = g.First().delivery_fee,
                         discount_amount = g.First().discount_amount,
                         discount_percentage = g.First().discount_percentage,
                         other_fee = g.First().other_fee,
                         table_no = g.First().table_no,
                         subtotal = g.First().totalOrderPrice,
                         items = g.Select(m => new GetCatalogOrdersSPResponseItem
                         {
                             id = m.id,
                             item_price = m.item_price,
                             product_id = m.product_id,
                             quantity = m.quantity,
                             total_price = m.total_price,
                             item_id = m.item_id,
                             item_name = m.item_name

                         }).ToList()
                     }).ToList();

                        var item = groupedList[0];

                        var items = item.items.Select(it => new ReviewOrderMetaFlowItem
                        {
                            retailer_id = req.orderId,
                            name = it.item_name,
                            amount = new ReviewOrderMetaFlowAmount
                            {
                                value = it.item_price,
                                offset = 100
                            },
                            sale_amount = new ReviewOrderMetaFlowSaleAmount
                            {
                                value = it.item_price,
                                offset = 100
                            },
                            quantity = it.quantity
                        }).ToList();


                        ReviewOrderMetaFlow apiRequest = new ReviewOrderMetaFlow
                        {
                            messaging_product = "whatsapp",
                            recipient_type = "individual",
                            to = req.custMobile,
                            type = "interactive",
                            interactive = new ReviewOrderMetaFlowInteractive
                            {
                                type = "order_details",
                                header = new ReviewOrderMetaFlowHeader
                                {
                                    type = "image",
                                    image = new ReviewOrderMetaFlowImage
                                    {
                                        link = "https://upload.wikimedia.org/wikipedia/commons/thumb/3/3b/Home_made_sour_dough_bread.jpg/640px-Home_made_sour_dough_bread.jpg"
                                    }
                                },
                                body = new ReviewOrderMetaFlowBody
                                {
                                    text = "Thank you for your order! 🎊 We’re excited to let you know that your order has been confirmed and is now being processed."
                                },
                                action = new ReviewOrderMetaFlowAction
                                {
                                    name = "review_and_pay",
                                    parameters = new ReviewOrderMetaFlowParameters
                                    {
                                        reference_id = req.orderId,
                                        type = "digital-goods",
                                        payment_type = "upi",
                                        payment_settings = new List<ReviewOrderMetaFlowPaymentSetting>
                                    {
                                        new ReviewOrderMetaFlowPaymentSetting
                                        {
                                            type = "payment_link",
                                            payment_link = new ReviewOrderMetaFlowPaymentLink
                                            {
                                                uri = "https://accounts.razorpay.com/auth"
                                            }
                                        }
                                    },
                                        currency = "INR",
                                        total_amount = new ReviewOrderMetaFlowTotalAmount
                                        {
                                            value = item.subtotal,
                                            offset = 100
                                        },
                                        order = new ReviewOrderMetaFlowOrder
                                        {
                                            status = "pending",
                                            items = items,
                                            subtotal = new ReviewOrderMetaFlowSubtotal
                                            {
                                                value = item.subtotal,
                                                offset = 100
                                            },
                                            tax = new ReviewOrderMetaFlowTax
                                            {
                                                value = "0",
                                                offset = 100,
                                                description = "other charges"
                                            },
                                            shipping = new ReviewOrderMetaFlowShipping
                                            {
                                                value = "0",
                                                offset = 100,
                                                description = "delivery charge"
                                            },
                                            discount = new ReviewOrderMetaFlowDiscount
                                            {
                                                value = 0,
                                                offset = 100,
                                                description = "coupons",
                                                discount_program_name = "optional_text"
                                            }
                                        }
                                    }
                                }
                            }
                        };


                        var spCredentialsObj = await _OrderServices.getWhatsappCredentials(req.userid, "");

                        if (spCredentialsObj.Count() > 0)
                        {
                            var spCredentialsObj1 = spCredentialsObj.First();
                            var requestUrl = "https://graph.facebook.com/v17.0/" + spCredentialsObj1.phone_no_id + "/messages";
                            var sendGridToken = spCredentialsObj1.token;
                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " META API REQUEST " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(apiRequest));

                            var utilFunction = new WhatsappUtils();
                            var payload = JsonConvert.SerializeObject(apiRequest);

                            var apiResponse = utilFunction.sendMessage(requestUrl, sendGridToken, payload);

                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " META API RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse);


                            var responseObj = JsonConvert.DeserializeObject<ExecuteTemplateApiResponse>(apiResponse);

                            var trackId = responseObj.messages[0].id;
                        }

                        response.ResponseCode = "00";
                        response.ResponseMessage = "Order Details Fetched Successfully";
                        response.Response = groupedList;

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
        [Route("placeOrderV1")]
        public async Task<IActionResult> placeOrderV1(PlaceOrderRequest req)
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

                var order = req.items;
                var custMobile = req.custMobile;
                var custName = req.custName;
                var catalogId = "";
                var orders = order;
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY ORDER ITEMS " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(orders));
                var orderId2 = req.orderId;
                // var trackId = responseObj.messages[0].id;
                var insertObjs = new List<InsertCatelogOrderSPResponse>();
                int itemCount = 0;
                decimal orderPrice = 0;
                foreach (var item in orders)
                {
                    response.ResponseCode = "00";
                    response.ResponseCode = "Catalog Inserted";
                    var insertObj = await _OrderServices.insertCatelogOrder(req.userid, item.productId, item.productName, Convert.ToString(item.quantity), Convert.ToString(item.itemPrice), req.currency, custMobile, custName, JsonConvert.SerializeObject(req), orderId2, "", "");
                    insertObjs.Add(insertObj.First());
                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY ORDER SINGLE ITEM " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(item));
                    itemCount += 1;
                    orderPrice += (Convert.ToDecimal(item.quantity) * Convert.ToDecimal(item.itemPrice));
                }
                /*
                var replyTo = "";
                if (changesValue.messages[0].context != null)
                {
                    replyTo = changesValue.messages[0].context.id;
                }
                string messageText = itemCount + " items \n"
                     + $"Rs. {orderPrice:F2}"
                    + " (estimated total)";
                await _WhatsappServices.insertWhatsappConversationV3(phoneNumberId, custMobile, messageText, changesValue.messages[0].id, "2", "catelogue_order", replyTo);
                */


                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY ORDER SINGLE ITEM " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(insertObjs));

                if (insertObjs.Count() > 0 && insertObjs.First().Extra.Contains("|"))
                {
                    var spResParams = insertObjs.First().Extra.Split("|");
                    var orderType = spResParams[0];
                    var customerName = spResParams[2];

                    var spCredentialsObj = await _OrderServices.getWhatsappCredentials(req.userid, "");

                    if (spCredentialsObj.Count() > 0)
                    {
                        if (orderType == "dinning")
                        {

                            var spCredentialsObj1 = spCredentialsObj.First();
                            var requestUrl = "https://graph.facebook.com/v17.0/" + spCredentialsObj1.phone_no_id + "/messages";
                            var sendGridToken = spCredentialsObj1.token;

                            var utilFunction = new WhatsappUtils();
                            // var message = "Thank you for your order! We’re preparing your meal and will be with you shortly!";
                            string message = string.Format("Thank you for your order, {0}! Our team is preparing your meal, and it will be served shortly. We hope you enjoy your dining experience!", customerName);
                            var payload = utilFunction.createTemplatePayLoads("dinning_order_accepted", new string[] { custMobile, message });

                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY ORDER SINGLE ITEM " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + payload);

                            var apiResponse = utilFunction.sendMessage(requestUrl, sendGridToken, payload);

                            var responseObj = JsonConvert.DeserializeObject<ExecuteTemplateApiResponse>(apiResponse);

                            var trackId = responseObj.messages[0].id;
                        }
                        else
                        {

                            var spCredentialsObj1 = spCredentialsObj.First();

                            var spTemplateOrderConfigObj = await _WhatsappServices.getTemplateFromLibrary(spCredentialsObj1.userid, "order_config_types");

                            if (spTemplateOrderConfigObj.Count() > 0)
                            {

                                //  https://graph.facebook.com/v17.0/114303904624110/messages
                                var requestUrl = "https://graph.facebook.com/v17.0/" + spCredentialsObj1.phone_no_id + "/messages";
                                var sendGridToken = spCredentialsObj1.token;


                                var spTemplateOrderConfigObj1 = spTemplateOrderConfigObj.First();
                                var orderTypes = spTemplateOrderConfigObj1.message;

                                var utilFunction = new WhatsappUtils();

                                var payload = utilFunction.createTemplatePayLoads("order_type_options", new string[] { custMobile, orderTypes }); ;

                                var apiResponse = utilFunction.sendMessage(requestUrl, sendGridToken, payload);

                                var responseObj = JsonConvert.DeserializeObject<ExecuteTemplateApiResponse>(apiResponse);

                                var trackId = responseObj.messages[0].id;

                                await _WhatsappServices.attachOrderTrackingId(orderId2, trackId, "order_type");

                                var orderTypesArr = orderTypes.Split(" | ");
                                if (orderTypesArr.Length > 0)
                                {
                                    await _WhatsappServices.insertWhatsappConversationV3(spCredentialsObj1.phone_no_id, custMobile, "Please Select Your Prefrence", trackId, "1", "text", "");

                                    foreach (var option in orderTypesArr)
                                    {
                                        await _WhatsappServices.insertWhatsappConversationV3(spCredentialsObj1.phone_no_id, custMobile, option, "", "1", "button", "");

                                    }
                                }

                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " META RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(responseObj));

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
        [Route("v1.0/getOrderDetails")]
        public async Task<IActionResult> getOrderDetailsV1(GetOrderDetailsRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Orders Not Found", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {
                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _OrderServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " DELIVERY ASSIGNMENT REQUEST " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));


                var spResObj = await _OrderServices.getOrderDetailsV1(req.orderid,req.purpose);

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.ToList();

                    OrderDetailsSPResponse orderList = new OrderDetailsSPResponse();

                    var orders = orderList.toOrderResponseList(spResObj1);

                    response.ResponseCode = "00";
                    response.ResponseMessage = "Orders Fetched Successfully";
                    response.Response = orders.First();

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
        [Route("assignDeliveryPerson")]
        public async Task<IActionResult> assignDeliveryPerson(AssignDeliveryPersonRequest req)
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

                 var spResObj = await _OrderServices.assignDeliveryPerson(req.userid, req.orderid , req.deliveryPersonId);

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.First();
                    if(spResObj1.Id == "Y")
                    {
                        response.ResponseCode = "00";

                        var resParam = spResObj1.Extra.Split("|");

                        var deliveryPersonMobileNumber = resParam[0];
                        var deliveryPersonMobileName = resParam[1];
                        var customerMobile = resParam[2];
                        var orderId = resParam[3];

                        var spCredentialsResObj = await _OrderServices.getWhatsappCredentials(req.userid,"");

                        if (spResObj.Count() > 0)
                        {
                            var spCredentialsObj1 = spCredentialsResObj.First();

                            if (spCredentialsObj1.Id == "Y")
                            {

                                var requestUrl = "https://graph.facebook.com/v17.0/" + spCredentialsObj1.phone_no_id + "/messages";
                                var sendGridToken = spCredentialsObj1.token;
                                var utilFunction = new WhatsappUtils();
                                string message2 = "Order has been assigned to you please confirm delivery status";
                                string message = "Your order has been assigned to " + deliveryPersonMobileName + " Your order has been delivered shortly";
                                var payload = utilFunction.createTemplatePayLoads("order_tracking_options", new string[] { deliveryPersonMobileNumber, message2 });
                                var payload2 = utilFunction.createTemplatePayLoads("message_shoot", new string[] { customerMobile , message });


                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "DELIVERY TRACKNG REQUEST " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + payload);


                                var apiResponse = utilFunction.sendMessage(requestUrl, sendGridToken, payload);

                                utilFunction.sendMessage(requestUrl, sendGridToken, payload2);

                                var responseObj = JsonConvert.DeserializeObject<ExecuteTemplateApiResponse>(apiResponse);

                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "DELIVERY TRACKNG RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(responseObj));

                                if (responseObj.messages != null && responseObj.messages.Count() > 0)
                                {
                                    var saveMessage = await _OrderServices.updateOrderTrackId(orderId, responseObj.messages[0].id, "");

                                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "DELIVERY TRACKNG DB SAVE RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(saveMessage));

                                }

                            }
                        }

                         
                    }
                    response.ResponseMessage = spResObj1.Message;
                    response.Response = spResObj1;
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
        [Route("deleteDeliveryPerson")]
        public async Task<IActionResult> deleteDeliveryPerson(DeleteDeliveryPersonRequest req)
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

                var spResObj = await _OrderServices.deleteDeliveryPerson(req.deliveryPersonId);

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

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " EXCEPTION DELIVERY ASSIGNMENT " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok(response);
        }

        [HttpPost]
        [Route("getReceiptData")]
        public async Task<IActionResult> getReceiptData(GetReceiptDataRequest req)
        {
            GetReceiptDataResponse2 response = new GetReceiptDataResponse2 { ResponseCode = "01", ResponseMessage = "Orders Not Found", Response = null , PaymentMethods = new List<GetPosPaymentMethodsSPResponse>() };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {
                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " getCatalogOrders " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                var userName = User.Identity?.Name;

                var spResObj = await _OrderServices.getReceiptData(req.userid);

                var spResObj2 = await _OrderServices.getPosPaymentMethodsV1(req.userid);

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.ToList();
                    var paymentMethods = spResObj2.ToList();

                    response.ResponseCode = "00";
                    response.ResponseMessage = "Orders Fetched Successfully";
                    response.Response = spResObj1;
                    response.PaymentMethods = paymentMethods;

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
        [Route("getReceiptPrintData")]
        public async Task<IActionResult> getReceiptPrintData(GetPrintReceiptDataRequest req)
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

                var spResObj = await _OrderServices.getPrintReceiptData(req.orderid);

                if (spResObj.Count() > 0)
                {
                    var spResObjList = spResObj.ToList();
                    var spResObj1 = spResObj.First();

                    string receiptData = "";
                    receiptData += spResObj1.receipt_restaurant_name + "\n";
                    receiptData += spResObj1.receipt_address + "\n";
                    receiptData += "PH: "+spResObj1.receipt_phone + "\n";
                    receiptData += "GST NO: "+spResObj1.receipt_gst + "\n\n";
                    receiptData += "**INVOICE**" + "\n\n";
                    receiptData += "Bill No: " + spResObj1.orderid + "\n";
                    receiptData += "Order No: " + spResObj1.daily_order_id + "\n";
                    receiptData += "Customer Name: " + spResObj1.customer_name + "\n";
                    receiptData += "Customer Mobile: " + spResObj1.customer_mobile + "\n";
                    receiptData += "Payment Status: " + "PAID" + "\n";
                    receiptData += "Printed: " + spResObj1.printed_on + "\n";
                    receiptData += "Delivery Address: " + spResObj1.address_line + "\n\n";
                    receiptData +=  spResObj1.itemHeaderRow + "\n";
                    // receiptData += "ITEM            QTY   PRICE " + "\n";
                    foreach (var item in spResObjList)
                    {
                        /*
                        var itemName = item.product_id;
                        if (itemName.Length > 13)
                        {
                            itemName = item.product_id.Substring(0, 13);
                        }
                        var quantity = item.quantity;
                        var price = item.item_price;
                        receiptData += itemName + " " + quantity +" "+ price + "\n";
                        */
                        receiptData += item.itemRow + "\n";
                    }


                    receiptData += "\nTotal: Rs. " + spResObj1.total_order_price + "\n";
                    receiptData += "Net Amount: Rs." + spResObj1.total_order_price + "\n";
                    receiptData += "Paid Amount: Rs." + spResObj1.total_order_price + "\n";
                    receiptData += "Due Amount: Rs." + "0.00" + "\n";
                    receiptData += "Charge Due: Rs." + "0.00" + "\n";
                    receiptData += "Thank you for order!\n\n\n";

                    var receiptData2 = spResObj1.itemKitchenHeaderRow + "\n";

                    foreach (var item in spResObjList)
                    {
                        /*
                        var itemName = item.product_id;
                        if (itemName.Length > 13)
                        {
                            itemName = item.product_id.Substring(0, 13);
                        }
                        var quantity = item.quantity;
                        var price = item.item_price;
                        receiptData2 += itemName + " " + quantity + " " + price + "\n";
                        */

                        receiptData2 +=  item.itemKitchenRow + "\n";
                    }
                    receiptData2 += "\n\n\n";

                    response.ResponseCode = "00";
                    response.ResponseMessage = "Orders Fetched Successfully";
                    response.Response = new GetPrintReceiptDataResponse
                    { 
                    receipt= receiptData,
                    kitchen_receipt = receiptData2
                    };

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
        [Route("getReceiptPrintDataV2")]
        public async Task<IActionResult> getReceiptPrintDataV2(GetPrintReceiptDataRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Order Not Found", Response = new List<GetCatalogOrdersSPResponse2>
            {
                new GetCatalogOrdersSPResponse2
                {
                    orderid = req.orderid,
                    items   = new List<GetCatalogOrdersSPResponseItem>()
                }
            }
            };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {
                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " getReceiptPrintDataV2  " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                var userName = User.Identity?.Name;

                var spResObj = await _OrderServices.getPrintReceiptDataV2(req.orderid);

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.ToList();

                    var groupedList = spResObj1.GroupBy(m => m.orderid)
                     .Select(g => new GetCatalogOrdersSPResponse2
                     {
                         id = g.First().id,
                         customer_mobile = g.First().customer_mobile,
                         orderType = g.First().orderType,
                         daily_order_id = g.First().daily_order_id,
                         fk_catalog_id = g.First().fk_catalog_id,
                         customer_name = g.First().customer_name,
                         fk_user_id = g.First().fk_user_id,
                         latitude = g.First().latitude,
                         longitude = g.First().longitude,
                         order_date = g.First().order_date,
                         update = g.First().update,
                         vendor_response = g.First().vendor_response,
                         currency = g.First().currency,
                         orderid = g.First().orderid,
                         status = g.First().status,
                         time = g.First().time,
                         remark = g.First().remark,
                         address_json = g.First().address_json,
                         address_line = g.First().address_line,
                         totalOrderPrice = g.First().subtotal,
                         charges = g.First().charges,
                         gst = g.First().gst,
                         payment_status = g.First().payment_status,
                         pay_amount = g.First().pay_amount,
                         delivery_person_name = g.First().delivery_person_name,
                         delivery_person_number = g.First().delivery_person_number,
                         kitchen_note = g.First().kitchen_note,
                         delivery_fee = g.First().delivery_fee,
                         discount_amount = g.First().discount_amount,
                         discount_percentage = g.First().discount_percentage,
                         other_fee = g.First().other_fee,
                         table_no = g.First().table_no,
                         subtotal = g.First().totalOrderPrice,
                         payment_mode = "",
                         items = g.Select(m => new GetCatalogOrdersSPResponseItem
                         {
                             id = m.id,
                             item_price = m.item_price,
                             product_id = m.product_id,
                             quantity = m.quantity,
                             total_price = m.total_price,
                             item_id = m.item_id,
                             item_name = m.item_name,
                             currency = "INR",
                             size_id = m.size_id,
                             itemImage = m.item_image,
                             actualName = m.actual_name,
                             sizeWords = m.size_words


                         }).ToList()
                     }).ToList();

                    response.ResponseCode = "00";
                    response.ResponseMessage = "Order Details Fetched Successfully";
                    response.Response = groupedList;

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
        [Route("v1.0/getCartDetails")]
        public async Task<IActionResult> getCartDetailsV1(GetPrintReceiptDataRequest req)
        {
            SendEmailResponse response = new SendEmailResponse
            {
                ResponseCode = "01",
                ResponseMessage = "Order Not Found",
                Response = new List<GetCatalogOrdersSPResponse2>
            {
                new GetCatalogOrdersSPResponse2
                {
                    orderid = req.orderid,
                    items   = new List<GetCatalogOrdersSPResponseItem>()
                }
            }
            };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {
                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " getCartDetails  " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                var userName = User.Identity?.Name;

                var spOrderLinkStatusObj = await _OrderServices.getOrderLinkStatusV1(req.orderid);

                if (spOrderLinkStatusObj.Count() > 0)
                {
                    var spOrderLinkStatusObj1 = spOrderLinkStatusObj.First();
                    if (spOrderLinkStatusObj1.Id == "Y")
                    {
                        var spResObj = await _OrderServices.getCartDetailsV1(req.orderid);

                        if (spResObj.Count() > 0)
                        {
                            var spResObj1 = spResObj.ToList();

                            var cartDetails = new GetCartDetailsSPResponse().toCartDetails(spResObj1);


                            response.ResponseCode = "00";
                            response.ResponseMessage = "Order Details Fetched Successfully";
                            response.Response = cartDetails;

                        }
                    }
                    else
                    {

                        var spResObj = await _OrderServices.getCartDetailsV1(req.orderid);

                        if (spResObj.Count() > 0)
                        {
                            var spResObj1 = spResObj.ToList();

                            var cartDetails = new GetCartDetailsSPResponse().toCartDetails(spResObj1);
                            response.Response = cartDetails;

                        }

                        response.ResponseCode = "03";
                        response.ResponseMessage = spOrderLinkStatusObj1.Message;

                    }
               
                }

       
                return Ok(response);
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " getCartDetails " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                response.ResponseMessage = ex.Message;

            }
            return Ok(response);
        }

        [HttpPost]
        [Route("editReceiptData")]
        public async Task<IActionResult> editReceiptData(EditReceiptDataRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Update Failed", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {
                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " editReceiptData " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                var userName = User.Identity?.Name;

                var spResObj = await _OrderServices.editReceiptData(req.userid,req.address,req.phone_no,req.gst, req.tagLine1,req.tagLine2,req.watermark1,req.watermark2);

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
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "EXCEPTION editReceiptData " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                response.ResponseMessage = ex.Message;

            }
            return Ok(response);
        }

        [HttpPost]
        [Route("getOrderAnalyticsData")]
        public async Task<IActionResult> getOrderAnalyticsData(GetOrderAnalyticsRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Update Failed", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {
                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " editReceiptData " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                var userName = User.Identity?.Name;

                var spResObj = await _OrderServices.getOrderAnalytics(req.userid, req.interval);
                var spResObj2 = await _OrderServices.getOrderAnalytics2(req.userid, req.interval);

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.First();
                    var spResObj3 = spResObj2.ToList();



                    response.ResponseCode = "00";
                    response.ResponseMessage = "SUCCESS";
                    response.Response = new GetOrderAnalyticsResponse
                    {
                        data1 = spResObj1,
                        data2 = spResObj3

                    };

                }
                return Ok(response);
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "EXCEPTION editReceiptData " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                response.ResponseMessage = ex.Message;

            }
            return Ok(response);
        }

        [HttpPost]
        [Route("getOrderSummaryData")]
        public async Task<IActionResult> getOrderSummaryData(GetOrderSummaryDataRequest req)
        {
            GetOrderSummaryDataResponse response = new GetOrderSummaryDataResponse { ResponseCode = "01", ResponseMessage = "Data Not Found", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {
                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " editReceiptData " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                var userName = User.Identity?.Name;

                var spResObj = await _OrderServices.getOrderSummaryReport(req.userid, req.fromDate,req.toDate);

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.ToList();
                    decimal amount = 0;
                    decimal totalCashCollectedAmount = 0, totalUPICollectedAmount = 0, totalCardCollectedAmount = 0, totalDeliveryCharges = 0, totalPlatformCharges = 0, totalMessageCharges = 0;
                    foreach(var e in spResObj1)
                    {
                        amount += Convert.ToDecimal(e.totalOrderPrice);
                        totalDeliveryCharges += Convert.ToDecimal(e.delivery_fee);
                        totalPlatformCharges += Convert.ToDecimal(e.charges);
                        totalPlatformCharges += Convert.ToDecimal(e.gst);

                        response.fromDate = e.fromDate;
                        response.toDate = e.toDate;

                        if(e.payment_mode=="cod" || e.payment_mode == "cash")
                        {
                            totalCashCollectedAmount += Convert.ToDecimal(e.totalOrderPrice);
                        }

                        if (e.payment_mode == "UPI" )
                        {
                            totalUPICollectedAmount += Convert.ToDecimal(e.totalOrderPrice);
                        }

                        if (e.payment_mode == "card")
                        {
                            totalCardCollectedAmount += Convert.ToDecimal(e.totalOrderPrice);
                        }

                    }
                    
                    response.ResponseCode = "00";
                    response.ResponseMessage = "SUCCESS";
                    response.fromDate = req.fromDate;
                    response.toDate = req.toDate;
                    response.totalSummaryAmount = Convert.ToString(amount);
                    response.Response = spResObj1;
                    response.Data2 = new GetOrderSummaryDataResponse2
                    {
                            fromDate = req.fromDate,
                            toDate = req.toDate,
                            totalSummaryAmount = Convert.ToString(amount),
                            totalCardCollectedAmount = Convert.ToString(totalCardCollectedAmount),
                            totalCashCollectedAmount = Convert.ToString(totalCashCollectedAmount),
                            totalDeliveryCharges = Convert.ToString(totalDeliveryCharges),
                            totalMessageCharges = Convert.ToString(totalMessageCharges),
                            totalPlatformCharges = Convert.ToString(totalPlatformCharges),
                            totalUPICollectedAmount = Convert.ToString(totalUPICollectedAmount)
                    };

                }
                return Ok(response);
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "EXCEPTION editReceiptData " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                response.ResponseMessage = ex.Message;

            }
            return Ok(response);
        }

        [HttpPost]
        [Route("v1.0/getOrderSummaryData")]
        public async Task<IActionResult> getOrderSummaryDataV1(GetOrderSummaryDataRequest req)
        {
            GetOrderSummaryData response = new GetOrderSummaryData { ResponseCode = "01", ResponseMessage = "Data Not Found", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {
                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " editReceiptData " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                var userName = User.Identity?.Name;

                var spResObj = await _OrderServices.getOrderSummaryReportV1(req.userid, req.fromDate, req.toDate);
                var spPosResObj = await _OrderServices.getPosOrderSummaryReportV1(req.userid, req.fromDate, req.toDate);

                decimal amount = 0;
                decimal totalCashCollectedAmount = 0, totalUPICollectedAmount = 0, totalCardCollectedAmount = 0, totalDeliveryCharges = 0, totalPlatformCharges = 0, totalMessageCharges = 0;
                long homeDeliveries = 0, takeways = 0, dinning = 0, carOrders = 0;
                decimal totalPaytmCollectedAmount = 0, totalGooglePayCollectedAmount = 0, totalPhonePeCollectedAmount = 0;


                var allOrders = new List<GetOrderSummaryDataV1SPResponse>();

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.ToList();

                    foreach (var e in spResObj1)
                    {
                        allOrders.Add(e);
                        amount += Convert.ToDecimal(e.totalOrderPrice);
                        totalDeliveryCharges += Convert.ToDecimal(e.delivery_fee);
                        totalPlatformCharges += Convert.ToDecimal(e.charges);
                        totalPlatformCharges += Convert.ToDecimal(e.gst);

                        if (e.payment_mode == "cod" || e.payment_mode == "cash")
                        {
                            totalCashCollectedAmount += Convert.ToDecimal(e.totalOrderPrice);
                        }

                        if (e.payment_mode == "UPI")
                        {
                            totalUPICollectedAmount += Convert.ToDecimal(e.totalOrderPrice);
                        }

                        if (e.payment_mode == "card")
                        {
                            totalCardCollectedAmount += Convert.ToDecimal(e.totalOrderPrice);
                        }

                        if(e.orderType== "home_delivery")
                        {
                            homeDeliveries += 1;
                        }

                        if (e.orderType == "takeaway")
                        {
                            takeways += 1;
                        }

                        if (e.orderType == "car_order")
                        {
                            carOrders += 1;
                        }

                        if (e.orderType == "dining" || e.orderType == "dinning")
                        {
                            dinning += 1;
                        }

                    }

                    response.ResponseCode = "00";
                    response.ResponseMessage = "SUCCESS";
                    response.fromDate = req.fromDate;
                    response.toDate = req.toDate;
                    response.totalSummaryAmount = Convert.ToString(amount);
                    response.Response = spResObj1;

                    response.whatsapp = new GetOrderSummaryDataResponseV1
                    {
                        fromDate = req.fromDate,
                        toDate = req.toDate,
                        totalSummaryAmount = Convert.ToString(amount),
                        totalCardCollectedAmount = Convert.ToString(totalCardCollectedAmount),
                        totalCashCollectedAmount = Convert.ToString(totalCashCollectedAmount),
                        totalDeliveryCharges = Convert.ToString(totalDeliveryCharges),
                        totalMessageCharges = Convert.ToString(totalMessageCharges),
                        totalPlatformCharges = Convert.ToString(totalPlatformCharges),
                        totalUPICollectedAmount = Convert.ToString(totalUPICollectedAmount),
                        carOrders = carOrders,
                        dinnings = dinning,
                        homeDeliveries = homeDeliveries,
                        takeways = takeways
                    };

                }

                if (spPosResObj.Count() > 0)
                {
                    var spResObj1 = spPosResObj.ToList();
                    decimal amountPos = 0;
                    decimal totalCashCollectedAmountPos = 0, totalUPICollectedAmountPos = 0, totalCardCollectedAmountPos = 0, totalDeliveryChargesPos = 0, totalPlatformChargesPos = 0, totalMessageChargesPos = 0;
                    decimal totalPaytmCollectedAmountPos = 0, totalGooglePayCollectedAmountPos = 0, totalPhonePeCollectedAmountPos =0;

                    long homeDeliveriesPos = 0, takewaysPos = 0, dinningPos = 0, carOrdersPos = 0;

                    foreach (var e in spResObj1)
                    {
                        allOrders.Add(e);
                        amount += Convert.ToDecimal(e.totalOrderPrice);
                        amountPos += Convert.ToDecimal(e.totalOrderPrice);
                        totalDeliveryCharges += Convert.ToDecimal(e.delivery_fee);
                        totalPlatformCharges += Convert.ToDecimal(e.charges);
                        totalPlatformCharges += Convert.ToDecimal(e.gst);

                        totalDeliveryChargesPos += Convert.ToDecimal(e.delivery_fee);
                        totalPlatformChargesPos += Convert.ToDecimal(e.charges);
                        totalPlatformChargesPos += Convert.ToDecimal(e.gst);

                        if (e.payment_mode == "cod" || e.payment_mode == "cash")
                        {
                            totalCashCollectedAmount += Convert.ToDecimal(e.totalOrderPrice);
                            totalCashCollectedAmountPos += Convert.ToDecimal(e.totalOrderPrice);
                        }else if (e.payment_mode == "UPI")
                        {
                            totalUPICollectedAmount += Convert.ToDecimal(e.totalOrderPrice);
                            totalUPICollectedAmountPos += Convert.ToDecimal(e.totalOrderPrice);
                        }else if (e.payment_mode == "card")
                        {
                            totalCardCollectedAmount += Convert.ToDecimal(e.totalOrderPrice);
                            totalCardCollectedAmountPos += Convert.ToDecimal(e.totalOrderPrice);
                        }
                        else if (e.payment_mode == "Google Pay")
                        {
                            totalCardCollectedAmount += Convert.ToDecimal(e.totalOrderPrice);
                            totalGooglePayCollectedAmountPos += Convert.ToDecimal(e.totalOrderPrice);
                            totalGooglePayCollectedAmount += Convert.ToDecimal(e.totalOrderPrice);
                        }
                        else if (e.payment_mode == "Paytm")
                        {
                            // totalCardCollectedAmount += Convert.ToDecimal(e.totalOrderPrice);
                            totalPaytmCollectedAmountPos += Convert.ToDecimal(e.totalOrderPrice);
                            totalPaytmCollectedAmount += Convert.ToDecimal(e.totalOrderPrice);
                        }
                        else if (e.payment_mode == "PhonePe")
                        {
                            totalCardCollectedAmount += Convert.ToDecimal(e.totalOrderPrice);
                            totalPhonePeCollectedAmountPos += Convert.ToDecimal(e.totalOrderPrice);
                            totalPhonePeCollectedAmount += Convert.ToDecimal(e.totalOrderPrice);
                        }
                        else
                        {
                            totalCashCollectedAmount += Convert.ToDecimal(e.totalOrderPrice);
                            totalCashCollectedAmountPos += Convert.ToDecimal(e.totalOrderPrice);
                        }

                        if (e.orderType == "homedelivery")
                        {
                            homeDeliveries += 1;
                            homeDeliveriesPos += 1;
                        }

                        if (e.orderType == "takeaway")
                        {
                            takeways += 1;
                            takewaysPos += 1;
                        }

                        if (e.orderType == "car_order")
                        {
                            carOrders += 1;
                            carOrdersPos += 1;
                        }

                        if (e.orderType == "dining" || e.orderType == "dinning")
                        {
                            dinning += 1;
                            dinningPos += 1;
                        }

                    }

                    response.ResponseCode = "00";
                    response.ResponseMessage = "SUCCESS";

                 

                    response.pos = new GetOrderSummaryDataResponseV1
                    {
                        fromDate = req.fromDate,
                        toDate = req.toDate,
                        totalSummaryAmount = Convert.ToString(amountPos),
                        totalCardCollectedAmount = Convert.ToString(totalCardCollectedAmountPos),
                        totalCashCollectedAmount = Convert.ToString(totalCashCollectedAmountPos),
                        totalDeliveryCharges = Convert.ToString(totalDeliveryChargesPos),
                        totalMessageCharges = Convert.ToString(totalMessageChargesPos),
                        totalPlatformCharges = Convert.ToString(totalPlatformChargesPos),
                        totalUPICollectedAmount = Convert.ToString(totalUPICollectedAmountPos),
                        carOrders = carOrdersPos,
                        dinnings = dinningPos,
                        homeDeliveries = homeDeliveriesPos,
                        takeways = takewaysPos,
                        totalGooglePayCollectedAmount = Convert.ToString(totalGooglePayCollectedAmountPos),
                        totalPaytmCollectedAmount = Convert.ToString(totalPaytmCollectedAmountPos),
                        totalPhonePeCollectedAmount = Convert.ToString(totalPhonePeCollectedAmountPos)
                    };

                }

                response.Response = allOrders.OrderBy(x => int.Parse(x.daily_order_id)).ToList();
                response.fromDate = req.fromDate;
                response.toDate = req.toDate;
                response.totalSummaryAmount = Convert.ToString(amount);

                response.Data2 = new GetOrderSummaryDataResponseV1
                {
                    fromDate = req.fromDate,
                    toDate = req.toDate,
                    totalSummaryAmount = Convert.ToString(amount),
                    totalCardCollectedAmount = Convert.ToString(totalCardCollectedAmount),
                    totalCashCollectedAmount = Convert.ToString(totalCashCollectedAmount),
                    totalDeliveryCharges = Convert.ToString(totalDeliveryCharges),
                    totalMessageCharges = Convert.ToString(totalMessageCharges),
                    totalPlatformCharges = Convert.ToString(totalPlatformCharges),
                    totalUPICollectedAmount = Convert.ToString(totalUPICollectedAmount),
                    carOrders = carOrders,
                    dinnings = dinning,
                    homeDeliveries = homeDeliveries,
                    takeways = takeways,
                    totalGooglePayCollectedAmount = Convert.ToString(totalGooglePayCollectedAmount),
                    totalPaytmCollectedAmount = Convert.ToString(totalPaytmCollectedAmount),
                    totalPhonePeCollectedAmount = Convert.ToString(totalPhonePeCollectedAmount)
                };
                return Ok(response);
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "EXCEPTION editReceiptData " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                response.ResponseMessage = ex.Message;

            }
            return Ok(response);
        }

        [HttpPost]
        [Route("addRestaurantTable")]
        public async Task<IActionResult> addRestaurantTable(AddRestaurantTableRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Update Failed", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {
                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " addRestaurantTable " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                var userName = User.Identity?.Name;

                var spResObj = await _OrderServices.addRestaurantTable(req.userid, req.tableNo);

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
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "EXCEPTION addRestaurantTable " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                response.ResponseMessage = ex.Message;

            }
            return Ok(response);
        }

        [HttpPost]
        [Route("getRestaurantTable")]
        public async Task<IActionResult> getRestaurantTable(GetRestaurantTableRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Update Failed", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {
                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " getRestaurantTable " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                var userName = User.Identity?.Name;

                var spResObj = await _OrderServices.getRestaurantTable(req.userid);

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
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "EXCEPTION getRestaurantTable " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                response.ResponseMessage = ex.Message;

            }
            return Ok(response);
        }

        [HttpPost]
        [Route("updateDeliveryProvider")]
        public async Task<IActionResult> updateDeliveryProvider(UpdateDeliveryProviderRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Update Failed", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _OrderServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];

                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " addRestaurantTable " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                var userName = User.Identity?.Name;

                var spResObj = await _OrderServices.updateDeliveryProvider(req.userid, req.deliveryPartner);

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
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "EXCEPTION addRestaurantTable " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                response.ResponseMessage = ex.Message;

            }
            return Ok(response);
        }

        [HttpPost]
        [Route("getDeliveryProvider")]
        public async Task<IActionResult> getDeliveryProvider(GetDeliveryProviderRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Update Failed", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _OrderServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];

                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " getRestaurantTable " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                var userName = User.Identity?.Name;

                var spResObj = await _OrderServices.getDeliveryProvider(req.userid,req.secret);

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.First();

                    if (spResObj1.Extra.Contains("|"))
                    {
                        var configArr = spResObj1.Extra.Split("|");
                        response.ResponseCode = "00";

                        response.ResponseMessage = "SUCCESS";
                        response.Response = new GetDeliveryProviderResponse
                        {
                            deliveryPartner = configArr[0],
                            paymentProvider = configArr[1],
                        };
                    }

                    

                }
                return Ok(response);
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "EXCEPTION getRestaurantTable " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                response.ResponseMessage = ex.Message;

            }
            return Ok(response);
        }

        [HttpPost]
        [Route("v1.0/getMerchantMenuItems")]
        public async Task<IActionResult> getMerchantMenuItemsV1(GetMerchantMenuItemsV1Request req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Update Failed", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _OrderServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];

                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " GET MERCHANT MENU LIST " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                var userName = User.Identity?.Name;



                UtilFunction utilFunction = new UtilFunction();

                string menuUrl = "https://bumppy.in/anlook/api/v1/uploads/menu/" +req.userid+ "_menu_list.php";

               // var apiResponse = utilFunction.GetMethod("https://bumppy.in/anlook/api/v1/menu_list.php");
                var apiResponse = utilFunction.GetMethod(menuUrl);

                try
                {
                    var apiResponseDecoded = JsonConvert.DeserializeObject<List<GetMerchantMenuItemsResponse3>>(apiResponse);
                

                    response.ResponseCode = "00";
                    response.ResponseMessage = "SUCCESS";
                    response.Response = apiResponseDecoded;
                }
                catch (Exception ex)
                {

                    try
                    {
                        var apiResponseDecoded = JsonConvert.DeserializeObject<List<GetMerchantMenuItemsResponse2>>(apiResponse);


                        response.ResponseCode = "00";
                        response.ResponseMessage = "SUCCESS";
                        response.Response = apiResponseDecoded;
                    }
                    catch (Exception ex2)
                    {

                        var apiResponseDecoded = JsonConvert.DeserializeObject<List<GetMerchantMenuItemsResponse>>(apiResponse);

                        response.ResponseCode = "00";
                        response.ResponseMessage = "SUCCESS";
                        response.Response = apiResponseDecoded;

                    }

                }


                return Ok(response);
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "EXCEPTION GET MERCHANT MENU LIST " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                response.ResponseMessage = ex.Message;

            }
            return Ok(response);
        }

        [HttpPost]
        [Route("v1.0/calculateDeliveryChargesAndDiscount")]
        public async Task<IActionResult> calculateDeliveryChargesAndDiscountV1(CalculateDeliveryChargesAndDiscountRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Update Failed", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _OrderServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];

                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " CALCULATE DELIVERY CHARGES AND DISCOUNT " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                var userName = User.Identity?.Name;



                var spResObj = await _OrderServices.calculateDeliveryChargesAndDiscountV1(req.orderId,req.orderType);

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.First();

                    if (spResObj1.Id == "Y")
                    {
                        var paramArr = spResObj1.Extra.Split("|");
                        var orderAmount = paramArr[0];
                        var phoneNumberId = paramArr[1];
                        var metaToken = paramArr[2];
                        var courtyCode = paramArr[3];
                        var gatewayID = paramArr[4];
                        var orderId = paramArr[5];
                        var gatewayAuth = paramArr[6];
                        var gatewayClient = paramArr[7];
                        var deliveryFee = paramArr[8];
                        var totalAmount = paramArr[9];
                        var payAmount = paramArr[10];
                        var discount = paramArr[11];
                        var discountString = paramArr[12];
                        var couponCode = paramArr[13];
                        var couponCodeDiscount = paramArr[14];
                        var loyaltyPointsOff = paramArr[15];

                        response.ResponseCode = "00";
                        response.ResponseMessage = "SUCCESS";
                        response.Response = new CalculateDeliveryChargesAndDiscountResponse
                        {
                            deliveryFee = deliveryFee,
                            discount = discount,
                            orderAmount = orderAmount,
                            orderId = orderId,
                            payAmount = payAmount,
                            subTotal = totalAmount,
                            couponCode = couponCode,
                            couponCodeDiscount = couponCodeDiscount,
                            loyaltyPointsOff = loyaltyPointsOff
                        };

                        return Ok(response);

                    }
                    response.ResponseMessage = spResObj1.Message;
                    response.Response = spResObj1;
                }

                return Ok(response);
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "EXCEPTION CALCULATE DELIVERY CHARGES AND DISCOUNT " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                response.ResponseMessage = ex.Message;

            }
            return Ok(response);
        }

        [HttpPost]
        [Route("v1.0/updateDeliveryCharges")]
        public async Task<IActionResult> updateDeliveryChargesV1(UpdateDeliveryChargesRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Update Failed", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _OrderServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];

                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " addRestaurantTable " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                var userName = User.Identity?.Name;

                var spResObj = await _OrderServices.updateDeliveryChargesV1(req.userid, req.charges,req.fromAmount,req.toAmount,req.chargeType);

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
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "EXCEPTION addRestaurantTable " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                response.ResponseMessage = ex.Message;

            }
            return Ok(response);
        }

        [HttpPost]
        [Route("v1.0/updateDiscount")]
        public async Task<IActionResult> updateDiscountV1(UpdateDiscountRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Update Failed", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _OrderServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];

                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " addRestaurantTable " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                var userName = User.Identity?.Name;

                var spResObj = await _OrderServices.updateDiscountV1(req.userid, req.discount, req.fromAmount, req.toAmount, req.discountType,req.orderType,req.maxDiscount);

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
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "EXCEPTION addRestaurantTable " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                response.ResponseMessage = ex.Message;

            }
            return Ok(response);
        }


        [HttpPost]
        [Route("v1.0/getDeliveryChargesAndDiscount")]
        public async Task<IActionResult> getDeliveryChargesAndDiscountV1(GetDeliveryChargesRequest req)
        {
            SendEmailResponse2 response = new SendEmailResponse2 { ResponseCode = "01", ResponseMessage = "Update Failed", Data = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _OrderServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];

                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " addRestaurantTable " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                var userName = User.Identity?.Name;

                var spDiscountObj = await _OrderServices.getOrderDiscountV1(req.userid);
                var spChargesObj = await _OrderServices.getDeliveryChargesV1(req.userid);

                response.Data = new GetDeliveryChargesAndDiscountResponse();

                if (spChargesObj.Count() > 0 || spDiscountObj.Count() > 0)
                {
                    var spResObj1 = spDiscountObj.ToList();
                    var spResObj2 = spChargesObj.ToList();

                    response.ResponseCode = "00";
                    response.ResponseMessage = "SUCCESS";
                    response.Data = new GetDeliveryChargesAndDiscountResponse
                    {
                        charges = spResObj2,
                        discount = spResObj1
                    };

                }
                return Ok(response);
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "EXCEPTION addRestaurantTable " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                response.ResponseMessage = ex.Message;

            }
            return Ok(response);
        }

        [HttpPost]
        [Route("v1.0/deleteDiscount")]
        public async Task<IActionResult> deleteDiscountV1(DeleteDiscountRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Failed", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _OrderServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];

                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " addRestaurantTable " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                var userName = User.Identity?.Name;

                var spResObj = await _OrderServices.deleteDiscountV1(req.userid, req.discountId);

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
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "EXCEPTION addRestaurantTable " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                response.ResponseMessage = ex.Message;

            }
            return Ok(response);
        }

        [HttpPost]
        [Route("v1.0/deleteDeliveryCharges")]
        public async Task<IActionResult> deleteDeliveryChargesV1(DeleteDeliveryChargesRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Failed", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _OrderServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];

                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " addRestaurantTable " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                var userName = User.Identity?.Name;

                var spResObj = await _OrderServices.deleteDeliveryChargesV1(req.userid, req.chargeId);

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
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "EXCEPTION addRestaurantTable " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                response.ResponseMessage = ex.Message;

            }
            return Ok(response);
        }

        [HttpPost]
        [Route("v1.0/updateOrderCharges")]
        public async Task<IActionResult> updateOrderChargesV1(UpdateOrderChargesRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Failed", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _OrderServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];

                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " UPDATE ORDER CHARGES " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                var userName = User.Identity?.Name;

                var spResObj = await _OrderServices.updateOrderChargesV1(req.userid, req.charges, req.fromAmount, req.toAmount, req.chargeType, req.chargeOn);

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
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "EXCEPTION UPDATE ORDER CHARGES " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                response.ResponseMessage = ex.Message;

            }
            return Ok(response);
        }

        [HttpPost]
        [Route("v1.0/getOrderCharges")]
        public async Task<IActionResult> getOrderChargesV1(GetOrderChargesRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Failed", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _OrderServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];

                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " GET ORDER CHARGES " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                var userName = User.Identity?.Name;

                var spResObj = await _OrderServices.getOrderChargesV1(req.userid);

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
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "EXCEPTION GET ORDER CHARGES " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                response.ResponseMessage = ex.Message;

            }
            return Ok(response);
        }

        [HttpPost]
        [Route("v1.0/getSettlementConfig")]
        public async Task<IActionResult> getSettlementConfigV1(GetSettlementConfigRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "No Data Found", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _OrderServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];

                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " GET SETTLEMENT CONFIGURATION " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                var userName = User.Identity?.Name;

                var spResObj = await _OrderServices.getSettlementConfigV1(req.userid);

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
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "EXCEPTION GET SETTLEMENT CONFIGURATION " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                response.ResponseMessage = ex.Message;

            }
            return Ok(response);
        }

        [HttpPost]
        [Route("v1.0/getFreeItems")]
        public async Task<IActionResult> getFreeItemsV1(GetFreeItemsRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "No Data Found", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _OrderServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];

                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " GET FREE ITEMS " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                var userName = User.Identity?.Name;

                var spResObj = await _OrderServices.getFreeItemsV1(req.userid,req.amount,req.orderType);

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " GET FREE ITEMS " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(spResObj));


                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.ToList();
                    try
                    {
                        var freeItems2 = spResObj1.Select(item =>
                        {
                            return JsonConvert.DeserializeObject<GetMerchantMenuItemsMenuItem3>(item.order_item);
                        });

                        response.ResponseCode = "00";

                        response.ResponseMessage = "SUCCESS";
                        response.Response = freeItems2;
                    }
                    catch(Exception ex2)
                    {
                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "EXCEPTION GET FREE ITEMS " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex2.ToString()));
                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "EXCEPTION GET FREE ITEMS " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + ex2.Message);

                    }

                }
                return Ok(response);
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "EXCEPTION GET FREE ITEMS " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                response.ResponseMessage = ex.Message;

            }
            return Ok(response);
        }

        [HttpPost]
        [Route("v1.0/addFreeItems")]
        public async Task<IActionResult> addFreeItemsV1(AddFreeItemsRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "No Data Found", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _OrderServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];

                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " ADD FREE ITEMS " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                var userName = User.Identity?.Name;

                string itemId = "SP" + req.item.item_id;

                var prices = req.item.prices;
                List<GetMerchantMenuItemsPrices3> newPrices = new List<GetMerchantMenuItemsPrices3>();
                foreach (var price in prices)
                {
                    price.discount = "";
                    price.discount_price = 0;
                    price.formatted_price = "0";
                    price.formatted_discount_price = "0";
                    price.price = "0";
                    newPrices.Add(price);
                }
                req.item.prices = newPrices;
                var spOfferObj = await _OrderServices.addFreeItemsV1(req.userid,req.minAmount,itemId,JsonConvert.SerializeObject(req.item),req.singleUse);

                if (spOfferObj.Count() > 0)
                {
                    var spResObj1 = spOfferObj.First();

                    if (spResObj1.Id == "Y")
                    {
                        response.ResponseCode = "00";
                    }
                    response.ResponseMessage = spResObj1.Message;

                }
                return Ok(response);
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "EXCEPTION ADD FREE ITEMS " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                response.ResponseMessage = ex.Message;

            }
            return Ok(response);
        }

        [HttpPost]
        [Route("v1.0/getCouponCodes")]
        public async Task<IActionResult> getCouponCodesV1(GetCouponCodesRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "No Data Found", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _OrderServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];

                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " GET SETTLEMENT CONFIGURATION " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                var userName = User.Identity?.Name;

                var spResObj = await _OrderServices.getCouponCodesV1(req.userid,req.amount,req.orderType);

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
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "EXCEPTION GET SETTLEMENT CONFIGURATION " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                response.ResponseMessage = ex.Message;

            }
            return Ok(response);
        }

        [HttpPost]
        [Route("v1.0/getMerchantOffers")]
        public async Task<IActionResult> getMerchantOffers(GetMerchantOffersRequest req)
        {
            SendEmailResponse2 response = new SendEmailResponse2 { ResponseCode = "01", ResponseMessage = "No Data Found", Data = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _OrderServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];

                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " getMerchantOffers " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                var userName = User.Identity?.Name;

                var spOfferObj = await _OrderServices.getMerchantOffersV1(req.userid);

                response.Data = new GetDeliveryChargesAndDiscountResponse();

                if (spOfferObj.Count() > 0)
                {
                    var spResObj1 = spOfferObj.ToList();

                    response.ResponseCode = "00";
                    response.ResponseMessage = "SUCCESS";
                    response.Data = spResObj1;

                }
                return Ok(response);
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "EXCEPTION getMerchantOffers " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                response.ResponseMessage = ex.Message;

            }
            return Ok(response);
        }


        [HttpPost]
        [Route("v1.0/applyCouponCode")]
        public async Task<IActionResult> applyCouponCodeV1(ApplyCouponCodeRequest req)
        {
            SendEmailResponse2 response = new SendEmailResponse2 { ResponseCode = "01", ResponseMessage = "No Data Found", Data = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _OrderServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];

                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " applyCouponCode " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                var userName = User.Identity?.Name;

                var spOfferObj = await _OrderServices.applyCouponCodeV1(req.orderid,req.couponCode);

                response.Data = new GetDeliveryChargesAndDiscountResponse();

                if (spOfferObj.Count() > 0)
                {
                    var spResObj1 = spOfferObj.First();

                    if (spResObj1.Id == "Y")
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
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "EXCEPTION applyCouponCode " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                response.ResponseMessage = ex.Message;

            }
            return Ok(response);
        }

        [HttpPost]
        [Route("v1.0/changePaymentMode")]
        public async Task<IActionResult> changePaymentModeV1(ChangePaymentModeRequest req)
        {
            SendEmailResponse2 response = new SendEmailResponse2 { ResponseCode = "01", ResponseMessage = "No Data Found", Data = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _OrderServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];

                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " applyCouponCode " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                var userName = User.Identity?.Name;

                var spOfferObj = await _OrderServices.changePaymentMode(req.orderid, req.paymentMode,req.paymentCollectedBy,req.remarks);

                response.Data = new GetDeliveryChargesAndDiscountResponse();

                if (spOfferObj.Count() > 0)
                {
                    var spResObj1 = spOfferObj.First();

                    if (spResObj1.Id == "Y")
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
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "EXCEPTION applyCouponCode " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                response.ResponseMessage = ex.Message;

            }
            return Ok(response);
        }

        [HttpPost]
        [Route("v1.0/getMerchantCouponCodes")]
        public async Task<IActionResult> getMerchantCouponCodesV1(GetMerchantOffersRequest req)
        {
            SendEmailResponse2 response = new SendEmailResponse2 { ResponseCode = "01", ResponseMessage = "No Data Found", Data = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _OrderServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];

                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " getMerchantOffers " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                var userName = User.Identity?.Name;

                var spOfferObj = await _OrderServices.getMerchantCouponCodesV1(req.userid);

                response.Data = new GetDeliveryChargesAndDiscountResponse();

                if (spOfferObj.Count() > 0)
                {
                    var spResObj1 = spOfferObj.ToList();

                    response.ResponseCode = "00";
                    response.ResponseMessage = "SUCCESS";
                    response.Data = spResObj1;

                }
                return Ok(response);
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "EXCEPTION getMerchantOffers " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                response.ResponseMessage = ex.Message;

            }
            return Ok(response);
        }

        [HttpPost]
        [Route("v1.0/createMerchantCouponCode")]
        public async Task<IActionResult> createMerchantCouponCodeV1(CreateMerchantCouponCodeRequest req)
        {
            SendEmailResponse2 response = new SendEmailResponse2 { ResponseCode = "01", ResponseMessage = "No Data Found", Data = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _OrderServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];

                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " getMerchantOffers " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                var userName = User.Identity?.Name;

                var spOfferObj = await _OrderServices.createMerchantCouponCodeV1(req.userid,req.couponCode,req.discount,req.discountType,req.minOrderAmount,req.maxDiscountAmount,req.couponTitle,req.couponDiscription,req.singleUse);

                response.Data = new GetDeliveryChargesAndDiscountResponse();

                if (spOfferObj.Count() > 0)
                {
                    var spResObj1 = spOfferObj.First();

                    if (spResObj1.Id == "Y")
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
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "EXCEPTION getMerchantOffers " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                response.ResponseMessage = ex.Message;

            }
            return Ok(response);
        }

        [HttpPost]
        [Route("v1.0/disableMerchantCouponCode")]
        public async Task<IActionResult> disableMerchantCouponCodeV1(DisableMerchantCouponCodeRequest req)
        {
            SendEmailResponse2 response = new SendEmailResponse2 { ResponseCode = "01", ResponseMessage = "No Data Found", Data = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _OrderServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];

                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " getMerchantOffers " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                var userName = User.Identity?.Name;

                var spOfferObj = await _OrderServices.disableMerchantCouponCodeV1(req.userid, req.couponId, req.operation );

                response.Data = new GetDeliveryChargesAndDiscountResponse();

                if (spOfferObj.Count() > 0)
                {
                    var spResObj1 = spOfferObj.First();

                    if (spResObj1.Id == "Y")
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
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "EXCEPTION getMerchantOffers " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                response.ResponseMessage = ex.Message;

            }
            return Ok(response);
        }

        [HttpPost]
        [Route("v1.0/getMerchantLoyaltyPointsConfig")]
        public async Task<IActionResult> getMerchantLoyaltyPointsConfigV1(GetMerchantOffersRequest req)
        {
            SendEmailResponse2 response = new SendEmailResponse2 { ResponseCode = "01", ResponseMessage = "No Data Found", Data = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _OrderServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];

                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " getMerchantOffers " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                var userName = User.Identity?.Name;

                var spOfferObj = await _OrderServices.getMerchantLoyaltyPointsConfigV1(req.userid);

                response.Data = new GetDeliveryChargesAndDiscountResponse();

                if (spOfferObj.Count() > 0)
                {
                    var spResObj1 = spOfferObj.ToList();

                    response.ResponseCode = "00";
                    response.ResponseMessage = "SUCCESS";
                    response.Data = spResObj1;

                }
                return Ok(response);
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "EXCEPTION getMerchantOffers " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                response.ResponseMessage = ex.Message;

            }
            return Ok(response);
        }

        [HttpPost]
        [Route("v1.0/updateMerchantLoyaltyPointsConfig")]
        public async Task<IActionResult> updateMerchantLoyaltyPointsConfigV1(UpdateMerchantLoyaltyPointsConfigRequest req)
        {
            SendEmailResponse2 response = new SendEmailResponse2 { ResponseCode = "01", ResponseMessage = "No Data Found", Data = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _OrderServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];

                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " getMerchantOffers " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                var userName = User.Identity?.Name;

                var spOfferObj = await _OrderServices.updateMerchantLoyaltyPointsConfigV1(req.userid, req.points, req.value);

                response.Data = new GetDeliveryChargesAndDiscountResponse();

                if (spOfferObj.Count() > 0)
                {
                    var spResObj1 = spOfferObj.First();

                    if (spResObj1.Id == "Y")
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
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "EXCEPTION getMerchantOffers " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                response.ResponseMessage = ex.Message;

            }
            return Ok(response);
        }

        [HttpPost]
        [Route("v1.0/getLoyaltyPoints")]
        public async Task<IActionResult> getgetLoyaltyPointsV1(GetLoyaltyPointsRequest req)
        {
            SendEmailResponse2 response = new SendEmailResponse2 { ResponseCode = "01", ResponseMessage = "No Data Found", Data = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _OrderServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];

                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " getMerchantOffers " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                var userName = User.Identity?.Name;

                var spOfferObj = await _OrderServices.getgetLoyaltyPointsV1(req.userid,req.customerMobile);

                response.Data = new GetDeliveryChargesAndDiscountResponse();

                if (spOfferObj.Count() > 0)
                {
                    var spResObj1 = spOfferObj.First();

                    response.ResponseCode = "00";
                    response.ResponseMessage = "SUCCESS";
                    response.Data = spResObj1;

                }
                return Ok(response);
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "EXCEPTION getMerchantOffers " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                response.ResponseMessage = ex.Message;

            }
            return Ok(response);
        }

        [HttpPost]
        [Route("v1.0/updateRestaurantTiming")]
        public async Task<IActionResult> updateRestaurantTimingV1(UpdateRestaurantTimingRequest req)
        {
            SendEmailResponse2 response = new SendEmailResponse2 { ResponseCode = "01", ResponseMessage = "No Data Found", Data = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _OrderServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];

                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " UPDATE RESTAURANT TIMING " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                var userName = User.Identity?.Name;

                var spOfferObj = await _OrderServices.updateRestaurantTimingV1(req.userid, req.opening, req.closing,req.weekOff);

                response.Data = new GetDeliveryChargesAndDiscountResponse();

                if (spOfferObj.Count() > 0)
                {
                    var spResObj1 = spOfferObj.First();

                    if (spResObj1.Id == "Y")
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
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "EXCEPTION UPDATE RESTAURANT TIMING " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                response.ResponseMessage = ex.Message;

            }
            return Ok(response);
        }

        [HttpPost]
        [Route("v1.0/getRestaurantTiming")]
        public async Task<IActionResult> getRestaurantTimingV1(GetRestaurantTimingRequest req)
        {
            SendEmailResponse2 response = new SendEmailResponse2 { ResponseCode = "01", ResponseMessage = "No Data Found", Data = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _OrderServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];

                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " getRestaurantTimingV1 " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                var userName = User.Identity?.Name;

                var spOfferObj = await _OrderServices.getRestaurantTimingV1(req.userid);

                response.Data = new GetDeliveryChargesAndDiscountResponse();

                if (spOfferObj.Count() > 0)
                {
                    var spResObj1 = spOfferObj.First();

                    response.ResponseCode = "00";
                    response.ResponseMessage = "SUCCESS";
                    response.Data = spResObj1;

                }
                return Ok(response);
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "EXCEPTION getRestaurantTimingV1 " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                response.ResponseMessage = ex.Message;

            }
            return Ok(response);
        }


        [HttpPost]
        [Route("v1.0/applyLoyaltyPoints")]
        public async Task<IActionResult> applyLoyaltyPointsV1(ApplyLoyaltyPointsRequest req)
        {
            SendEmailResponse2 response = new SendEmailResponse2 { ResponseCode = "01", ResponseMessage = "Failed", Data = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _OrderServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];

                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " applyLoyaltyPoints " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                var userName = User.Identity?.Name;

                var spOfferObj = await _OrderServices.applyLoyaltyPointsV1(req.orderid, req.points);

                response.Data = new GetDeliveryChargesAndDiscountResponse();

                if (spOfferObj.Count() > 0)
                {
                    var spResObj1 = spOfferObj.First();

                    if (spResObj1.Id == "Y")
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
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "EXCEPTION applyLoyaltyPoints " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                response.ResponseMessage = ex.Message;

            }
            return Ok(response);
        }

        [HttpPost]
        [Route("v1.0/getCatalogItems")]
        public async Task<IActionResult> getCatalogItemsV1(GetMerchantMenuItemsV1Request req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Update Failed", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _OrderServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];

                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " GET MERCHANT MENU LIST " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                var userName = User.Identity?.Name;





                var spCatalogResponse = await _OrderServices.getCatalogItemsV1(req.userid,req.orderType);

                if (spCatalogResponse.Count() > 0)
                {
                    var spCatalogResponse1 = spCatalogResponse.ToList();
                    var catalogItem = new GetCatalogItemSPResponse();

                    response.ResponseCode = "00";
                    response.ResponseMessage = "SUCCESS";
                    if (req.platform == "pos")
                    {
                        var apiResponseDecoded = catalogItem.toCatalogResponse2(spCatalogResponse1);
                        response.Response = apiResponseDecoded;
                    }
                    else
                    {
                        var apiResponseDecoded = catalogItem.toCatalogResponse(spCatalogResponse1);
                        response.Response = apiResponseDecoded;
                    }

              

                }


                return Ok(response);
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "EXCEPTION GET MERCHANT MENU LIST " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                response.ResponseMessage = ex.Message;

            }
            return Ok(response);
        }

        [HttpPost]
        [Route("v1.0/addCatalogItems")]
        public async Task<IActionResult> addCatalogItemsV1(AddMerchantMenuItemsV1Request req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Item Addition Failed", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _OrderServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];

                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " ADD ITEM MENU LIST " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                var userName = User.Identity?.Name;


                var spCatalogResponse = await _OrderServices.insertCatalogItemsV1(req.userid, req.itemName, req.itemDescription, req.dish, req.photo, req.itemnNameTrans, req.itemDescriptionTrans, req.category, req.ratings, req.price, req.discount, req.discountPrice, req.size, req.sizeTrans, req.iconDish, req.position, req.categoryName, req.subCategory, req.categoryDescription);


                if (spCatalogResponse.Count() > 0)
                {
                    var spResObj1 = spCatalogResponse.First();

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
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "EXCEPTION ADD ITEM MENU LIST " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                response.ResponseMessage = ex.Message;

            }
            return Ok(response);
        }

        [HttpPost]
        [Route("v1.0/updateCatalogItems")]
        public async Task<IActionResult> updateCatalogItemsV1(UpdateMerchantMenuItemsV1Request req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Item Addition Failed", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _OrderServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];

                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " UPDATE ITEM MENU LIST " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                var userName = User.Identity?.Name;


                var spCatalogResponse = await _OrderServices.updateCatalogItemsV1(req.userid,req.itemId,req.sizeId,req.itemName,req.category,req.size,req.sellingPrice,req.homeDeliveryPrice,req.takewayPrice,req.diningPrice,req.taxPercentage);


                if (spCatalogResponse.Count() > 0)
                {
                    var spResObj1 = spCatalogResponse.First();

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
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "EXCEPTION UPDATE ITEM MENU LIST " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                response.ResponseMessage = ex.Message;

            }
            return Ok(response);
        }

        [HttpPost]
        [Route("v1.0/changeItemAvailability")]
        public async Task<IActionResult> changeItemAvailabilityV1(ChangeItemAvailabilityRequest req)
        {
            SendEmailResponse2 response = new SendEmailResponse2 { ResponseCode = "01", ResponseMessage = "Failed", Data = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _OrderServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];

                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " applyLoyaltyPoints " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                var userName = User.Identity?.Name;

                string hd = "N", ta = "N", dn = "N";

                if (req.homeDelivery)
                {
                    hd = "Y";
                }
                if (req.takeaway)
                {
                    ta = "Y";
                }
                if (req.dining)
                {
                    dn = "Y";
                }

                var spOfferObj = await _OrderServices.changeItemAvailabilityV1(req.userid, req.itemId,hd,ta,dn);

                response.Data = new GetDeliveryChargesAndDiscountResponse();

                if (spOfferObj.Count() > 0)
                {
                    var spResObj1 = spOfferObj.First();

                    if (spResObj1.Id == "Y")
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
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "EXCEPTION applyLoyaltyPoints " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                response.ResponseMessage = ex.Message;

            }
            return Ok(response);
        }

        [HttpPost]
        [Route("v1.0/restaurantMenuSyncWithChaafo")]
        public async Task<IActionResult> restaurantMenuSyncWithChaafoV1(RestaurantMenuSyncWithChaafoRequest req)
        {
            SendEmailResponse2 response = new SendEmailResponse2 { ResponseCode = "01", ResponseMessage = "No Data Found", Data = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _OrderServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];

                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " UPDATE RESTAURANT TIMING " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                var userName = User.Identity?.Name;

                string merchantKey = req.merchantKey;


                UtilFunction utilFunction = new UtilFunction();

                string loadItemsUrl = "https://chaafo.com/singlemerchant/api/web_loadallitems?merchant_keys=" + merchantKey;

                string chaafoResponse = utilFunction.GetMethod(loadItemsUrl);


                var chaafoResponseDecoded = JsonConvert.DeserializeObject<LoadItemsChaafoAPIResponse>(chaafoResponse);

                if (chaafoResponseDecoded.details != null && chaafoResponseDecoded.details.Count() > 0)
                {
                    var categories = chaafoResponseDecoded.details;

                    foreach (var category in categories)
                    {
                        var items = category.menu_items;

                        foreach (var item in items)
                        {

                            string itemDetailsRequestUrl = "https://chaafo.com/singlemerchant/api/flutter_loaditemdetails?merchant_keys=" + merchantKey;

                            Dictionary<string, string> apiRequest = new Dictionary<string, string> {
                                {"item_id",item.item_id }
                            };

                            string itemDetailsResponse = utilFunction.PostMethodUrlEncoded(itemDetailsRequestUrl, apiRequest);

                            var itemDetailsResponseDecoded = JsonConvert.DeserializeObject<ItemDetailsChaafoAPIResponse>(itemDetailsResponse);


                            if (itemDetailsResponseDecoded.details != null && itemDetailsResponseDecoded.details.data != null && itemDetailsResponseDecoded.details.data.prices != null && itemDetailsResponseDecoded.details.data.prices.Count() > 0)
                            {
                                var prices = itemDetailsResponseDecoded.details.data.prices;

                                foreach (var price in prices)
                                {
                                    var spInsertObj = await _OrderServices.insertCatalogItemV1(req.userId, item.item_name, item.item_id, "Y", item.item_description, item.dish, item.photo, Convert.ToString(item.item_name_trans), Convert.ToString(item.item_description_trans), item.category, item.ratings, price.price, item.discount, price.discount_price, price.size, price.size_id, price.size_trans, JsonConvert.SerializeObject(item.icon_dish), item.position, category.cat_id, category.category_name, Convert.ToString(category.sub_category), category.category_description, "[]");
                                    response.ResponseCode = "00";
                                    response.ResponseMessage = "SUCCESS";
                                }

                            }


                        }

                    }
                }



                return Ok(response);
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "EXCEPTION UPDATE RESTAURANT TIMING " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                response.ResponseMessage = ex.Message;

            }
            return Ok(response);
        }

        [HttpPost]
        [Route("v2.0/restaurantMenuSyncWithChaafo")]
        public async Task<IActionResult> restaurantMenuSyncWithChaafoV2(LoadItemsChaafoAPIResponse2 req)
        {
            SendEmailResponse2 response = new SendEmailResponse2 { ResponseCode = "01", ResponseMessage = "No Data Found", Data = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _OrderServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];

                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " UPDATE RESTAURANT TIMING " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                var userName = User.Identity?.Name;

                var categories = req.details;
                var merchantKey = req.merchantKey;

                foreach (var category in categories)
                {
                    var items = category.menu_items;

                    foreach (var item in items)
                    {

                        string itemDetailsRequestUrl = "https://chaafo.com/singlemerchant/api/flutter_loaditemdetails?merchant_keys=" + merchantKey;

                        Dictionary<string, string> apiRequest = new Dictionary<string, string> {
                                {"item_id",item.item_id }
                            };

                        string itemDetailsResponse = utilFunction.PostMethodUrlEncoded(itemDetailsRequestUrl, apiRequest);

                        var itemDetailsResponseDecoded = JsonConvert.DeserializeObject<ItemDetailsChaafoAPIResponse>(itemDetailsResponse);


                        if (itemDetailsResponseDecoded.details != null && itemDetailsResponseDecoded.details.data != null && itemDetailsResponseDecoded.details.data.prices != null && itemDetailsResponseDecoded.details.data.prices.Count() > 0)
                        {
                            var prices = itemDetailsResponseDecoded.details.data.prices;

                            foreach (var price in prices)
                            {
                                var spInsertObj = await _OrderServices.insertCatalogItemV1(req.userId, item.item_name, item.item_id, "Y", item.item_description, item.dish, item.photo, Convert.ToString(item.item_name_trans), Convert.ToString(item.item_description_trans), item.category, item.ratings, price.price, item.discount, price.discount_price, price.size, price.size_id, price.size_trans, JsonConvert.SerializeObject(item.icon_dish), item.position, category.cat_id, category.category_name, Convert.ToString(category.sub_category), category.category_description, "[]");
                                response.ResponseCode = "00";
                                response.ResponseMessage = "SUCCESS";
                            }

                        }


                    }

                }



                return Ok(response);
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "EXCEPTION UPDATE RESTAURANT TIMING " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                response.ResponseMessage = ex.Message;

            }
            return Ok(response);
        }



        [HttpPost]
        [Route("v1.0/updateStock")]
        public async Task<IActionResult> updateStockV1(UpdateStockRequest req)
        {
            SendEmailResponse2 response = new SendEmailResponse2 { ResponseCode = "01", ResponseMessage = "Failed", Data = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _OrderServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];

                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " UPDATE CUSTOMIZATION " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                var userName = User.Identity?.Name;

                var spOfferObj = await _OrderServices.updateStockV1(req.userid,req.id,req.type,req.stock,req.inStock);

                if (spOfferObj.Count() > 0)
                {
                    var spResObj1 = spOfferObj.First();

                    if (spResObj1.Id == "Y")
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
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "EXCEPTION UPDATE CUSTOMIZATION " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                response.ResponseMessage = ex.Message;

            }
            return Ok(response);
        }

        [HttpPost]
        [Route("v1.0/updateCustomization")]
        public async Task<IActionResult> updateCustomizationV1(UpdateCustomizationRequest req)
        {
            SendEmailResponse2 response = new SendEmailResponse2 { ResponseCode = "01", ResponseMessage = "Failed", Data = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _OrderServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];

                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " UPDATE CUSTOMIZATION " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                var userName = User.Identity?.Name;

                var spOfferObj = await _OrderServices.updateCustomizationV1(req.userid, req.id, req.type, JsonConvert.SerializeObject(req.customizations));

                if (spOfferObj.Count() > 0)
                {
                    var spResObj1 = spOfferObj.First();

                    if (spResObj1.Id == "Y")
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
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "EXCEPTION UPDATE CUSTOMIZATION " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                response.ResponseMessage = ex.Message;

            }
            return Ok(response);
        }

        [HttpPost]
        [Route("v1.0/updatePrintSettings")]
        public async Task<IActionResult> updatePrintSettingsV1(UpdatePrintConfigRequest req)
        {
            SendEmailResponse2 response = new SendEmailResponse2 { ResponseCode = "01", ResponseMessage = "Failed", Data = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _OrderServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];

                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " UPDATE CUSTOMIZATION " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                var userName = User.Identity?.Name;

                var spOfferObj = await _OrderServices.updatePrintConfig(req.userid, JsonConvert.SerializeObject( req.printConfig));

                if (spOfferObj.Count() > 0)
                {
                    var spResObj1 = spOfferObj.First();

                    if (spResObj1.Id == "Y")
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
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "EXCEPTION UPDATE CUSTOMIZATION " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                response.ResponseMessage = ex.Message;

            }
            return Ok(response);
        }

        [HttpPost]
        [Route("v1.0/placePosOrder")]
        public async Task<IActionResult> placePosOrderV1(PlacePosOrderRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Place Order Failed", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
            try
            {

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _OrderServices.authorization(authHeader, IpAddress);

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " REQUEST PLACE ORDER POS" + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(authObj));


                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];

                if (req.orderId == null || req.orderId == "")
                {
                    response.ResponseMessage = "Incorrect Orderid";
                    return Ok(response);
                }


                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var userName = User.Identity?.Name;

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " REQUEST PLACE ORDER " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));

                var order = req.items;
                var custMobile = req.custMobile;
                var custName = req.custName;

                var spResObj2 = await _OrderServices.getPosOrderItemsV1(req.orderId);

                if (spResObj2.Count() > 0)
                {
                    var spResObj1 = spResObj2.ToList();
                    var items = req.items;
                    foreach (var prevItem in spResObj1)
                    {
                        bool isDelete = true;
                        foreach (var newItem in items)
                        {
                            if (newItem.productId == prevItem.product_id && newItem.sizeId == prevItem.size_id)
                            {
                                isDelete = false;
                            }
                        }
                        if (isDelete)
                        {
                            var clearCartSPRes = await _OrderServices.clearCartPosV1(prevItem.id);
                        }

                    }

                }

                if (req.paymentMode == "unpaid")
                {

                }
                else
                {
                    var insertPaymentRecordSpRes = await _OrderServices.insertPaymentRecordPosV1(req.userid, req.orderId, req.receivedAmount, req.paymentMode);
                }

                if (req.paymentMode == "cash")
                {
                    var generateOrderNumber = await _OrderServices.generateDailyOrderNumberV1(req.userid);

                    if (generateOrderNumber.Count() > 0)
                    {
                        var dailyOrderNumber = generateOrderNumber.First().Extra;
                        var orders = order;
                        var orderId2 = req.orderId;
                        // var trackId = responseObj.messages[0].id;
                        var insertObjs = new List<InsertCatelogOrderSPResponse>();
                        int itemCount = 0;
                        decimal orderPrice = 0;

                        if (req.orderId != null && req.orderId != "")
                        {
                            foreach (var item in orders)
                            {
                                response.ResponseCode = "00";
                                response.ResponseMessage = "Place Order Sucessfully";
                                var insertObj = await _OrderServices.placePosOrderV1(req.userid, item.productId, item.productName, Convert.ToString(item.quantity), Convert.ToString(item.itemPrice), req.currency, custMobile, custName, JsonConvert.SerializeObject(req), orderId2, item.sizeId, "", "add", item.itemImage, item.actualName, item.sizeWords, item.customization, req.orderStatus, req.paymentMode, req.address, req.tableNo, dailyOrderNumber, "pos");

                                itemCount += 1;
                                orderPrice += (Convert.ToDecimal(item.quantity) * Convert.ToDecimal(item.itemPrice));
                            }
                        }



                        // CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " RESPONSE GENERATE ORDER NUMBER " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(generateOrderNumber));


                        var insertMainOrderObj = await _OrderServices.placePosOrderMainV1(req.userid, req.custMobile, req.custName, req.orderId, Convert.ToString(orderPrice), req.orderStatus, req.paymentMode, req.address, req.tableNo, dailyOrderNumber);


                        if (insertMainOrderObj.Count() > 0)
                        {
                            response.ResponseCode = "00";
                            response.ResponseMessage = "SUCCESS";

                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " DB RESPONSE DEBUG " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(insertMainOrderObj));

                            // var spResObj1 = insertMainOrderObj.ToList();

                            // var cartDetails = new GetPosOrderDetailsPlacePosOrdersSPResponse().toCartDetails(spResObj1);

                            var cartDetailsNew = await _OrderServices.getPosOrderMainDetailsV1(req.orderId);

                            var cartDetails1 = new List<GetPosOrderMainDetailsResponse>();

                            cartDetails1.Add(cartDetailsNew);

                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " PLACE POS ORDER RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(cartDetailsNew));


                            response.Response = cartDetails1;

                        }
                    }
                }
                else
                {
                    string dailyOrderNumber = null;
                    var orders = order;
                    var orderId2 = req.orderId;
                    // var trackId = responseObj.messages[0].id;
                    var insertObjs = new List<InsertCatelogOrderSPResponse>();
                    int itemCount = 0;
                    decimal orderPrice = 0;
                    foreach (var item in orders)
                    {
                        response.ResponseCode = "00";
                        response.ResponseMessage = "Place Order Sucessfully";
                        var insertObj = await _OrderServices.placePosOrderV1(req.userid, item.productId, item.productName, Convert.ToString(item.quantity), Convert.ToString(item.itemPrice), req.currency, custMobile, custName, JsonConvert.SerializeObject(req), orderId2, item.sizeId, "", "add", item.itemImage, item.actualName, item.sizeWords, item.customization, req.orderStatus, req.paymentMode, req.address, req.tableNo, dailyOrderNumber, "pos");

                        itemCount += 1;
                        orderPrice += (Convert.ToDecimal(item.quantity) * Convert.ToDecimal(item.itemPrice));
                    }

                    var insertMainOrderObj = await _OrderServices.placePosOrderMainV1(req.userid, req.custMobile, req.custName, req.orderId, Convert.ToString(orderPrice), req.orderStatus, req.paymentMode, req.address, req.tableNo, dailyOrderNumber);



                    if (insertMainOrderObj.Count() > 0)
                    {
                        response.ResponseCode = "00";
                        response.ResponseMessage = "SUCCESS";

                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " RESPONSE DEBUG " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(insertMainOrderObj));

                        // var spResObj1 = insertMainOrderObj.ToList();

                        // var cartDetails = new GetPosOrderDetailsPlacePosOrdersSPResponse().toCartDetails(spResObj1);

                        var cartDetailsNew = await _OrderServices.getPosOrderMainDetailsV1(req.orderId);

                        var cartDetails1 = new List<GetPosOrderMainDetailsResponse>();

                        cartDetails1.Add(cartDetailsNew);

                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " PLACE POS ORDER RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(cartDetailsNew));


                        response.Response = cartDetails1;

                    }
                }


                return Ok(response);
            }
            catch (Exception ex)
            {
                response.ResponseMessage = ex.Message;

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " EXCEPTION PLACE ORDER POS " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok(response);
        }

        [HttpPost]
        [Route("v2.0/placePosOrder")]
        public async Task<IActionResult> placePosOrderV2(PlacePosOrderRequest req)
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

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " REQUEST PLACE ORDER POS" + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(authObj));


                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];

                if (req.orderId == null || req.orderId == "")
                {
                    response.ResponseMessage = "Incorrect Orderid";
                    return Ok(response);
                }


                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var userName = User.Identity?.Name;

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " REQUEST PLACE ORDER " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));

                var order = req.items;
                var custMobile = req.custMobile;
                var custName = req.custName;

                var spResObj2 = await _OrderServices.getPosOrderItemsV1(req.orderId);
                if (spResObj2.Count() > 0)
                {
                    var spResObj1 = spResObj2.ToList();
                    var items = req.items;
                    foreach (var prevItem in spResObj1)
                    {
                        bool isDelete = true;
                        foreach (var newItem in items)
                        {
                            if (newItem.productId == prevItem.product_id && newItem.sizeId == prevItem.size_id)
                            {
                                isDelete = false;
                            }
                        }
                        if (isDelete)
                        {
                            var clearCartSPRes = await _OrderServices.clearCartPosV1(prevItem.id);
                        }

                    }

                }

                if (req.paymentMode == "unpaid")
                {

                }
                else
                {
                    var insertPaymentRecordSpRes = await _OrderServices.insertPaymentRecordPosV1(req.userid, req.orderId, req.receivedAmount, req.paymentMode);
                }

                if (req.paymentMode == "cash" || req.paymentMode == "Google Pay" || req.paymentMode == "PhonePe" || req.paymentMode == "Paytm" || req.paymentMode == "Credit Card" || req.paymentMode == "Debit Card")
                {
                    var generateOrderNumber = await _OrderServices.generateDailyOrderNumberV1(req.userid);

                    if (generateOrderNumber.Count() > 0)
                    {
                        var dailyOrderNumber = generateOrderNumber.First().Extra;
                        var orders = order;
                        var orderId2 = req.orderId;
                        // var trackId = responseObj.messages[0].id;
                        var insertObjs = new List<InsertCatelogOrderSPResponse>();
                        int itemCount = 0;
                        decimal orderPrice = 0;

                        foreach (var item in orders)
                        {
                            response.ResponseCode = "00";
                            response.ResponseMessage = "Place Order Sucessfully";
                            var insertObj = await _OrderServices.placePosOrderV1(req.userid, item.productId, item.productName, Convert.ToString(item.quantity), Convert.ToString(item.itemPrice), req.currency, custMobile, custName, JsonConvert.SerializeObject(req), orderId2, item.sizeId, "", "add", item.itemImage, item.actualName, item.sizeWords, item.customization, req.orderStatus, req.paymentMode, req.address, req.tableNo, dailyOrderNumber, "pos");

                            // CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " RESPONSE DB PLACE ORDER " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(insertObj));

                            insertObjs.Add(insertObj.First());
                            itemCount += 1;
                            orderPrice += (Convert.ToDecimal(item.quantity) * Convert.ToDecimal(item.itemPrice));
                        }

                        // CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " RESPONSE GENERATE ORDER NUMBER " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(generateOrderNumber));


                        var insertMainOrderObj = await _OrderServices.placePosOrderMainV2(req.userid, req.custMobile, req.custName, req.orderId, Convert.ToString(orderPrice), req.orderStatus, req.paymentMode, req.address, req.tableNo, dailyOrderNumber);


                        if (insertMainOrderObj.Count() > 0)
                        {
                            response.ResponseCode = "00";
                            response.ResponseMessage = "SUCCESS";

                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " DB RESPONSE DEBUG " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(insertMainOrderObj));

                            // var spResObj1 = insertMainOrderObj.ToList();

                            // var cartDetails = new GetPosOrderDetailsPlacePosOrdersSPResponse().toCartDetails(spResObj1);

                            var cartDetailsNew = await _OrderServices.getPosOrderMainDetailsV1(req.orderId);

                            var cartDetails1 = new List<GetPosOrderMainDetailsResponse>();

                            cartDetails1.Add(cartDetailsNew);

                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " PLACE POS ORDER RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(cartDetailsNew));


                            response.Response = cartDetails1;

                        }
                    }
                }
                else
                {
                    string dailyOrderNumber = null;
                    var orders = order;
                    var orderId2 = req.orderId;
                    // var trackId = responseObj.messages[0].id;
                    var insertObjs = new List<InsertCatelogOrderSPResponse>();
                    int itemCount = 0;
                    decimal orderPrice = 0;
                    foreach (var item in orders)
                    {
                        response.ResponseCode = "00";
                        response.ResponseMessage = "Place Order Sucessfully";
                        var insertObj = await _OrderServices.placePosOrderV1(req.userid, item.productId, item.productName, Convert.ToString(item.quantity), Convert.ToString(item.itemPrice), req.currency, custMobile, custName, JsonConvert.SerializeObject(req), orderId2, item.sizeId, "", "add", item.itemImage, item.actualName, item.sizeWords, item.customization, req.orderStatus, req.paymentMode, req.address, req.tableNo, dailyOrderNumber, "pos");

                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " RESPONSE DB PLACE ORDER " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(insertObj));

                        insertObjs.Add(insertObj.First());
                        itemCount += 1;
                        orderPrice += (Convert.ToDecimal(item.quantity) * Convert.ToDecimal(item.itemPrice));
                    }

                    var insertMainOrderObj = await _OrderServices.placePosOrderMainV2(req.userid, req.custMobile, req.custName, req.orderId, Convert.ToString(orderPrice), req.orderStatus, req.paymentMode, req.address, req.tableNo, dailyOrderNumber);



                    if (insertMainOrderObj.Count() > 0)
                    {
                        response.ResponseCode = "00";
                        response.ResponseMessage = "SUCCESS";

                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " RESPONSE DEBUG " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(insertMainOrderObj));

                        // var spResObj1 = insertMainOrderObj.ToList();

                        // var cartDetails = new GetPosOrderDetailsPlacePosOrdersSPResponse().toCartDetails(spResObj1);

                        var cartDetailsNew = await _OrderServices.getPosOrderMainDetailsV1(req.orderId);

                        var cartDetails1 = new List<GetPosOrderMainDetailsResponse>();

                        cartDetails1.Add(cartDetailsNew);

                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " PLACE POS ORDER RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(cartDetailsNew));


                        response.Response = cartDetails1;

                    }
                }


                return Ok(response);
            }
            catch (Exception ex)
            {
                response.ResponseMessage = ex.Message;

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " EXCEPTION PLACE ORDER POS " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok(response);
        }

        /*

        [HttpPost]
        [Route("v1.0/placePosOrder")]
        public async Task<IActionResult> placePosOrderV1(PlacePosOrderRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Place Order Failed", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
            try
            {

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _OrderServices.authorization(authHeader, IpAddress);

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " REQUEST PLACE ORDER POS" + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(authObj));


                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];

                if (req.orderId == null || req.orderId == "")
                {
                    response.ResponseMessage = "Incorrect Orderid";
                    return Ok(response);
                }


                    userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var userName = User.Identity?.Name;

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " REQUEST PLACE ORDER " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));

                var order = req.items;
                var custMobile = req.custMobile;
                var custName = req.custName;

                var spResObj2 = await _OrderServices.getPosOrderItemsV1(req.orderId);

                if (spResObj2.Count() > 0)
                {
                    var spResObj1 = spResObj2.ToList();
                    var items = req.items;
                    foreach(var prevItem in spResObj1)
                    {
                        bool isDelete = true;
                        foreach(var newItem in items)
                        {
                            if(newItem.productId==prevItem.product_id && newItem.sizeId == prevItem.size_id)
                            {
                                isDelete = false;
                            }
                        }
                        if (isDelete)
                        {
                            var clearCartSPRes = await _OrderServices.clearCartPosV1(prevItem.id);
                        }
                 
                    }

                }

                if(req.paymentMode == "unpaid")
                {

                }
                else
                {
                    var insertPaymentRecordSpRes = await _OrderServices.insertPaymentRecordPosV1(req.userid,req.orderId,req.receivedAmount,req.paymentMode);
                }

                if (req.paymentMode == "cash")
                {
                    var generateOrderNumber = await _OrderServices.generateDailyOrderNumberV1(req.userid);

                    if (generateOrderNumber.Count() > 0)
                    {
                        var dailyOrderNumber = generateOrderNumber.First().Extra;
                        var orders = order;
                        var orderId2 = req.orderId;
                        // var trackId = responseObj.messages[0].id;
                        var insertObjs = new List<InsertCatelogOrderSPResponse>();
                        int itemCount = 0;
                        decimal orderPrice = 0;

                        if(req.orderId!=null && req.orderId != "")
                        {
                            foreach (var item in orders)
                            {
                                response.ResponseCode = "00";
                                response.ResponseMessage = "Place Order Sucessfully";
                                var insertObj = await _OrderServices.placePosOrderV1(req.userid, item.productId, item.productName, Convert.ToString(item.quantity), Convert.ToString(item.itemPrice), req.currency, custMobile, custName, JsonConvert.SerializeObject(req), orderId2, item.sizeId, "", "add", item.itemImage, item.actualName, item.sizeWords, item.customization, req.orderStatus, req.paymentMode, req.address, req.tableNo, dailyOrderNumber, "pos");

                                itemCount += 1;
                                orderPrice += (Convert.ToDecimal(item.quantity) * Convert.ToDecimal(item.itemPrice));
                            }
                        }

                        

                        // CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " RESPONSE GENERATE ORDER NUMBER " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(generateOrderNumber));


                        var insertMainOrderObj = await _OrderServices.placePosOrderMainV1(req.userid, req.custMobile, req.custName, req.orderId, Convert.ToString(orderPrice), req.orderStatus, req.paymentMode, req.address, req.tableNo, dailyOrderNumber);


                        if (insertMainOrderObj.Count() > 0)
                        {
                            response.ResponseCode = "00";
                            response.ResponseMessage = "SUCCESS";

                            var spResObj = await _OrderServices.getPosOrderDetailsV1(req.orderId);

                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " RESPONSE DEBUG " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(spResObj));


                            if (spResObj.Count() > 0)
                            {
                                var spResObj1 = spResObj.ToList();

                                var cartDetails = new GetPosOrderDetailsSPResponse().toCartDetails(spResObj1);
                                if(cartDetails.First().daily_order_id==null || cartDetails.First().daily_order_id == "")
                                {
                                    cartDetails[0].daily_order_id = dailyOrderNumber;
                                    cartDetails[0].payment_status = "paid";
                                }

                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " PLACE POS ORDER RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(cartDetails));

                                response.Response = cartDetails;

                            }

                        }
                    }
                }
                else
                {
                    string dailyOrderNumber = null;
                    var orders = order;
                    var orderId2 = req.orderId;
                    // var trackId = responseObj.messages[0].id;
                    var insertObjs = new List<InsertCatelogOrderSPResponse>();
                    int itemCount = 0;
                    decimal orderPrice = 0;
                    foreach (var item in orders)
                    {
                        response.ResponseCode = "00";
                        response.ResponseMessage = "Place Order Sucessfully";
                        var insertObj = await _OrderServices.placePosOrderV1(req.userid, item.productId, item.productName, Convert.ToString(item.quantity), Convert.ToString(item.itemPrice), req.currency, custMobile, custName, JsonConvert.SerializeObject(req), orderId2, item.sizeId, "", "add", item.itemImage, item.actualName, item.sizeWords, item.customization, req.orderStatus, req.paymentMode, req.address, req.tableNo, dailyOrderNumber, "pos");

                        itemCount += 1;
                        orderPrice += (Convert.ToDecimal(item.quantity) * Convert.ToDecimal(item.itemPrice));
                    }

                    var insertMainOrderObj = await _OrderServices.placePosOrderMainV1(req.userid, req.custMobile, req.custName, req.orderId, Convert.ToString(orderPrice), req.orderStatus, req.paymentMode, req.address, req.tableNo, dailyOrderNumber);



                    if (insertMainOrderObj.Count() > 0)
                    {
                        response.ResponseCode = "00";
                        response.ResponseMessage = "SUCCESS";

                        var spResObj = await _OrderServices.getPosOrderDetailsV1(req.orderId);

                        if (spResObj.Count() > 0)
                        {
                            var spResObj1 = spResObj.ToList();

                            var cartDetails = new GetPosOrderDetailsSPResponse().toCartDetails(spResObj1);

                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " PLACE POS ORDER RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(cartDetails));

                            response.Response = cartDetails;

                        }

                    }
                }


                return Ok(response);
            }
            catch (Exception ex)
            {
                response.ResponseMessage = ex.Message;

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " EXCEPTION PLACE ORDER POS " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok(response);
        }

        [HttpPost]
        [Route("v2.0/placePosOrder")]
        public async Task<IActionResult> placePosOrderV2(PlacePosOrderRequest req)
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

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " REQUEST PLACE ORDER POS" + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(authObj));


                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];

                if (req.orderId == null || req.orderId == "")
                {
                    response.ResponseMessage = "Incorrect Orderid";
                    return Ok(response);
                }


                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var userName = User.Identity?.Name;

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " REQUEST PLACE ORDER " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));

                var order = req.items;
                var custMobile = req.custMobile;
                var custName = req.custName;

                var spResObj2 = await _OrderServices.getPosOrderItemsV1(req.orderId);
                if (spResObj2.Count() > 0)
                    {
                        var spResObj1 = spResObj2.ToList();
                        var items = req.items;
                        foreach (var prevItem in spResObj1)
                        {
                            bool isDelete = true;
                            foreach (var newItem in items)
                            {
                                if (newItem.productId == prevItem.product_id && newItem.sizeId == prevItem.size_id)
                                {
                                    isDelete = false;
                                }
                            }
                            if (isDelete)
                            {
                                var clearCartSPRes = await _OrderServices.clearCartPosV1(prevItem.id);
                            }

                        }

                    }

                if (req.paymentMode == "unpaid")
                {

                }
                else
                {
                    var insertPaymentRecordSpRes = await _OrderServices.insertPaymentRecordPosV1(req.userid, req.orderId, req.receivedAmount, req.paymentMode);
                }

                if (req.paymentMode == "cash" || req.paymentMode == "Google Pay" || req.paymentMode == "PhonePe" || req.paymentMode == "Paytm" || req.paymentMode == "Credit Card" || req.paymentMode == "Debit Card")
                {
                    var generateOrderNumber = await _OrderServices.generateDailyOrderNumberV1(req.userid);

                    if (generateOrderNumber.Count() > 0)
                    {
                        var dailyOrderNumber = generateOrderNumber.First().Extra;
                        var orders = order;
                        var orderId2 = req.orderId;
                        // var trackId = responseObj.messages[0].id;
                        var insertObjs = new List<InsertCatelogOrderSPResponse>();
                        int itemCount = 0;
                        decimal orderPrice = 0;

                        foreach (var item in orders)
                        {
                            response.ResponseCode = "00";
                            response.ResponseMessage = "Place Order Sucessfully";
                            var insertObj = await _OrderServices.placePosOrderV1(req.userid, item.productId, item.productName, Convert.ToString(item.quantity), Convert.ToString(item.itemPrice), req.currency, custMobile, custName, JsonConvert.SerializeObject(req), orderId2, item.sizeId, "", "add", item.itemImage, item.actualName, item.sizeWords, item.customization, req.orderStatus, req.paymentMode, req.address, req.tableNo, dailyOrderNumber, "pos");

                            // CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " RESPONSE DB PLACE ORDER " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(insertObj));

                            insertObjs.Add(insertObj.First());
                            itemCount += 1;
                            orderPrice += (Convert.ToDecimal(item.quantity) * Convert.ToDecimal(item.itemPrice));
                        }

                        // CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " RESPONSE GENERATE ORDER NUMBER " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(generateOrderNumber));


                        var insertMainOrderObj = await _OrderServices.placePosOrderMainV2(req.userid, req.custMobile, req.custName, req.orderId, Convert.ToString(orderPrice), req.orderStatus, req.paymentMode, req.address, req.tableNo, dailyOrderNumber);


                        if (insertMainOrderObj.Count() > 0)
                        {
                            response.ResponseCode = "00";
                            response.ResponseMessage = "SUCCESS";

                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " DB RESPONSE DEBUG " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(insertMainOrderObj));

                            var spResObj1 = insertMainOrderObj.ToList();

                            var cartDetails = new GetPosOrderDetailsPlacePosOrdersSPResponse().toCartDetails(spResObj1);

                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " PLACE POS ORDER RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(cartDetails));


                            response.Response = cartDetails;

                        }
                    }
                }
                else
                {
                    string dailyOrderNumber = null;
                    var orders = order;
                    var orderId2 = req.orderId;
                    // var trackId = responseObj.messages[0].id;
                    var insertObjs = new List<InsertCatelogOrderSPResponse>();
                    int itemCount = 0;
                    decimal orderPrice = 0;
                    foreach (var item in orders)
                    {
                        response.ResponseCode = "00";
                        response.ResponseMessage = "Place Order Sucessfully";
                        var insertObj = await _OrderServices.placePosOrderV1(req.userid, item.productId, item.productName, Convert.ToString(item.quantity), Convert.ToString(item.itemPrice), req.currency, custMobile, custName, JsonConvert.SerializeObject(req), orderId2, item.sizeId, "", "add", item.itemImage, item.actualName, item.sizeWords, item.customization, req.orderStatus, req.paymentMode, req.address, req.tableNo, dailyOrderNumber, "pos");

                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " RESPONSE DB PLACE ORDER " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(insertObj));

                        insertObjs.Add(insertObj.First());
                        itemCount += 1;
                        orderPrice += (Convert.ToDecimal(item.quantity) * Convert.ToDecimal(item.itemPrice));
                    }

                    var insertMainOrderObj = await _OrderServices.placePosOrderMainV2(req.userid, req.custMobile, req.custName, req.orderId, Convert.ToString(orderPrice), req.orderStatus, req.paymentMode, req.address, req.tableNo, dailyOrderNumber);



                    if (insertMainOrderObj.Count() > 0)
                    {
                        response.ResponseCode = "00";
                        response.ResponseMessage = "SUCCESS";

                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " RESPONSE DEBUG " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(insertMainOrderObj));

                        var spResObj1 = insertMainOrderObj.ToList();

                        var cartDetails = new GetPosOrderDetailsPlacePosOrdersSPResponse().toCartDetails(spResObj1);

                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " PLACE POS ORDER RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(cartDetails));


                        response.Response = cartDetails;

                    }
                }


                return Ok(response);
            }
            catch (Exception ex)
            {
                response.ResponseMessage = ex.Message;

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " EXCEPTION PLACE ORDER POS " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok(response);
        }

        */

        [HttpPost]
        [Route("v1.0/printKot")]
        public async Task<IActionResult> printKotV1(PrintKotRequest req)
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

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " REQUEST PLACE ORDER POS" + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(authObj));


                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];


                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var userName = User.Identity?.Name;

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " REQUEST PLACE ORDER " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));

                var spResObj = await _OrderServices.getPosOrderDetailsV1(req.orderId);

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.ToList();

                    var cartDetails = new GetPosOrderDetailsSPResponse().toCartDetails(spResObj1);

                    var spPrintKot = await _OrderServices.printKotV1(req.orderId,"pos");

                    if (spPrintKot.Count() > 0)
                    {
                        response.ResponseCode = "00";
                        response.ResponseMessage = "SUCCESS";
                        response.Response = cartDetails.First();
                    }
                    else
                    {
                        response.ResponseCode = "02";
                        response.ResponseMessage = "KOT FAILED";
                    }
                }
                else
                {
                    response.ResponseCode = "02";
                    response.ResponseMessage = "ORDER NOT FOUND";
                }
                return Ok(response);
            }
            catch (Exception ex)
            {
                response.ResponseMessage = ex.Message;

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " EXCEPTION PLACE ORDER POS " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok(response);
        }

        [HttpPost]
        [Route("v1.0/getPosOrderDetails")]
        public async Task<IActionResult> getPosOrderDetailsV1(GetPosOrderDetailsRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Order Not Found", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
            try
            {

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _OrderServices.authorization(authHeader, IpAddress);

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " REQUEST PLACE ORDER POS" + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(authObj));


                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];


                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var userName = User.Identity?.Name;

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " REQUEST PLACE ORDER " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));

                var spResObj = await _OrderServices.getPosOrderMainDetailsV1(req.orderId);

                if(spResObj.id != "N")
                {
                    response.ResponseCode = "00";
                    response.ResponseMessage = "SUCCESS";
                    response.Response = spResObj;

                }

                return Ok(response);
            }
            catch (Exception ex)
            {
                response.ResponseMessage = ex.Message;

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " EXCEPTION PLACE ORDER POS " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok(response);
        }

        [HttpPost]
        [Route("v1.0/getPosOrders")]
        public async Task<IActionResult> getPosOrders(GetWhatsappCredentialsRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Orders Not Found", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {
                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                // CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " getCatalogOrders " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                var userName = User.Identity?.Name;
                string commaSeparatedStatuses = String.Join(",", req.status);
                if(commaSeparatedStatuses.Contains("received") || commaSeparatedStatuses.Contains("ready_for_takeaway") || commaSeparatedStatuses.Contains("paid"))
                {
                    response.ResponseMessage = "Order Status Should be hold , closed , open , completed";
                    return Ok(response);
                }
                var spResObj = await _OrderServices.getPosOrdersOrders(req.userid, req.secret, commaSeparatedStatuses, req.fromdate, req.todate);

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.ToList();

                    GetPosOrdersSPResponse orderList = new GetPosOrdersSPResponse();

                    var orders = orderList.toOrderResponseList(spResObj1);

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
        [Route("v2.0/getPosOrders")]
        public async Task<IActionResult> getPosOrdersV2(GetPosOrdersRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Orders Not Found", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {
                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                // CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " getCatalogOrders " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                var userName = User.Identity?.Name;
                string commaSeparatedStatuses = String.Join(",", req.status); 
                
                var spResObj = await _OrderServices.getPosOrdersOrdersV2(req.userid, commaSeparatedStatuses, req.fromdate, req.todate);

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.ToList();

                    GetPosOrdersV2SPResponse orderList = new GetPosOrdersV2SPResponse();

                    var orders = orderList.toOrderResponseList(spResObj1);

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
        [Route("v3.0/getPosOrders")]
        public async Task<IActionResult> getPosOrdersV3(GetPosOrdersV3Request req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Orders Not Found", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {
                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                // CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " getCatalogOrders " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                var userName = User.Identity?.Name;

                var spResObj = await _OrderServices.getPosOrdersV3(req.userid, req.status, req.fromdate, req.todate,req.pageIndex,req.recordsPerPage);

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.ToList();

                    response.ResponseCode = "00";
                    response.ResponseMessage = "Orders Fetched Successfully";
                    response.Response = spResObj1;

                }
                return Ok(response);
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " GET POS ORDERS V3 " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                response.ResponseMessage = ex.Message;

            }
            return Ok(response);
        }

        [HttpPost]
        [Route("v1.0/getPosOrdersSummaryData")]
        public async Task<IActionResult> getPosOrdersSummaryDataV1(GetOrderSummaryDataRequest req)
        {
            GetOrderSummaryDataResponse response = new GetOrderSummaryDataResponse { ResponseCode = "01", ResponseMessage = "Data Not Found", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {
                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _OrderServices.authorization(authHeader, IpAddress);

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " REQUEST PLACE ORDER POS" + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(authObj));


                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];

                // var spResObj = await _OrderServices.getOrderSummaryReport(req.userid, req.fromDate, req.toDate);
                var spResObj = await _OrderServices.getPosOrdersOrdersV2(req.userid, "completed", req.fromDate, req.toDate);

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.ToList();
                    decimal amount = 0;
                    decimal totalCashCollectedAmount = 0, totalUPICollectedAmount = 0, totalCardCollectedAmount = 0, totalDeliveryCharges = 0, totalPlatformCharges = 0, totalMessageCharges = 0;
                    foreach (var e in spResObj1)
                    {
                        amount += Convert.ToDecimal(e.totalOrderPrice);
                        totalDeliveryCharges += Convert.ToDecimal(e.delivery_fee);
                        totalPlatformCharges += Convert.ToDecimal(e.charges);
                        totalPlatformCharges += Convert.ToDecimal(e.gst);

                        response.fromDate = req.fromDate;
                        response.toDate = req.toDate;

                        if (e.payment_mode == "cod" || e.payment_mode == "cash")
                        {
                            totalCashCollectedAmount += Convert.ToDecimal(e.totalOrderPrice);
                        }

                        if (e.payment_mode == "UPI")
                        {
                            totalUPICollectedAmount += Convert.ToDecimal(e.totalOrderPrice);
                        }

                        if (e.payment_mode == "card")
                        {
                            totalCardCollectedAmount += Convert.ToDecimal(e.totalOrderPrice);
                        }

                    }

                    response.ResponseCode = "00";
                    response.ResponseMessage = "SUCCESS";
                    response.fromDate = req.fromDate;
                    response.toDate = req.toDate;
                    response.totalSummaryAmount = Convert.ToString(amount);
                    response.Response = spResObj1;
                    response.Data2 = new GetOrderSummaryDataResponse2
                    {
                        fromDate = req.fromDate,
                        toDate = req.toDate,
                        totalSummaryAmount = Convert.ToString(amount),
                        totalCardCollectedAmount = Convert.ToString(totalCardCollectedAmount),
                        totalCashCollectedAmount = Convert.ToString(totalCashCollectedAmount),
                        totalDeliveryCharges = Convert.ToString(totalDeliveryCharges),
                        totalMessageCharges = Convert.ToString(totalMessageCharges),
                        totalPlatformCharges = Convert.ToString(totalPlatformCharges),
                        totalUPICollectedAmount = Convert.ToString(totalUPICollectedAmount)
                    };

                }
                return Ok(response);
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "EXCEPTION editReceiptData " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                response.ResponseMessage = ex.Message;

            }
            return Ok(response);
        }

        [HttpPost]
        [Route("v1.0/generateOrderNumber")]
        public async Task<IActionResult> generateOrderNumberV1(GenerateOrderNumberRequest req)
        {
            SendEmailResponse2 response = new SendEmailResponse2 { ResponseCode = "01", ResponseMessage = "Failed", Data = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _OrderServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];

                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " GENERATE ORDER NUMBER " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                var userName = User.Identity?.Name;

                var orderGenerate = await _WhatsappServices.generateOrderV1(req.userid, req.custMobile, req.orderType, "");

                if (orderGenerate.Count() > 0)
                {
                    var spResObj1 = orderGenerate.First();

                    var libraryMessage = spResObj1.Extra;
                    var libraryMessageArr = libraryMessage.Split("|");
                    var businessName = libraryMessageArr[2];
                    var orderLink = libraryMessageArr[1];
                    var orderGenerate1 = libraryMessageArr[0];

                    if (spResObj1.Id == "Y")
                    {
                        response.ResponseCode = "00";
                    }
                    response.ResponseMessage = spResObj1.Message;
                    response.Data = new
                    {
                        orderId = orderGenerate1,
                        restaurantName = businessName
                    };

                }
                return Ok(response);
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "EXCEPTION GENERATE ORDER NUMBER " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                response.ResponseMessage = ex.Message;

            }
            return Ok(response);
        }

        [HttpPost]
        [Route("v1.0/getCustomerList")]
        public async Task<IActionResult> getCustomerListV1(GetCustomerListRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Orders Not Found", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {
                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _OrderServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];

                if (req.digit.Length == 10)
                {
                    req.digit = "91" + req.digit;
                }

                var spResObj = await _OrderServices.fetchCustomerV1(req.userid, req.digit);
                var spResAddressObj = await _OrderServices.fetchCustomerAddressV1(req.userid, req.digit);

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.First();

                    if (spResAddressObj.Count() > 0)
                    {

                        var addresses1 = spResAddressObj.ToList();

                        var addresses = new List<string>();
                        var defaultAddress = "";
                        for (int i = 0; i < addresses1.Count(); i++)
                        {
                            if (i == 0)
                            {
                                defaultAddress = addresses1[i].address;
                            }
                            else
                            {
                                addresses.Add(addresses1[i].address);
                            }
                        }

                        var customers = new List<GetCustomerListResponse>();

                        var customer = spResObj1.toAddressModel(addresses, defaultAddress);

                        customers.Add(customer);
                        response.ResponseCode = "00";
                        response.ResponseMessage = "Customers Fetched Successfully";
                        response.Response = customers;
                    }
                    else
                    {

                        var customers = new List<GetCustomerListResponse>();

                        var customer = spResObj1.toAddressModel();

                        customers.Add(customer);
                        response.ResponseCode = "00";
                        response.ResponseMessage = "Customers Fetched Successfully";
                        response.Response = customers;
                    }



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
        [Route("v1.0/fetchCustomerDetails")]
        public async Task<IActionResult> fetchCustomerDetailsV1(FetchCustomerRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Orders Not Found", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {
                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _OrderServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                if (req.custMobile.Length == 10)
                {
                    req.custMobile = "91" + req.custMobile;
                }

                var clientId = authObj.First().Id.Split("|")[2];

                var spResObj = await _OrderServices.fetchCustomerV1(req.userid, req.custMobile);
                var spResAddressObj = await _OrderServices.fetchCustomerAddressV1(req.userid, req.custMobile);

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.First();
                   
                    if (spResAddressObj.Count() > 0)
                    {

                        var addresses1 = spResAddressObj.ToList();

                        var addresses = new List<string>();
                        var defaultAddress = "";
                        for(int i =0;i< addresses1.Count();i++)
                        {
                            if (i == 0)
                            {
                                defaultAddress = addresses1[i].address;
                            }
                            else
                            {
                                addresses.Add(addresses1[i].address);
                            }
                        }

                        var customers = new List<GetCustomerListResponse>();

                        var customer = spResObj1.toAddressModel(addresses,defaultAddress);

                        customers.Add(customer);
                        response.ResponseCode = "00";
                        response.ResponseMessage = "Customers Fetched Successfully";
                        response.Response = customer;
                    }
                    else
                    {
                        
                        var customers = new List<GetCustomerListResponse>();

                        var customer = spResObj1.toAddressModel();

                        customers.Add(customer);
                        response.ResponseCode = "00";
                        response.ResponseMessage = "Customers Fetched Successfully";
                        response.Response = customer;
                    }

                   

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
        [Route("v1.0/addDeliveryAddress")]
        public async Task<IActionResult> addDeliveryAddressV1(AddDeliveryAddressRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Orders Not Found", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {
                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _OrderServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];

                var addressJsonDecoded = new WhatsappOrderAddressFormValuesRequest
                {
                    values = new WhatsappOrderAddressFormValuesValues {
                        address = req.address.address,
                        building_name = req.address.building_name,
                        city = req.address.city,
                        floor_number = req.address.floor_number,
                        house_number = req.address.house_number,
                        in_pin_code = req.address.in_pin_code,
                        landmark_area = req.address.landmark_area,
                        name = req.address.name,
                        phone_number = req.address.phone_number,
                        state = req.address.state,
                        tower_number = req.address.tower_number
                    }
                };

                string addressString = WhatsappUtils.formatAddress(addressJsonDecoded);

                var spResObj = await _OrderServices.addDeliveryAddress(req.userid, req.custMobile,req.custName,addressString,JsonConvert.SerializeObject(addressJsonDecoded));

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.First();
                    if (spResObj1.Id == "Y")
                    {
                        response.ResponseCode = "00";
                    }
                    
                    response.ResponseMessage = spResObj1.Message;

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
        [Route("v1.0/setDefaultDeliveryAddress")]
        public async Task<IActionResult> setDefaultDeliveryAddressV1(SetDefaultDeliveryAddressRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Orders Not Found", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {
                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _OrderServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];


                var spResObj = await _OrderServices.setDefaultDeliveryAddressV1(req.userid, req.custMobile, req.address);

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.First();
                    if (spResObj1.Id == "Y")
                    {
                        response.ResponseCode = "00";
                    }

                    response.ResponseMessage = spResObj1.Message;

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
        [Route("v1.0/getPosDiscountList")]
        public async Task<IActionResult> getPosDiscountListV1(GetPosDiscountListRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Orders Not Found", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {
                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _OrderServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];

                var spResObj = await _OrderServices.getPosDiscountListV1(req.userid, req.amount,req.orderType);

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.ToList();
                    response.ResponseCode = "00";
                    response.ResponseMessage = "Discount Fetched Successfully";
                    response.Response = spResObj1;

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
        [Route("v2.0/getPosDiscountList")]
        public async Task<IActionResult> getPosDiscountListV2(GetPosDiscountListV2Request req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Orders Not Found", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {
                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _OrderServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];

                var spResObj = await _OrderServices.getPosDiscountListV2(req.userid);

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.ToList();
                    response.ResponseCode = "00";
                    response.ResponseMessage = "Discounts Fetched Successfully";
                    response.Response = spResObj1;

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
        [Route("v1.0/selectDiscountPosOrder")]
        public async Task<IActionResult> selectDiscountPosOrderV1(SetDiscountPosOrderRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Orders Not Found", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {
                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _OrderServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];


                var spResObj = await _OrderServices.selectDiscountPosOrderV1(req.orderId,req.discountId);

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.First();
                    if (spResObj1.Id == "Y")
                    {
                        response.ResponseCode = "00";
                    }

                    response.ResponseMessage = spResObj1.Message;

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
        [Route("v1.0/removeDiscountPosOrder")]
        public async Task<IActionResult> removeDiscountPosOrderV1(SetDiscountPosOrderRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Orders Not Found", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {
                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _OrderServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];


                var spResObj = await _OrderServices.removeDiscountPosOrderV1(req.orderId, req.discountId);

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.First();
                    if (spResObj1.Id == "Y")
                    {
                        response.ResponseCode = "00";
                    }

                    response.ResponseMessage = spResObj1.Message;

                }
                return Ok(response);
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " removeDiscountPosOrderV1 " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                response.ResponseMessage = ex.Message;

            }
            return Ok(response);
        }

        [HttpPost]
        [Route("v1.0/getOrderTypeOptions")]
        public async Task<IActionResult> getOrderTypeOptionsV1(GetOrderTypeOptionsRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Failed", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {
                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _OrderServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];


                var spResObj = await _OrderServices.getOrderTypeOptionsV1(req.userid);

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
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " getOrderTypeOptions v1.0 " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                response.ResponseMessage = ex.Message;

            }
            return Ok(response);
        }

        [HttpPost]
        [Route("v1.0/updateOrderTypeOptions")]
        public async Task<IActionResult> updateOrderTypeOptionsV1(UpdateOrderTypeOptionsRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Failed", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {
                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _OrderServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];


                var spResObj = await _OrderServices.updateOrderTypeOptionsV1(req.userid, req.orderType, req.status);

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.First();
                    if (spResObj1.Id == "Y")
                    {
                        response.ResponseCode = "00";
                    }

                    response.ResponseMessage = spResObj1.Message;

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
        [Route("v1.0/updateCustomerName")]
        public async Task<IActionResult> updateCustomerNameV1(UpdateCustomerNameRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Failed", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {
                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _OrderServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];

                if(req.billingName == null)
                {
                    req.billingName = "";
                }

                if (req.address == null)
                {
                    req.address = "";
                }


                var spResObj = await _OrderServices.updateCustomerNameV1(req.userid, req.custMobile, req.custName,req.billingName,req.address,req.orderId);

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.First();
                    if (spResObj1.Id == "Y")
                    {
                        response.ResponseCode = "00";
                    }

                    response.ResponseMessage = spResObj1.Message;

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
        [Route("v1.0/getBestSellingProducts")]
        public async Task<IActionResult> getBestSellingProductsV1(GetBestSellingProductsRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Failed", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {
                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _OrderServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];

                var spResObj = await _OrderServices.getBestSellingProductsV1(req.userid,req.interval,req.platform);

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
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "EXCEPTION GET BEST SELLING PRODUCTS v1.0 " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                response.ResponseMessage = ex.Message;

            }
            return Ok(response);
        }

        [HttpPost]
        [Route("v1.0/getRestaurantRooms")]
        public async Task<IActionResult> getRestaurantRoomsV1(GetRestaurantRoomsRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Failed", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {
                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _OrderServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];

                var spResObj = await _OrderServices.getRestaurantRoomsV1(req.userid);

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
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "EXCEPTION GET BEST SELLING PRODUCTS v1.0 " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                response.ResponseMessage = ex.Message;

            }
            return Ok(response);
        }

        [HttpPost]
        [Route("v1.0/addRestaurantRoom")]
        public async Task<IActionResult> addRestaurantRoomV1(AddRestaurantRoomRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Failed", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {
                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _OrderServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];


                var spResObj = await _OrderServices.addRestaurantRoomV1(req.userid, req.roomNumber);

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.First();
                    if (spResObj1.Id == "Y")
                    {
                        response.ResponseCode = "00";
                    }

                    response.ResponseMessage = spResObj1.Message;

                }
                return Ok(response);
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " addRestaurantRoom " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                response.ResponseMessage = ex.Message;

            }
            return Ok(response);
        }

        [HttpPost]
        [Route("v1.0/getPosOrderOptions")]
        public async Task<IActionResult> getPosOrderOptionsV1(GetRestaurantRoomsRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Failed", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {
                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _OrderServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];

                var list = new List<GetPosOrderOptionsItem>()
                {
                    new GetPosOrderOptionsItem {
                        label = "DINE IN",
                        value = "dining"
                    },
                    new GetPosOrderOptionsItem {
                        label = "TAKEAWAY",
                        value = "takeway"
                    },
                    new GetPosOrderOptionsItem {
                        label = "HOME DELIVERY",
                        value = "home_delivery"
                    }
                };

                if (req.userid == "A1189")
                {
                    list.Add(new GetPosOrderOptionsItem
                    {
                        label = "ROOM ORDER",
                        value = "room_order"
                    });
                }

                response.ResponseCode = "00";

                response.ResponseMessage = "SUCCESS";
                response.Response = list;


                return Ok(response);
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "EXCEPTION GET POS OR " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                response.ResponseMessage = ex.Message;

            }
            return Ok(response);
        }

        [HttpPost]
        [Route("v1.0/updateOrderPaymentStatus")]
        public async Task<IActionResult> updateOrderPaymentStatusV1(UpdateOrderPaymentStatusRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Orders Not Found", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {
                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _OrderServices.authorization(authHeader, IpAddress);

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " UPDATE ORDER PAYMENT REQUEST " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(authObj));


                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];

                var spResObj = await _OrderServices.getOrderDetailsV1(req.orderid);

                if (spResObj.Count() > 0)
                {

                    var virtualAccount = spResObj.First().virtual_acc;

                    var fromDate = DateTime.Today.ToString("yyyy-MM-dd");
                    var toDate = DateTime.Today.ToString("yyyy-MM-dd");



                    UtilFunction utilFunction = new UtilFunction();
                    var requestUrl = "https://apitranxt.paynnow.com/api/Account/Login";
                    var reqBody = new PaynnowLoginRequest
                    {
                        email = "support@anlook.com",
                        password = "lnk3CsCtnfViLhV@2JZ"
                    };

                    string jsonPayload = JsonConvert.SerializeObject(reqBody);

                    string jsonResponse = utilFunction.PostMethod2(requestUrl, "", jsonPayload);

                    var apiResponse = JsonConvert.DeserializeObject<PaynnowLoginResponse>(jsonResponse);

                    if (apiResponse.accessToken != null)
                    {
                        var requestUrlVirtual = "https://partners.paynnow.com/api/Payments/GetTransactionsreportnew";

                        var reqBodyVirtual = new GetUpiReportPaynnowAPIRequest
                        {
                            fromDate = fromDate,
                            toDate = toDate,
                            ttype = "8"  
                        };

                        string jsonPayloadForVirtual = JsonConvert.SerializeObject(reqBodyVirtual);

                        string jsonResponseForVirtual = utilFunction.PostMethod1(requestUrlVirtual, apiResponse.accessToken, jsonPayloadForVirtual);

                        var apiResponseForVirtual = JsonConvert.DeserializeObject<List<GetUpiReportAPIResponse>>(jsonResponseForVirtual);

                        if (apiResponseForVirtual != null && apiResponseForVirtual.Count() > 0)
                        {

                            foreach(var transaction in apiResponseForVirtual)
                            {
                                if (transaction.refid == virtualAccount)
                                {
                                    response.ResponseCode = "00";
                                    response.ResponseMessage = "SUCCESS";
                                    response.Response = transaction;

                                   await _OrderServices.updateOrderPaymentStatus(req.orderid, transaction.status);
                                }
                            }
                        }
                    }

                }
                return Ok(response);
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " EXCEPTION UPDATE ORDER PAYMENT " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                response.ResponseMessage = ex.Message;

            }
            return Ok(response);
        }

        [HttpPost]
        [Route("v1.0/addPaymentMethodToPosOrder")]
        public async Task<IActionResult> addPaymentMethodToPosOrderV1(AddPaymentMethodToPosOrderRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Failed", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {
                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _OrderServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];


                var spResObj = await _OrderServices.addPaymentMethodToPosOrderV1(req.orderid, req.paymentMethod);

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.First();
                    if (spResObj1.Id == "Y")
                    {
                        response.ResponseCode = "00";
                    }

                    response.ResponseMessage = spResObj1.Message;

                }
                return Ok(response);
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " addRestaurantRoom " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                response.ResponseMessage = ex.Message;

            }
            return Ok(response);
        }

        [HttpPost]
        [Route("v1.0/getPosPaymentMethods")]
        public async Task<IActionResult> getPosPaymentMethodsV1(GetRestaurantRoomsRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Failed", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {
                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _OrderServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];

                var spResObj = await _OrderServices.getPosPaymentMethodsV1(req.userid);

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
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "EXCEPTION GET BEST SELLING PRODUCTS v1.0 " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                response.ResponseMessage = ex.Message;

            }
            return Ok(response);
        }


        [HttpPost]
        [Route("v1.0/getPosOrderCustomizations")]
        public async Task<IActionResult> getPosOrderCustomizationsV1(GetRestaurantRoomsRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Failed", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {
                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _OrderServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];

                var spResObj = await _OrderServices.getPosOrderCustomizationsV1(req.userid);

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
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "EXCEPTION GET BEST SELLING PRODUCTS v1.0 " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                response.ResponseMessage = ex.Message;

            }
            return Ok(response);
        }


        [HttpPost]
        [Route("v1.0/cancelPosOrder")]
        public async Task<IActionResult> cancelPosOrderV1(CancelOrderRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Failed", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {
                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _OrderServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];


                var spResObj = await _OrderServices.cancelPosOrderV1(req.orderid, req.reason, req.platform);

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.First();
                    if (spResObj1.Id == "Y")
                    {
                        response.ResponseCode = "00";
                    }

                    response.ResponseMessage = spResObj1.Message;

                }
                return Ok(response);
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " cancelPosOrder " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                response.ResponseMessage = ex.Message;

            }
            return Ok(response);
        }

        [HttpPost]
        [Route("v1.0/addPrinter")]
        public async Task<IActionResult> addPrinterV1(AddPrinterRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Failed", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {
                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _OrderServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];


                var spResObj = await _OrderServices.addPrinterV1(req.userid, req.printerName, req.printerAlias);

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.First();
                    if (spResObj1.Id == "Y")
                    {
                        response.ResponseCode = "00";
                    }

                    response.ResponseMessage = spResObj1.Message;

                }
                return Ok(response);
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " addPrinter " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                response.ResponseMessage = ex.Message;

            }
            return Ok(response);
        }

        [HttpPost]
        [Route("v1.0/getPrinters")]
        public async Task<IActionResult> getPrintersV1(GetPrintersRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Failed", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {
                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _OrderServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];


                var spResObj = await _OrderServices.getPrintersV1(req.userid);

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
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " getPrinters " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                response.ResponseMessage = ex.Message;

            }
            return Ok(response);
        }

        [HttpPost]
        [Route("v1.0/addPrinterCodeToItem")]
        public async Task<IActionResult> addPrinterCodeToItemV1(AddPrinterCodeToItemRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Failed", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {
                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _OrderServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];


                var spResObj = await _OrderServices.addPrinterCodeToItemV1(req.userid, req.itemId, req.printerCode,req.printerAlias);

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.First();
                    if (spResObj1.Id == "Y")
                    {
                        response.ResponseCode = "00";
                    }

                    response.ResponseMessage = spResObj1.Message;

                }
                return Ok(response);
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " addPrinterCodeToItem " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                response.ResponseMessage = ex.Message;

            }
            return Ok(response);
        }

        [HttpPost]
        [Route("v1.0/updatePosDiscount")]
        public async Task<IActionResult> updatePosDiscountV1(UpdatePosDiscountV1Request req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Failed", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {
                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _OrderServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];


                var spResObj = await _OrderServices.updatePosDiscountV1(req.userid, req.discount, req.chargeType, req.orderType);

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.First();
                    if (spResObj1.Id == "Y")
                    {
                        response.ResponseCode = "00";
                    }

                    response.ResponseMessage = spResObj1.Message;

                }
                return Ok(response);
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " update Pos Discount " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                response.ResponseMessage = ex.Message;

            }
            return Ok(response);
        }

        [HttpPost]
        [Route("v1.0/deletePosDiscount")]
        public async Task<IActionResult> deletePosDiscountV1(DeletePosDiscountV1Request req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Failed", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {
                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _OrderServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];


                var spResObj = await _OrderServices.deletePosDiscountV1(req.userid, req.discountId);

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.First();
                    if (spResObj1.Id == "Y")
                    {
                        response.ResponseCode = "00";
                    }

                    response.ResponseMessage = spResObj1.Message;

                }
                return Ok(response);
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Delete Pos Discount " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                response.ResponseMessage = ex.Message;

            }
            return Ok(response);
        }

        [HttpPost]
        [Route("v1.0/Order/changeCustomer")]
        public async Task<IActionResult> changeCustomerOrderV1(ChangeCustomerOrderV1Request req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Failed", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {
                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _OrderServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];


                var spResObj = await _OrderServices.changeCustomerOrderV1(req.userid, req.orderId,req.custMobile,req.custName,req.platform);

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.First();
                    if (spResObj1.Id == "Y")
                    {
                        response.ResponseCode = "00";
                    }

                    response.ResponseMessage = spResObj1.Message;

                }
                return Ok(response);
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Change Customer" + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                response.ResponseMessage = ex.Message;

            }
            return Ok(response);
        }

        [HttpPost]
        [Route("v1.0/Pos/addPaymentMethodOption")]
        public async Task<IActionResult> addPaymentMethodOptionPosV1(AddPaymentMethodOptionPosV1Request req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Failed", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {
                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _OrderServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];


                var spResObj = await _OrderServices.addPaymentMethodOptionPosV1(req.userid, req.paymentMethod);

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.First();
                    if (spResObj1.Id == "Y")
                    {
                        response.ResponseCode = "00";
                    }

                    response.ResponseMessage = spResObj1.Message;

                }
                return Ok(response);
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Delete Pos Discount " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                response.ResponseMessage = ex.Message;

            }
            return Ok(response);
        }

        [HttpPost]
        [Route("v1.0/Pos/addCustomization")]
        public async Task<IActionResult> addCustomizationPosV1(AddCustomizationPosV1Request req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Failed", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {
                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _OrderServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];

                if(req.customizationType== "add-ons" || req.customizationType== "customize")
                {
                    var spResObj = await _OrderServices.addCustomizationPosV1(req.userid, req.customization, req.customizationType);

                    if (spResObj.Count() > 0)
                    {
                        var spResObj1 = spResObj.First();
                        if (spResObj1.Id == "Y")
                        {
                            response.ResponseCode = "00";
                        }

                        response.ResponseMessage = spResObj1.Message;

                    }
                }
                else
                {
                    response.ResponseMessage = "Invalid customization type. It should be either 'add-ons' or 'customize'.";
                }

                return Ok(response);
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Delete Pos Discount " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                response.ResponseMessage = ex.Message;

            }
            return Ok(response);
        }
        [HttpPost]
        [Route("v1.0/Pos/deletePaymentMethodOption")]
        public async Task<IActionResult> deletePaymentMethodOptionPosV1(DeletePaymentMethodOptionPosV1Request req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Failed", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {
                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _OrderServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];


                var spResObj = await _OrderServices.deletePaymentMethodOptionPosV1(req.userid, req.paymentMethodId);

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.First();
                    if (spResObj1.Id == "Y")
                    {
                        response.ResponseCode = "00";
                    }

                    response.ResponseMessage = spResObj1.Message;

                }
                return Ok(response);
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Delete Pos Discount " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                response.ResponseMessage = ex.Message;

            }
            return Ok(response);
        }
        
        [HttpPost]
        [Route("v1.0/Pos/deleteCustomization")]
        public async Task<IActionResult> deleteCustomizationPosV1(DeleteCustomizationPosV1Request req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Failed", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {
                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _OrderServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];

                var spResObj = await _OrderServices.deleteCustomizationPosV1(req.userid, req.customizationId);

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.First();
                    if (spResObj1.Id == "Y")
                    {
                        response.ResponseCode = "00";
                    }

                    response.ResponseMessage = spResObj1.Message;

                }

                return Ok(response);
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Delete Pos Discount " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                response.ResponseMessage = ex.Message;

            }
            return Ok(response);
        }

        [HttpPost]
        [Route("v1.0/getMediaGallery")]
        public async Task<IActionResult> getMediaGallaryV1(GetMediaGallaryRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "02", ResponseMessage = "Failed", Response = null };
            try
            {
                if (ModelState.IsValid)
                {
                    string authHeader = Request.Headers["Authorization"];
                    IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                    var authObj = await _OrderServices.authorization(authHeader, IpAddress);

                    if (authObj.Count() == 0 || authObj.First().Id.Contains("501"))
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

                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "REQUEST getMediaGallary " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));


                    var data = await _OrderServices.getMediaGalleryV1(req.userid, req.directory);
                    if (data.Count() > 0)
                    {
                        response.ResponseCode = "00";
                        response.ResponseMessage = "SUCCESS";
                        response.Response = data;
                    }
                    return Ok(response);

                }
                return BadRequest();
            }
            catch (Exception ex)
            {
                response.ResponseMessage = ex.Message;
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "EXCEPTION getMediaGallary " + " User ID: " + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));


            }
            return Ok(response);
        }


        [HttpPost]
        [Route("v1.0/getOrderReceiptDetails")]
        public async Task<IActionResult> getOrderReceiptDetailsV1(GetOrderReceiptDetailsRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "02", ResponseMessage = "Failed", Response = null };
            try
            {
                if (ModelState.IsValid)
                {
                    string authHeader = Request.Headers["Authorization"];
                    IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                    var authObj = await _OrderServices.authorization(authHeader, IpAddress);

                    if (authObj.Count() == 0 || authObj.First().Id.Contains("501"))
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

                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "REQUEST getOrderReceiptDetails " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));


                    var data = await _OrderServices.getReceiptDetailsV1(req.orderid, req.platform);
                    if (data.Count() > 0)
                    {

                        var data2 = await _OrderServices.getReceiptDetailsItemsV1(req.orderid, req.platform);
                        var items = data2.ToList();

                        GetOrderReceiptDetailsV1SPResponse util = data.First();

                        var receiptDetails = util.toReceiptDetails(items);
                        response.ResponseCode = "00";
                        response.ResponseMessage = "SUCCESS";
                        response.Response = receiptDetails;
                    }
                    return Ok(response);

                }
                return BadRequest();
            }
            catch (Exception ex)
            {
                response.ResponseMessage = ex.Message;
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "EXCEPTION getMediaGallary " + " User ID: " + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));


            }
            return Ok(response);
        }

        [HttpPost]
        [Route("v1.0/sendWhatsappReceipt")]
        public async Task<IActionResult> sendWhatsappReceiptV1(GetOrderReceiptDetailsRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "02", ResponseMessage = "Failed", Response = null };
            try
            {
                if (ModelState.IsValid)
                {
                    string authHeader = Request.Headers["Authorization"];
                    IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                    var authObj = await _OrderServices.authorization(authHeader, IpAddress);

                    if (authObj.Count() == 0 || authObj.First().Id.Contains("501"))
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

                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "REQUEST SEND WHATSAPP RECEIPT " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));


                    var data = await _OrderServices.getReceiptDetailsV1(req.orderid, req.platform);
                    if (data.Count() > 0)
                    {
                        GetOrderReceiptDetailsV1SPResponse util = data.First();
                        var data2 = await _OrderServices.getReceiptDetailsItemsV1(req.orderid, req.platform);
                        var items = data2.ToList();

                        GetOrderReceiptDetailsV1SPResponse util2 = new GetOrderReceiptDetailsV1SPResponse();

                        var apiRequest = util2.toSendReceiptDetails(util, items);

                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "REQUEST GENERATE WHATSAPP RECEIPT " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(apiRequest));


                        UtilFunction utilFunction = new UtilFunction();

                        var payload = JsonConvert.SerializeObject(apiRequest);

                        var apiResponse = utilFunction.PostMethod("https://bumppy.in/anlook/api/v1/generateReceiptImage.php", "", payload);

                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "RESPONSE GENERATE WHATSAPP RECEIPT " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse);


                        var apiResponseDecoded = JsonConvert.DeserializeObject<SendWhatsappReceiptAPIResponse>(apiResponse);

                        if(apiResponseDecoded.image_url!= null && apiResponseDecoded.image_url!= "")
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
                    return Ok(response);

                }
                return BadRequest();
            }
            catch (Exception ex)
            {
                response.ResponseMessage = ex.Message;
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "EXCEPTION getMediaGallary " + " User ID: " + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));


            }
            return Ok(response);
        }

        [HttpPost]
        [Route("v1.0/insertImageGallery")]
        public async Task<IActionResult> insertImageGalleryV1(InsertImageGalleryRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "02", ResponseMessage = "Failed", Response = null };
            try
            {
                if (ModelState.IsValid)
                {
                    string authHeader = Request.Headers["Authorization"];
                    IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                    var authObj = await _OrderServices.authorization(authHeader, IpAddress);

                    if (authObj.Count() == 0 || authObj.First().Id.Contains("501"))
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

                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "REQUEST insertImageGalleryV1 " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                    var data = await _OrderServices.insertImageGalleryV1(req.userId, req.fileName, req.fileCode, req.parentId, req.fileUrl, req.fileType);
                    if (data.Count() > 0)
                    {
                        response.ResponseCode = "00";
                        response.ResponseMessage = "SUCCESS";
                        response.Response = data;
                    }
                    else
                    {
                        response.ResponseCode = "01";
                        response.ResponseMessage = "Failed";
                        response.Response = null;
                    }

                    return Ok(response);
                }
                return BadRequest();
            }
            catch (Exception ex)
            {
                response.ResponseMessage = ex.Message;
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "EXCEPTION insertImageGalleryV1 " + " User ID: " + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok(response);
        }

        [HttpPost]
        [Route("v1.0/updateImageGallery")]
        public async Task<IActionResult> updateImageGalleryV1(UpdateImageGalleryRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "02", ResponseMessage = "Failed", Response = null };
            try
            {
                if (ModelState.IsValid)
                {
                    string authHeader = Request.Headers["Authorization"];
                    IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                    var authObj = await _OrderServices.authorization(authHeader, IpAddress);

                    if (authObj.Count() == 0 || authObj.First().Id.Contains("501"))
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
                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "REQUEST updateImageGalleryV1 " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                    var data = await _OrderServices.updateImageGalleryV1(req.userId, req.fileCode);
                    if (data.Count() > 0)
                    {
                        response.ResponseCode = "00";
                        response.ResponseMessage = "SUCCESS";
                        response.Response = data;
                    }
                    else
                    {
                        response.ResponseCode = "01";
                        response.ResponseMessage = "Failed";
                        response.Response = null;
                    }

                    return Ok(response);
                }
                return BadRequest();
            }
            catch (Exception ex)
            {
                response.ResponseMessage = ex.Message;
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "EXCEPTION updateImageGalleryV1 " + " User ID: " + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok(response);
        }

    }
}







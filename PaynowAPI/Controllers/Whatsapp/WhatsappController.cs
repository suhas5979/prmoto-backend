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
using Response = PaynowAPI.Objects.Response.Whatsapp.Response;
using PaynowAPI.Objects.Request.Order;
using PaynowAPI.Objects.Response.Order;
using System.Text.Json;
using PaynowAPI.Objects.Request.Meta;
using PaynowAPI.Objects.Request.Admin;
using PaynowAPI.Objects.Response.Admin;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc.ApiExplorer;
using PaynowAPI.Objects.Response.Template;
using PaynowAPI.Objects.Request.Delivery;
using PaynowAPI.Objects.Response.Delivery;
using PaynowAPI.BusinessService.Interfaces.Order;

namespace PaynowAPI.Controllers.Email
{
    [Route("api/[controller]")]
    [ApiController]
    public class WhatsappController : ControllerBase
    {
        public readonly IWhatsapp _WhatsappServices;
        public readonly IOrder _OrderServices;
        private readonly WebSocketManager _webSocketManager;
        string controllerName = string.Empty;
        string IpAddress = string.Empty;
        private IHttpContextAccessor _accessor;
        private readonly IOptions<ConfigKeys> _configKeys;

        // private string applicationBaseUrl = "https://uat.anlook.com";
        // private string applicationBaseUrl = "https://payin.shreedevs.com";
        private string applicationBaseUrl = "https://api.anlook.com";

        public UtilFunction utilFunction = new UtilFunction();
        public WhatsappController(IWhatsapp NotificationServices, IOrder OrderServices, WebSocketManager webSocketManager, IHttpContextAccessor accessor, IOptions<ConfigKeys> configKeys)
        {
            this._WhatsappServices = NotificationServices;
            this._OrderServices = OrderServices;
            this._webSocketManager = webSocketManager;
            this._accessor = accessor;
            this._configKeys = configKeys;
        }

        [HttpPost]
        [Route("websocketTest")]
        public async Task<IActionResult> websocketTest(WebsocketTestRequest req)
        {
            Response response = new Response { ResponseCode = "01", ResponseMessage = "Failed" };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {
                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Auth oAuth 1 " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                var userName = User.Identity?.Name;

                if (req == null || string.IsNullOrEmpty(req.roomId))
                {
                    return BadRequest("Invalid request.");
                }

                await _webSocketManager.SendMessageToRoom(req.roomId, "System", req.message);

                response.ResponseCode = "00";
                response.ResponseMessage = "Message Send Successfully";

                return Ok(response);
            }
            catch (Exception ex)
            {
                response.ResponseMessage = ex.Message;
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Auth oAuth 5 " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok(response);
        }

        [HttpPost]
        [Route("addWhatsappCredentials")]
        public async Task<IActionResult> addWhatsappCredentials(AddWhatsappCredentialsRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Credentials Not Added", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {
                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Auth oAuth 1 " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                var userName = User.Identity?.Name;

                var spResObj = await _WhatsappServices.addWhatsappCredentials(req);

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.First();

                    if (spResObj1.Id == "Y")
                    {

                        response.ResponseCode = "00";
                        response.ResponseMessage = spResObj1.Message;
                        response.Response = spResObj1;
                    }
                }

                return Ok(response);
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Auth oAuth 5 " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok();
        }

        [HttpPost]
        [Route("getWhatsappCredentials")]
        public async Task<IActionResult> getWhatsappCredentials(GetWhatsappCredentialsRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Credentials Not Added", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {
                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Auth oAuth 1 " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                var userName = User.Identity?.Name;
                var spResObj = await _WhatsappServices.getWhatsappCredentials(req.userid, req.secret);

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.First();

                    if (spResObj1.Id == "Y")
                    {

                        response.ResponseCode = "00";
                        response.ResponseMessage = "Template Created Successfully";
                        response.Response = spResObj1;
                    }
                }
                return Ok(response);
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Auth oAuth 5 " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok();
        }

        [HttpPost]
        [Route("v1.0/getWhatsappNumbers")]
        public async Task<IActionResult> getWhatsappNumbers(GetWhatsappNumbersRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Credentials Not Added", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {
                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Auth oAuth 1 " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                var userName = User.Identity?.Name;
                var spResObj = await _WhatsappServices.getWhatsappCredentialsV1(req.userid, req.secret);

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.ToList();

                    var mobileNumbers = spResObj1.Select(m =>new GetWhatsappMobileNumbersResponse
                    {
                        phone_no_id = m.phone_no_id,
                        status = m.status,
                        phone_no = m.phone_no
                    }).ToList();

                    response.ResponseCode = "00";
                    response.ResponseMessage = "SUCCESS";
                    response.Response = mobileNumbers;
                }
                return Ok(response);
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Auth oAuth 5 " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok();
        }

        [HttpPost]
        [Route("executeTemplate")]
        public async Task<IActionResult> executeTemplate(WhatsappExecuteTemplateRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Message Not Sent", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
            
            try
            {
                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Auth executeTemplate " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                var userName = User.Identity?.Name;


                var spCredentialsObj = await _WhatsappServices.getWhatsappCredentials(req.userid, req.secret);

                // CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Auth Credentials " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(spCredentialsObj));

                if (spCredentialsObj.Count() > 0)
                {

                    var spResObj1 = spCredentialsObj.First();

                    if (spResObj1.Id == "Y")
                    {
                        //  https://graph.facebook.com/v17.0/114303904624110/messages
                        var requestUrl = "https://graph.facebook.com/v17.0/" + spResObj1.phone_no_id + "/messages";
                        var sendGridToken = spResObj1.token;
                        var phoneNumberId = spResObj1.phone_no_id;
                        var whatsappBusinessId = spResObj1.business_acc_id;

                        // CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " EXECUTE TEMPLATE META RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n " + requestUrl);



                        // var requestUrl = "https://graph.facebook.com/v17.0/114303904624110/messages";
                        // var sendGridTok5en = "EAASd5vCLwsMBO6zJf9jQv8YXJW8M7gw82OWXQWZA8bSZBLPULhKChbqYweYZASSUFUZAkUWYwbmAVP3gJVlmnMIkozmxs2j2vH0qn9AFl8mlcHltTA3ycOMeDAkG2skZCNuZBJY4dtDUvhI9QcTWqBNRXO7X6TpK5kc0n58yA6H0biAcLEaZAxvFQf5OG2CbFQ6pygpHlwZAI9nIGuVpWqsDZArTpoV9mvAHpy3lFFZAkZD";

                        var utilFunction = new WhatsappUtils();

                        string format = "";
                        if(req.format!= null && req.format != "")
                        {
                            format = req.format;
                        }

                        var apiResponse = utilFunction.executeWhatsappTemplateV1(requestUrl, sendGridToken, req.templateName, contacts: req.contacts, parameters: req.bodyParams, req.headerParams, req.languageCode, format);

                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " EXECUTE TEMPLATE META RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n " + apiResponse);

                        var responseObj = JsonConvert.DeserializeObject<ExecuteTemplateApiResponse>(apiResponse);

                        if (responseObj.messages != null && responseObj.messages.Count() > 0    && responseObj.messages[0].message_status == "accepted")
                        {
                            response.ResponseCode = "00";
                            response.ResponseMessage = "Message Sent Successfully";
                            var execute_type = "MESSAGE";
                            var campaignId = "";
                            if (req.execute_type != "")
                            {
                                execute_type = "CAMPAIGN";
                                campaignId = req.execute_type;
                            }

                            var saveMessage =  await _WhatsappServices.insertWhatsappLogs(req.userid, responseObj.contacts[0].wa_id, responseObj.messages[0].message_status, responseObj.messages[0].id, responseObj.messaging_product, execute_type, campaignId, req.templateName, responseObj.messages[0].message_status,"","", whatsappBusinessId,phoneNumberId);
                            // template conversation
                            try
                            {
                                var saveConversationDbResponse = await _WhatsappServices.insertWhatsappConversationV3(spResObj1.phone_no_id, req.contacts[0], req.templateName, responseObj.messages[0].id, "1", "template", "");

                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " SAVE CONVERSATION EXECUTE TEMPLATE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(saveConversationDbResponse));
                            }
                            catch (Exception ex2)
                            {
                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " EXCEPTION EXECUTE TEMPLATE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex2.ToString()));
                            }
                            
                        }
                        else if(responseObj.error != null)
                        {
                            string errorMessage = "", errorCode = "";
                            errorMessage = responseObj.error.message;
                            errorCode = Convert.ToString(responseObj.error.code);
                            response.ResponseCode = "02";
                            response.ResponseMessage = errorMessage;
                            var execute_type = "MESSAGE";
                            var campaignId = "";
                            if (req.execute_type != "")
                            {
                                execute_type = "CAMPAIGN";
                                campaignId = req.execute_type;
                            }
                            var saveMessage = await _WhatsappServices.insertWhatsappLogs(req.userid, req.contacts[0], "failed", "", "whatsapp", execute_type, campaignId, req.templateName, "failed",errorMessage , errorCode, whatsappBusinessId, phoneNumberId);

                         
                        }
                        response.Response = responseObj;
                    }

                }

                return Ok(response);
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " EXCEPTION EXECUTE TEMPLATE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                response.ResponseMessage = ex.Message;
                response.ResponseCode = "03";
            }
            return Ok(response);
        }

        [HttpPost]
        [Route("createTemplate")]
        public async Task<IActionResult> createTemplate(CreateWhatsappTemplateRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Template Not Created", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
            try
            {
                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " createTemplate " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                var userName = User.Identity?.Name;


                var spResObj = await _WhatsappServices.getWhatsappCredentials(req.userid, req.secret);

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.First();

                    if (spResObj1.Id == "Y")
                    {

                        var requestUrl = "https://graph.facebook.com/v17.0/"+ spResObj1.business_acc_id + "/message_templates";
                        var sendGridToken = spResObj1.token;

                        var apiRequest = new CreateWhatsappTemplateAPIRequest { 
                            category = req.category,
                            components = req.components , 
                            language = req.language , 
                            name = req.name
                        };

                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " CREATE TEMPLATE URL " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + requestUrl);


                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " createTemplate " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(apiRequest));


                        var payload = JsonConvert.SerializeObject(apiRequest);
                        var utilFunction = new WhatsappUtils();
                        var apiResponse = utilFunction.createWhatsappTemplate(requestUrl, sendGridToken, payload);

                        var apiResponseDecoded = JsonConvert.DeserializeObject<CreateTemplateAPIResponse>(apiResponse);

                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " createTemplate " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(apiResponse));

                        if(apiResponseDecoded.error!= null)
                        {
                            response.ResponseCode = "01";
                            response.ResponseMessage = apiResponseDecoded.error.error_user_msg;
                        }
                        else
                        {
                            response.ResponseCode = "00";
                            response.ResponseMessage = "Template Created Successfully";
                            response.Response = apiResponseDecoded;
                        }

                        
                    }
                }



              

                return Ok(response);
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Auth oAuth 5 " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok();
        }

        [HttpPost]
        [Route("v1.0/createTemplate")]
        public async Task<IActionResult> createTemplateV1(CreateWhatsappTemplateV1Request req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Template Not Created", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
            try
            {
                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " createTemplate " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                var userName = User.Identity?.Name;


                var spResObj = await _WhatsappServices.getWhatsappCredentialsV2(req.userid, req.phoneNumberId);

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.First();

                    if (spResObj1.Id == "Y")
                    {

                        var requestUrl = "https://graph.facebook.com/v17.0/" + spResObj1.business_acc_id + "/message_templates";
                        var sendGridToken = spResObj1.token;

                        var apiRequest = new CreateWhatsappTemplateAPIRequest
                        {
                            category = req.category,
                            components = req.components,
                            language = req.language,
                            name = req.name
                        };

                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " CREATE TEMPLATE URL " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + requestUrl);


                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " createTemplate " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(apiRequest));


                        var payload = JsonConvert.SerializeObject(apiRequest);
                        var utilFunction = new WhatsappUtils();
                        var apiResponse = utilFunction.createWhatsappTemplate(requestUrl, sendGridToken, payload);

                        var apiResponseDecoded = JsonConvert.DeserializeObject<CreateTemplateAPIResponse>(apiResponse);

                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " createTemplate " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(apiResponse));

                        if (apiResponseDecoded.error != null)
                        {
                            response.ResponseCode = "01";
                            response.ResponseMessage = apiResponseDecoded.error.error_user_msg;
                        }
                        else
                        {
                            response.ResponseCode = "00";
                            response.ResponseMessage = "Template Created Successfully";
                            response.Response = apiResponseDecoded;
                        }


                    }
                }





                return Ok(response);
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Auth oAuth 5 " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok();
        }

        [HttpPost]
        [Route("createImageTemplate")]
        public async Task<IActionResult> createImageTemplate(CreateWhatsappImageTemplateRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Template Not Created", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
            try
            {
                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " createTemplate " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                var userName = User.Identity?.Name;


                var spResObj = await _WhatsappServices.getWhatsappCredentials(req.userid, req.secret);

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.First();


                    // var requestUrl1 = "https://graph.facebook.com/v20.0/" + spResObj1.app_id + "/uploads?file_length=250000&file_type=image/png&file_name=image&access_token=" + spResObj1.token;
                    var requestUrl1 = "https://graph.facebook.com/v20.0/" + spResObj1.app_id + "/uploads?file_type=image/png&file_name=image&access_token=" + spResObj1.token;

                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Whatsapp CreateImageTemplate1 Url " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + requestUrl1);



                    var utilFunction = new WhatsappUtils();
                    var apiStep1Response = utilFunction.createWhatsappImageTemplate1(requestUrl1, spResObj1.token);

                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Whatsapp CreateImageTemplate1 Response " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiStep1Response );


                    var decodedStep1Response = JsonConvert.DeserializeObject<CreateImageTemplateStep1MetaResponse>(apiStep1Response);

                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Whatsapp CreateImageTemplate " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(decodedStep1Response));


                    if (decodedStep1Response.id.Length > 0)
                    {
                        var requestUrl2 = "https://graph.facebook.com/v20.0/" + decodedStep1Response.id;

                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Whatsapp CreateImageTemplate2 Url " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(requestUrl2));


                        var apiStep2Response = utilFunction.createWhatsappImageTemplate2(requestUrl2, spResObj1.token,req.image);

                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Whatsapp CreateImageTemplate " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiStep2Response);


                        var decodedStep2Response = JsonConvert.DeserializeObject<CreateImageTemplateStep2MetaResponse>(apiStep2Response);

                        if (decodedStep2Response.h!= null && decodedStep2Response.h.Length >0)
                        {

                            var requestUrl = "https://graph.facebook.com/v17.0/" + spResObj1.business_acc_id + "/message_templates";
                            var sendGridToken = spResObj1.token;
                            req.components.Add(new CreateWhatsappImageTemplateComponentAPI
                            {
                                example = new CreateWhatsappImageTemplateExampleAPI { header_handle = new List<string> { decodedStep2Response.h } } ,
                                format = "image",
                                type = "header"
                            });
                            var apiRequest = new CreateWhatsappTemplateAPIRequest
                            {
                                category = req.category,
                                components = req.components,
                                language = req.language,
                                name = req.name
                            };

                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " CREATE Image TEMPLATE URL " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + requestUrl);


                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " create Image Template " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(apiRequest));


                            var payload = JsonConvert.SerializeObject(apiRequest);
                            var apiResponse = utilFunction.createWhatsappTemplate(requestUrl, sendGridToken, payload);

                            var apiResponseDecoded = JsonConvert.DeserializeObject<CreateTemplateAPIResponse>(apiResponse);

                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " create Image Template " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(apiResponse));


                            response.ResponseCode = "00";
                            response.ResponseMessage = "Image Template Created Successfully";
                            response.Response = apiResponseDecoded;
                        }

                    }
                }





                return Ok(response);
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Auth oAuth 5 " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok();
        }

        [HttpPost]
        [Route("v1.0/createImageTemplate")]
        public async Task<IActionResult> createImageTemplateV1(CreateWhatsappImageTemplateV1Request req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Template Not Created", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
            try
            {
                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " createTemplate " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                var userName = User.Identity?.Name;


                var spResObj = await _WhatsappServices.getWhatsappCredentialsV2(req.userid, req.phoneNumberId);

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.First();


                    // var requestUrl1 = "https://graph.facebook.com/v20.0/" + spResObj1.app_id + "/uploads?file_length=250000&file_type=image/png&file_name=image&access_token=" + spResObj1.token;
                    var requestUrl1 = "https://graph.facebook.com/v20.0/" + spResObj1.app_id + "/uploads?file_type=image/png&file_name=image&access_token=" + spResObj1.token;

                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Whatsapp CreateImageTemplate1 Url " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + requestUrl1);



                    var utilFunction = new WhatsappUtils();
                    var apiStep1Response = utilFunction.createWhatsappImageTemplate1(requestUrl1, spResObj1.token);

                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Whatsapp CreateImageTemplate1 Response " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiStep1Response);


                    var decodedStep1Response = JsonConvert.DeserializeObject<CreateImageTemplateStep1MetaResponse>(apiStep1Response);

                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Whatsapp CreateImageTemplate " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(decodedStep1Response));


                    if (decodedStep1Response.id.Length > 0)
                    {
                        var requestUrl2 = "https://graph.facebook.com/v20.0/" + decodedStep1Response.id;

                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Whatsapp CreateImageTemplate2 Url " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(requestUrl2));


                        var apiStep2Response = utilFunction.createWhatsappImageTemplate2(requestUrl2, spResObj1.token, req.image);

                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Whatsapp CreateImageTemplate " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiStep2Response);


                        var decodedStep2Response = JsonConvert.DeserializeObject<CreateImageTemplateStep2MetaResponse>(apiStep2Response);

                        if (decodedStep2Response.h != null && decodedStep2Response.h.Length > 0)
                        {

                            var requestUrl = "https://graph.facebook.com/v17.0/" + spResObj1.business_acc_id + "/message_templates";
                            var sendGridToken = spResObj1.token;
                            req.components.Add(new CreateWhatsappImageTemplateComponentAPI
                            {
                                example = new CreateWhatsappImageTemplateExampleAPI { header_handle = new List<string> { decodedStep2Response.h } },
                                format = "image",
                                type = "header"
                            });
                            var apiRequest = new CreateWhatsappTemplateAPIRequest
                            {
                                category = req.category,
                                components = req.components,
                                language = req.language,
                                name = req.name
                            };

                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " CREATE Image TEMPLATE URL " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + requestUrl);


                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " create Image Template " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(apiRequest));


                            var payload = JsonConvert.SerializeObject(apiRequest);
                            var apiResponse = utilFunction.createWhatsappTemplate(requestUrl, sendGridToken, payload);

                            var apiResponseDecoded = JsonConvert.DeserializeObject<CreateTemplateAPIResponse>(apiResponse);

                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " create Image Template " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(apiResponse));


                            response.ResponseCode = "00";
                            response.ResponseMessage = "Image Template Created Successfully";
                            response.Response = apiResponseDecoded;
                        }

                    }
                }





                return Ok(response);
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Auth oAuth 5 " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok();
        }

        [HttpPost]
        [Route("v1.0/createVideoTemplate")]
        public async Task<IActionResult> createVideoTemplateV1(CreateWhatsappVideoTemplateV1Request req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Template Not Created", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
            try
            {
                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " createTemplate " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                var userName = User.Identity?.Name;


                var spResObj = await _WhatsappServices.getWhatsappCredentialsV2(req.userid, req.phoneNumberId);

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.First();


                    // var requestUrl1 = "https://graph.facebook.com/v20.0/" + spResObj1.app_id + "/uploads?file_length=2500000&file_type=video/mp4&file_name=video&access_token=" + spResObj1.token;
                    var requestUrl1 = "https://graph.facebook.com/v20.0/" + spResObj1.app_id + "/uploads?file_type=video/mp4&file_name=video&access_token=" + spResObj1.token;

                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " CREATE VIDEO TEMPLATE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + requestUrl1);



                    var utilFunction = new WhatsappUtils();
                    var apiStep1Response = utilFunction.createWhatsappImageTemplate1(requestUrl1, spResObj1.token);

                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " CREATE VIDEO TEMPLATE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiStep1Response);


                    var decodedStep1Response = JsonConvert.DeserializeObject<CreateImageTemplateStep1MetaResponse>(apiStep1Response);

                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " CREATE VIDEO TEMPLATE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(decodedStep1Response));


                    if (decodedStep1Response.id.Length > 0)
                    {
                        var requestUrl2 = "https://graph.facebook.com/v20.0/" + decodedStep1Response.id;

                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " CREATE VIDEO TEMPLATE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(requestUrl2));


                        var apiStep2Response = utilFunction.createWhatsappImageTemplate2(requestUrl2, spResObj1.token, req.video,"video/mp4");

                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " CREATE VIDEO TEMPLATE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiStep2Response);


                        var decodedStep2Response = JsonConvert.DeserializeObject<CreateImageTemplateStep2MetaResponse>(apiStep2Response);

                        if (decodedStep2Response.h != null && decodedStep2Response.h.Length > 0)
                        {

                            var requestUrl = "https://graph.facebook.com/v17.0/" + spResObj1.business_acc_id + "/message_templates";
                            var sendGridToken = spResObj1.token;
                            req.components.Add(new CreateWhatsappImageTemplateComponentAPI
                            {
                                example = new CreateWhatsappImageTemplateExampleAPI { header_handle = new List<string> { decodedStep2Response.h } },
                                format = "video",
                                type = "header"
                            });
                            var apiRequest = new CreateWhatsappTemplateAPIRequest
                            {
                                category = req.category,
                                components = req.components,
                                language = req.language,
                                name = req.name
                            };

                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " CREATE VIDEO TEMPLATE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + requestUrl);


                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " CREATE VIDEO TEMPLATE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(apiRequest));


                            var payload = JsonConvert.SerializeObject(apiRequest);
                            var apiResponse = utilFunction.createWhatsappTemplate(requestUrl, sendGridToken, payload);

                            var apiResponseDecoded = JsonConvert.DeserializeObject<CreateTemplateAPIResponse>(apiResponse);

                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " CREATE VIDEO TEMPLATE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(apiResponse));


                            response.ResponseCode = "00";
                            response.ResponseMessage = "Video Template Created Successfully";
                            response.Response = apiResponseDecoded;
                        }
                        else if(decodedStep2Response.debug_info != null)
                        {
                            string errorMessage = "Issue While Uploading File";
                            response.ResponseMessage = decodedStep2Response.debug_info.message;
                            response.Response = decodedStep2Response.debug_info;
                        }

                    }
                    else if (decodedStep1Response.debug_info != null)
                    {
                        string errorMessage = "Issue While Uploading File";
                        response.ResponseMessage = decodedStep1Response.debug_info.message;
                        response.Response = decodedStep1Response.debug_info;
                    }
                }





                return Ok(response);
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " EXCEPTION CREATE VIDEO TEMPLATE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok(response);
        }

        [HttpPost]
        [Route("v1.0/createMediaTemplate")]
        public async Task<IActionResult> createMediaTemplateV1(CreateWhatsappMediaTemplateV1Request req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Template Not Created", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
            try
            {
                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " createTemplate " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                var userName = User.Identity?.Name;


                var spResObj = await _WhatsappServices.getWhatsappCredentialsV2(req.userid, req.phoneNumberId);

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.First();

                    var mediaType = "";
                    var format = "";
                    var fileLegth = "";
                    if (req.mediaType == "image")
                    {
                        mediaType = "image/png";
                        format = "image";
                        fileLegth = "250000";
                    }
                    else if (req.mediaType == "video")
                    {
                        mediaType = "video/mp4";
                        format = "video";
                        fileLegth = "2500000";
                    }
                    else if (req.mediaType == "document")
                    {
                        mediaType = "application/pdf";
                        format = "document";
                        fileLegth = "1000000";
                    }
                    var requestUrl1 = "https://graph.facebook.com/v20.0/" + spResObj1.app_id + "/uploads?file_length=" + fileLegth + "&file_type=" + mediaType + "&file_name=" + req.mediaType + "&access_token=" + spResObj1.token;

                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " CREATE VIDEO TEMPLATE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + requestUrl1);



                    var utilFunction = new WhatsappUtils();
                    var apiStep1Response = utilFunction.createWhatsappImageTemplate1(requestUrl1, spResObj1.token);

                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " CREATE VIDEO TEMPLATE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiStep1Response);


                    var decodedStep1Response = JsonConvert.DeserializeObject<CreateImageTemplateStep1MetaResponse>(apiStep1Response);

                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " CREATE VIDEO TEMPLATE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(decodedStep1Response));


                    if (decodedStep1Response.id.Length > 0)
                    {
                        var requestUrl2 = "https://graph.facebook.com/v20.0/" + decodedStep1Response.id;

                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " CREATE VIDEO TEMPLATE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(requestUrl2));


                        var apiStep2Response = utilFunction.createWhatsappImageTemplate2(requestUrl2, spResObj1.token, req.media, mediaType);

                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " CREATE VIDEO TEMPLATE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiStep2Response);


                        var decodedStep2Response = JsonConvert.DeserializeObject<CreateImageTemplateStep2MetaResponse>(apiStep2Response);

                        if (decodedStep2Response.h != null && decodedStep2Response.h.Length > 0)
                        {

                            var requestUrl = "https://graph.facebook.com/v17.0/" + spResObj1.business_acc_id + "/message_templates";
                            var sendGridToken = spResObj1.token;
                            req.components.Add(new CreateWhatsappImageTemplateComponentAPI
                            {
                                example = new CreateWhatsappImageTemplateExampleAPI { header_handle = new List<string> { decodedStep2Response.h } },
                                format = format,
                                type = "header"
                            });
                            var apiRequest = new CreateWhatsappTemplateAPIRequest
                            {
                                category = req.category,
                                components = req.components,
                                language = req.language,
                                name = req.name
                            };

                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " CREATE VIDEO TEMPLATE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + requestUrl);


                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " CREATE VIDEO TEMPLATE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(apiRequest));


                            var payload = JsonConvert.SerializeObject(apiRequest);
                            var apiResponse = utilFunction.createWhatsappTemplate(requestUrl, sendGridToken, payload);

                            var apiResponseDecoded = JsonConvert.DeserializeObject<CreateTemplateAPIResponse>(apiResponse);

                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " CREATE VIDEO TEMPLATE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(apiResponse));


                            response.ResponseCode = "00";
                            response.ResponseMessage = "Video Template Created Successfully";
                            response.Response = apiResponseDecoded;
                        }

                    }
                }





                return Ok(response);
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " EXCEPTION CREATE VIDEO TEMPLATE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok(response);
        }

        [HttpPost]
        [Route("v1.0/createDocumentTemplate")]
        public async Task<IActionResult> createDocumentTemplateV1(CreateWhatsappDocumentTemplateV1Request req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Template Not Created", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
            try
            {
                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " createTemplate " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                var userName = User.Identity?.Name;


                var spResObj = await _WhatsappServices.getWhatsappCredentialsV2(req.userid, req.phoneNumberId);

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.First();

                    var mediaType = "";
                    var format = "";
                    var fileLegth = "";
                    mediaType = "application/pdf";
                    format = "document";
                    fileLegth = "1000000";

                    // var requestUrl1 = "https://graph.facebook.com/v20.0/" + spResObj1.app_id + "/uploads?file_length="+fileLegth+"&file_type="+mediaType+"&file_name=document"+"&access_token=" + spResObj1.token;
                    var requestUrl1 = "https://graph.facebook.com/v20.0/" + spResObj1.app_id + "/uploads?"+"&file_type="+mediaType+"&file_name=document"+"&access_token=" + spResObj1.token;

                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " CREATE VIDEO TEMPLATE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + requestUrl1);



                    var utilFunction = new WhatsappUtils();
                    var apiStep1Response = utilFunction.createWhatsappImageTemplate1(requestUrl1, spResObj1.token);

                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " CREATE VIDEO TEMPLATE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiStep1Response);


                    var decodedStep1Response = JsonConvert.DeserializeObject<CreateImageTemplateStep1MetaResponse>(apiStep1Response);

                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " CREATE VIDEO TEMPLATE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(decodedStep1Response));


                    if (decodedStep1Response.id.Length > 0)
                    {
                        var requestUrl2 = "https://graph.facebook.com/v20.0/" + decodedStep1Response.id;

                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " CREATE VIDEO TEMPLATE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(requestUrl2));


                        var apiStep2Response = utilFunction.createWhatsappImageTemplate2(requestUrl2, spResObj1.token, req.document, mediaType);

                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " CREATE VIDEO TEMPLATE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiStep2Response);


                        var decodedStep2Response = JsonConvert.DeserializeObject<CreateImageTemplateStep2MetaResponse>(apiStep2Response);

                        if (decodedStep2Response.h != null && decodedStep2Response.h.Length > 0)
                        {

                            var requestUrl = "https://graph.facebook.com/v17.0/" + spResObj1.business_acc_id + "/message_templates";
                            var sendGridToken = spResObj1.token;
                            req.components.Add(new CreateWhatsappImageTemplateComponentAPI
                            {
                                example = new CreateWhatsappImageTemplateExampleAPI { header_handle = new List<string> { decodedStep2Response.h } },
                                format = format,
                                type = "header"
                            });
                            var apiRequest = new CreateWhatsappTemplateAPIRequest
                            {
                                category = req.category,
                                components = req.components,
                                language = req.language,
                                name = req.name
                            };

                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " CREATE VIDEO TEMPLATE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + requestUrl);


                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " CREATE VIDEO TEMPLATE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(apiRequest));


                            var payload = JsonConvert.SerializeObject(apiRequest);
                            var apiResponse = utilFunction.createWhatsappTemplate(requestUrl, sendGridToken, payload);

                            var apiResponseDecoded = JsonConvert.DeserializeObject<CreateTemplateAPIResponse>(apiResponse);

                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " CREATE VIDEO TEMPLATE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(apiResponse));


                            response.ResponseCode = "00";
                            response.ResponseMessage = "Video Template Created Successfully";
                            response.Response = apiResponseDecoded;
                        }

                    }
                }





                return Ok(response);
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " EXCEPTION CREATE VIDEO TEMPLATE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok(response);
        }

        [HttpPost]
        [Route("editTemplate")]
        public async Task<IActionResult> editTemplate(EditTemplateRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Template Not Created", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
            try
            {
                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Auth oAuth 1 " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                var userName = User.Identity?.Name;


                var spResObj = await _WhatsappServices.getWhatsappCredentials(req.userid, req.secret);

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.First();

                    if (spResObj1.Id == "Y")
                    {

                        var apiRequest = new EditTemplateMetaRequest
                        {
                            components = req.components,category = req.category ,language = req.language , name = req.name
                        };

                        //var requestUrl = "https://graph.facebook.com/v17.0/" + spResObj1.business_acc_id + "/message_templates";
                        var requestUrl = "https://graph.facebook.com/v17.0/" + req.templateId + "";
                        var sendGridToken = spResObj1.token;

                        var payload = JsonConvert.SerializeObject(apiRequest);
                        var utilFunction = new WhatsappUtils();
                        var apiResponse = utilFunction.editWhatsappTemplate(requestUrl, sendGridToken, payload);

                        response.ResponseCode = "00";
                        response.ResponseMessage = "Template Edited Successfully";
                        response.Response = apiResponse;
                    }
                }





                return Ok(response);
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Auth oAuth 5 " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok();
        }

        [HttpPost]
        [Route("getTemplates")]
        public async Task<IActionResult> getTemplates(GetTemplatesRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Templates Not Found", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
            try
            {
                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var userName = User.Identity?.Name;


                var spResObj = await _WhatsappServices.getWhatsappCredentials(req.userid , req.secret);

                if(spResObj.Count() >0)
                {
                    var spResObj1 = spResObj.First();

                    if(spResObj1.Id == "Y")
                    {
                        var requestUrl = "https://graph.facebook.com/v17.0/"+ spResObj1 .business_acc_id + "/message_templates";
                        var sendGridToken = spResObj1.token;

                        var utilFunction = new WhatsappUtils();
                        var apiResponse = utilFunction.whatsappTemplates(requestUrl, sendGridToken);

                        var templatesResponse = JsonConvert.DeserializeObject<GetTemplatesApiResponse>(apiResponse);

                        response.ResponseCode = "00";
                        response.ResponseMessage = "Templates Fetched Successfully";
                        response.Response = templatesResponse;

                        if(templatesResponse.data!= null && templatesResponse.data.Count() > 0)
                        {
                            foreach (var template in templatesResponse.data)
                            {
                                try
                                {
                                    if (template.components.Count() > 0)
                                    {
                                        template.components[0] = template.components[0].encodeEmoji();
                                    }
                                    if (template.components.Count() > 1)
                                    {
                                        template.components[1] = template.components[1].encodeEmoji();
                                    }
                                    if (template.components.Count() > 2)
                                    {
                                        template.components[2] = template.components[2].encodeEmoji();
                                    }
                                    var spSaveTemplateObj = await _WhatsappServices.saveWhatsappTemplate(req.userid, spResObj1.phone_no_id, template.name, JsonConvert.SerializeObject(template));
                                }
                                catch (Exception ex2)
                                {
                                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Auth oAuth 5 " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex2.ToString()));
                                }
                                
                            }
                        }

                      
                    }
                }

                

                return Ok(response);
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Auth oAuth 5 " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok();
        }

        [HttpPost]
        [Route("v1.0/getTemplateAnalytics")]
        public async Task<IActionResult> getTemplateAnalyticsV1(GetTemplatesRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Templates Not Found", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
            try
            {
                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var userName = User.Identity?.Name;


                var spResObj = await _WhatsappServices.getWhatsappCredentials(req.userid, "");

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.First();

                    if (spResObj1.Id == "Y")
                    {
                        var requestUrl = "https://graph.facebook.com/v17.0/" + spResObj1.business_acc_id + "/message_templates";
                        var sendGridToken = spResObj1.token;

                        var utilFunction = new WhatsappUtils();
                        var apiResponse = utilFunction.whatsappTemplates(requestUrl, sendGridToken);

                        var templatesResponse = JsonConvert.DeserializeObject<GetTemplatesApiResponse>(apiResponse);

                        response.ResponseCode = "00";
                        response.ResponseMessage = "SUCCESS";
                        response.Response = templatesResponse;

                        if (templatesResponse.data != null && templatesResponse.data.Count() > 0)
                        {
                            var templates = templatesResponse.data;
                            int approved = 0, pending = 0 , rejected = 0 , total = 0;
                            templates.ForEach(template =>
                            {
                                if(template.status== "APPROVED")
                                {
                                    approved += 1;
                                    total += 1;
                                } else if (template.status == "PENDING")
                                {
                                    pending += 1;
                                    total += 1;
                                }
                                else if (template.status == "REJECTED")
                                {
                                    rejected += 1;
                                    total += 1;
                                }
                            });


                            response.Response = new GetTemplateAnalyticsItemResponse
                            {
                                approved = Convert.ToString(approved),
                                pending = Convert.ToString(pending),
                                rejected = Convert.ToString(pending),
                                total = Convert.ToString(pending),
                                lastTemplate = templates[0].name
                            };

                        }
                    }
                }



                return Ok(response);
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Auth oAuth 5 " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok();
        }

        [HttpPost]
        [Route("v1.0/getTemplates")]
        public async Task<IActionResult> getTemplatesV1(GetTemplatesV1Request req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Templates Not Found", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
            try
            {
                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var userName = User.Identity?.Name;


                var spResObj = await _WhatsappServices.getWhatsappCredentialsV2(req.userid, req.phoneNumberId);

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.First();

                    if (spResObj1.Id == "Y")
                    {
                        var requestUrl = "https://graph.facebook.com/v17.0/" + spResObj1.business_acc_id + "/message_templates";
                        var sendGridToken = spResObj1.token;

                        var utilFunction = new WhatsappUtils();
                        var apiResponse = utilFunction.whatsappTemplates(requestUrl, sendGridToken);

                        var templatesResponse = JsonConvert.DeserializeObject<GetTemplatesApiResponse>(apiResponse);

                        response.ResponseCode = "00";
                        response.ResponseMessage = "Templates Fetched Successfully";
                        response.Response = templatesResponse;
                    }
                }



                return Ok(response);
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Auth oAuth 5 " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok();
        }

        [HttpPost]
        [Route("getPricingPlans")]
        public async Task<IActionResult> getPricingPlans(GetPricingPlansRequest req)
        {
            Response response = new Response { ResponseCode = "01", ResponseMessage = "Failed", Data = new List<GetPricingPlansItem>() };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
            try
            {
                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var userName = User.Identity?.Name;


                var spResObj = await _WhatsappServices.getPricingPlans(req);

                if (spResObj.Count() > 0)
                {
                    var spResObjList = spResObj.ToList();

                    var services = new List<GetPricingPlansItem2>();
                    var groupedList = spResObjList.GroupBy(m => m.plan_type)
                    .Select(g => new GetPricingPlansItem2
                    {
                        id = g.First().id,
                        duration = g.First().duration,
                        indate = g.First().indate,
                        plan_type = g.First().plan_type,
                        status = g.First().status,
                        trial_available = g.First().trial_available,
                        features = g.Select(m => new GetPricingPlansFeature
                        {
                            available = m.available,description = m.description , duration = m.duration , feature_name = m.feature_name , feature_status = m.feature_status,
                            id = m.id , indate = m.indate , remark = m.remark , status = m.status , trial_available = m.trial_available

                        }).ToList()
                    }).ToList();

                    response.ResponseCode = "00";
                    response.ResponseMessage = "Plans Fetched Successfully";
                    response.Data = groupedList;
                }

                return Ok(response);
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Auth oAuth 5 " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                response.ResponseMessage = ex.Message;
            }
            return Ok(response);
        }

        [HttpPost]
        [Route("getTemplateDetails")]
        public async Task<IActionResult> getTemplateDetails(GetTemplateDetailsRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Templates Not Found", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
            try
            {
                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var userName = User.Identity?.Name;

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


                var spResObj = await _WhatsappServices.getWhatsappCredentials(req.userid, req.secret);

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.First();

                    if (spResObj1.Id == "Y")
                    {
                        var requestUrl = "https://graph.facebook.com/v17.0/" + spResObj1.business_acc_id + "/message_templates"+"?name="+req.templateId;
                        var sendGridToken = spResObj1.token;

                        var utilFunction = new WhatsappUtils();
                        var apiResponse = utilFunction.whatsappPerticularTemplates(requestUrl, sendGridToken);

                        var templatesResponse = JsonConvert.DeserializeObject<GetTemplateDetailsApiResponse>(apiResponse);

                        if(templatesResponse.data!= null && templatesResponse.data.Count() > 0)
                        {
                            response.ResponseCode = "00";
                            response.ResponseMessage = "Template Details Fetched Successfully";
                            response.Response = templatesResponse.data[0];
                        }                     
                    }
                }

                return Ok(response);
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Auth oAuth 5 " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok();
        }

        [HttpPost]
        [Route("deleteTemplate")]
        public async Task<IActionResult> deleteTemplate(GetTemplateDetailsRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Template Deletetion Failed", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
            try
            {
                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var userName = User.Identity?.Name;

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


                var spResObj = await _WhatsappServices.getWhatsappCredentials(req.userid, req.secret);

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.First();

                    if (spResObj1.Id == "Y")
                    {
                        var requestUrl = "https://graph.facebook.com/v17.0/" + spResObj1.business_acc_id + "/message_templates" + "?name=" + req.templateId;
                        var sendGridToken = spResObj1.token;

                        var utilFunction = new WhatsappUtils();
                        var apiResponse = utilFunction.whatsappDeleteTemplate(requestUrl, sendGridToken);

                        var templatesResponse = JsonConvert.DeserializeObject<DeleteTemplateApiResponse>(apiResponse);

                        if (templatesResponse.success)
                        {
                            response.ResponseCode = "00";
                            response.ResponseMessage = "Template Deleted Successfully";
                        }else if(templatesResponse.error!= null)
                        {
                            response.ResponseCode = "02";
                            response.ResponseMessage = templatesResponse.error.error_user_title;
                        }
                        else
                        {
                            response.ResponseCode = "02";
                            response.ResponseMessage = "Template Deletetion Failed";
                        }

                        response.Response = templatesResponse;
                    }
                }

                return Ok(response);
            }
            catch (Exception ex)
            {
                response.Response = ex.Message;
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Auth oAuth 5 " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok(response);
        }


        [HttpPost]
        [Route("sendMessage")]
        public async Task<IActionResult> sendMessage(SendMessageRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Templates Not Found", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
            try
            {
                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var userName = User.Identity?.Name;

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


                var spResObj = await _WhatsappServices.getWhatsappCredentials(req.userid, req.secret);

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.First();

                    if (spResObj1.Id == "Y")
                    {
                        //  https://graph.facebook.com/v17.0/114303904624110/messages
                        var requestUrl = "https://graph.facebook.com/v17.0/" + spResObj1.phone_no_id + "/messages";
                        var sendGridToken = spResObj1.token;

                        var components = new List<SendMessageComponent>();
                        components.Add(new SendMessageComponent {
                            type = "HEADER",
                            parameters = new  List<SendMessageParameter>{
                                 new SendMessageParameter {
                                 text = "Chaafo",
                                 type = "text"
                                 },
                            }
                        });

                        components.Add(new SendMessageComponent
                        {
                            type = "BODY",
                            parameters = new List<SendMessageParameter>{
                                 new SendMessageParameter {
                                 text = req.message,
                                 type = "text"
                                 },
                            }
                        });

                        var apiRequest = new SendMessageApiRequest
                        {
                            messaging_product = "whatsapp",
                            template = new SendMessageTemplate
                            {
                                name = "chat_template_brand",
                                language = new SendMessageLanguage
                                {
                                    code = "en_US"
                                },
                                components = components
                            },
                            to = req.contact,
                            type = "template"
                        };
                        var payload = JsonConvert.SerializeObject(apiRequest);
                        var utilFunction = new WhatsappUtils();
                        var apiResponse = utilFunction.sendMessage(requestUrl, sendGridToken , payload);

                        // var templatesResponse = JsonConvert.DeserializeObject<GetTemplateDetailsApiResponse>(apiResponse);


                        var spResObj2 = await _WhatsappServices.insertWhatsappConversationV2(req.userid, req.contact, req.message, "", "1");

                        if (spResObj2.Count() > 0)
                        {
                            var spResObjList = spResObj2.ToList();

                            response.ResponseCode = "00";
                            response.ResponseMessage = "Plans Fetched Successfully";
                            response.Response = spResObjList;
                        }
                    }
                }

                return Ok(response);
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Auth oAuth 5 " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok();
        }

        [HttpPost]
        [Route("sendInstantMessage")]
        public async Task<IActionResult> sendInstantMessage(SendMessageRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Failed", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
            try
            {
                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var userName = User.Identity?.Name;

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


                var spResObj = await _WhatsappServices.getWhatsappCredentials(req.userid, req.secret);

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.First();

                    if (spResObj1.Id == "Y")
                    {
                        //  https://graph.facebook.com/v17.0/114303904624110/messages
                        var requestUrl = "https://graph.facebook.com/v17.0/" + spResObj1.phone_no_id + "/messages";
                        var sendGridToken = spResObj1.token;

                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Auth oAuth 5 " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + requestUrl);

                        var apiRequest = new SendInstantMessageAPIRequest
                        {
                            messaging_product = "whatsapp",
                            recipient_type = "individual",
                            text = new SendInstantMessageAPIRequest.SendInstantMessageAPIText
                            {
                                body = req.message,
                                preview_url = true,
                            },
                            to = req.contact,
                            type = "text"
                        };

                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Auth oAuth 5 " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(apiRequest));

                        var payload = JsonConvert.SerializeObject(apiRequest);
                        var utilFunction = new WhatsappUtils();
                        var apiResponse = utilFunction.sendMessage(requestUrl, sendGridToken, payload);

                        var templatesResponse = JsonConvert.DeserializeObject<ExecuteTemplateApiResponse>(apiResponse);

                        EmojiUtility emojiUtility = new EmojiUtility();
                        var message = emojiUtility.replaceemoji(req.message);
                        var spResObj2 = await _WhatsappServices.insertWhatsappConversationV3(req.userid , req.contact,  message, templatesResponse.messages[0].id, "1","text","");

                        if (spResObj2.Count() > 0)
                        {
                            var spResObjList = spResObj2.ToList();

                            response.ResponseCode = "00";
                            response.ResponseMessage = "Message Sent Successfully";
                            response.Response = spResObjList;
                        }
                    }
                }

                return Ok(response);
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Auth oAuth 5 " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
           
            
            }
            return Ok();
        }

        [HttpPost]
        [Route("whatsappReplyWebhook")]
        public async Task<IActionResult> whatsappReplyWebhook(InsertWhatsappConversationRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Templates Not Found", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
            try
            {
                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var userName = User.Identity?.Name;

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
                
                
                var spResObj2 = await _WhatsappServices.insertWhatsappConversation(req);

                if (req.message.ToLower().Contains("hi"))
                {
                    var spResObj = await _WhatsappServices.getWhatsappCredentials(req.userid, "");

                    if (spResObj.Count() > 0)
                    {
                        var spResObj1 = spResObj.First();

                        if (spResObj1.Id == "Y")
                        {
                            //  https://graph.facebook.com/v17.0/114303904624110/messages
                            var requestUrl = "https://graph.facebook.com/v17.0/" + spResObj1.phone_no_id + "/messages";
                            var sendGridToken = spResObj1.token;

                            var apiRequest = new WhatsappHiReplyAPIRequest
                            {
                                messaging_product = "whatsapp",
                                recipient_type = "individual",
                                to = req.contact,
                                type = "text",
                                interactive = new WhatsappHiReplyAPIRequest.Interactive
                                {
                                    type = "button",
                                    header = new WhatsappHiReplyAPIRequest.Header
                                    {
                                        type = "text",
                                        text = "Chaafo Food !"
                                    },
                                    body = new WhatsappHiReplyAPIRequest.Body
                                    {
                                        text = "Welcome to Chaafo Food! We're so happy you're here. Get ready for yummy food and great service.How can we assist you today?"
                                    },
                                    footer = new WhatsappHiReplyAPIRequest.Footer
                                    {
                                        text = "Please select an option."
                                    },
                                    action = new WhatsappHiReplyAPIRequest.Action
                                    {
                                        buttons = new List<WhatsappHiReplyAPIRequest.Button>
                                                {
                                                    new WhatsappHiReplyAPIRequest.Button
                                                    {
                                                        type = "reply",
                                                        reply = new WhatsappHiReplyAPIRequest.Reply
                                                        {
                                                            id = "Menu-button",
                                                            title = "Menu"
                                                        }
                                                    },
                                                    new WhatsappHiReplyAPIRequest.Button
                                                    {
                                                        type = "reply",
                                                        reply = new WhatsappHiReplyAPIRequest.Reply
                                                        {
                                                            id = "Website-button",
                                                            title = "Website"
                                                        }
                                                    }
                                                }
                                    }
                                }
                            };


                            var payload = JsonConvert.SerializeObject(apiRequest);
                            var utilFunction = new WhatsappUtils();
                            var apiResponse = utilFunction.sendMessage(requestUrl, sendGridToken, payload);


                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Auth oAuth 5 " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(apiResponse));



                            // var templatesResponse = JsonConvert.DeserializeObject<GetTemplateDetailsApiResponse>(apiResponse);


                            var spResObj3 = await _WhatsappServices.insertWhatsappConversation(new InsertWhatsappConversationRequest
                            {
                                contact = req.contact,
                                message = req.message,
                                userid = req.userid,
                                meta = "",
                                sender = "1"
                            });

                            if (spResObj3.Count() > 0)
                            {
                                var spResObjList = spResObj2.ToList();

                                response.ResponseCode = "00";
                                response.ResponseMessage = "Plans Fetched Successfully";
                                response.Response = spResObjList;
                            }
                        }
                    }
                }
                
                else if(req.meta == "interactive")
                {
                    if (req.message.Contains("button_reply") || req.message.Contains("Menu-button"))
                    {
                        var spResObj = await _WhatsappServices.getWhatsappCredentials(req.userid, "");

                        if (spResObj.Count() > 0)
                        {
                            var spResObj1 = spResObj.First();

                            if (spResObj1.Id == "Y")
                            {
                                //  https://graph.facebook.com/v17.0/114303904624110/messages
                                var requestUrl = "https://graph.facebook.com/v17.0/" + spResObj1.phone_no_id + "/messages";
                                var sendGridToken = spResObj1.token;

                                var apiRequest = new SendInstantMessageAPIRequest
                                {
                                    messaging_product = "whatsapp",
                                    recipient_type = "individual",
                                    text = new SendInstantMessageAPIRequest.SendInstantMessageAPIText
                                    {
                                        body = "Great choice! We're sending our menu catalogue within a minute. Hang tight! Alternatively, you can also check out our catalogue in the profile section.",
                                        preview_url = true,
                                    },
                                    to = req.contact,
                                    type = "text"
                                };



                                var payload = JsonConvert.SerializeObject(apiRequest);
                                var utilFunction = new WhatsappUtils();
                                var apiResponse = utilFunction.sendMessage(requestUrl, sendGridToken, payload);

                                // var templatesResponse = JsonConvert.DeserializeObject<GetTemplateDetailsApiResponse>(apiResponse);


                                var spResObj3 = await _WhatsappServices.insertWhatsappConversation(new InsertWhatsappConversationRequest
                                {
                                    contact = req.contact,
                                    message = req.message,
                                    userid = req.userid,
                                    meta = "",
                                    sender = "1"
                                });

                                if (spResObj3.Count() > 0)
                                {
                                    var spResObjList = spResObj2.ToList();

                                    response.ResponseCode = "00";
                                    response.ResponseMessage = "Plans Fetched Successfully";
                                    response.Response = spResObjList;
                                }
                            }
                        }
                    }

                } else
                {
                    if (spResObj2.Count() > 0)
                    {
                        var spResObjList = spResObj2.ToList();

                        response.ResponseCode = "00";
                        response.ResponseMessage = "Plans Fetched Successfully";
                        response.Response = spResObjList;
                    }
                }


                return Ok(response);
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Auth oAuth 5 " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok();
        }

        [HttpPost]
        [Route("v3/whatsappWebhook")]
        public async Task<IActionResult> whatsappWebhook(WhatsappWebhookRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Templates Not Found", Response = null };

            // return Ok(response);
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
            try
            {
                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var userName = User.Identity?.Name;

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

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WHATSAPP WEBHOOK " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));

                var changesValue = req.entry[0].changes[0].value;
                var businessId = req.entry[0].id;
                var phoneNumberId = changesValue.metadata.phone_number_id;
                var spCredentialsObj = await _WhatsappServices.getWhatsappCredentials2(phoneNumberId);

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WHATSAPP WEBHOOK " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(spCredentialsObj));


                var spCredentialsObj1 = spCredentialsObj.First();

                if (changesValue.messages != null && changesValue.messages.Count() > 0)
                {
                    if (changesValue.messages[0].type == "text")
                    {

                        var messageText = changesValue.messages[0].text.body;
                        var contact = changesValue.contacts[0];
                        var custMobile = contact.wa_id;
                        var custName = contact.profile.name;

                        var spCheckObj = await _WhatsappServices.checkForBlockedUser(phoneNumberId, custMobile);

                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WHATSAPP WEBHOOK CHECK USER " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(spCheckObj));


                        if (spCheckObj.Count()>0 && spCheckObj.First().Id == "Y")
                        {
                            if (messageText.ToLower().StartsWith("hi"))
                            {

                                var spTemplateMessageObj = await _WhatsappServices.getTemplateFromLibrary(spCredentialsObj1.userid, "hi_greeting");
                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WHATSAPP WEBHOOK " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(spTemplateMessageObj));

                                var utilFunction = new WhatsappUtils();
                                if (spTemplateMessageObj.Count() > 0)
                                {
                                    var spTemplateMessageObj1 = spTemplateMessageObj.First();
                                    //  https://graph.facebook.com/v17.0/114303904624110/messages
                                    var requestUrl = "https://graph.facebook.com/v17.0/" + spCredentialsObj1.phone_no_id + "/messages";
                                    var sendGridToken = spCredentialsObj1.token;

                                    if (spTemplateMessageObj1.template_type == "catalogue")
                                    {
                                        var apiRequest = new WhatsappHiReplyAPIRequest
                                        {
                                            messaging_product = "whatsapp",
                                            recipient_type = "individual",

                                            interactive = new WhatsappHiReplyAPIRequest.Interactive
                                            {
                                                type = "catalog_message",
                                                body = new WhatsappHiReplyAPIRequest.Body
                                                {
                                                    text = "Hello there! curious to see what we’ve got. Check out our catalog and explore all the amazing options! Tap the link below to start browsing and find your favorites!"
                                                },
                                                action = new WhatsappHiReplyAPIRequest.Action
                                                {
                                                    name = "catalog_message"
                                                },
                                                footer = new WhatsappHiReplyAPIRequest.Footer
                                                {
                                                    text = "Best grocery deals on WhatsApp!"
                                                }
                                            },
                                            to = custMobile,
                                            type = "interactive"
                                        };

                                        var payload = JsonConvert.SerializeObject(apiRequest);
                                        // var apiResponse = utilFunction.sendMessage(requestUrl, sendGridToken, payload);
                                        // CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse);
                                    }
                                    else if (spTemplateMessageObj1.template_type == "text")
                                    {
                                        var apiRequest2 = new SendInstantMessageAPIRequest
                                        {
                                            messaging_product = "whatsapp",
                                            recipient_type = "individual",
                                            text = new SendInstantMessageAPIRequest.SendInstantMessageAPIText
                                            {
                                                body = spTemplateMessageObj1.message,
                                                preview_url = true,
                                            },
                                            to = custMobile,
                                            type = "text"
                                        };

                                        var payload2 = JsonConvert.SerializeObject(apiRequest2);

                                        var apiResponse2 = utilFunction.sendMessage(requestUrl, sendGridToken, payload2);

                                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY 2" + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse2);

                                    }

                                }

                            }
                            else if(messageText.ToLower().Contains("table no."))
                            {
                                string message = messageText;
                                string pattern = @"Table No\. (\d+)";

                                // Use Regex to find the table number
                                Match match = Regex.Match(message, pattern);
                                if (match.Success)
                                {
                                    string tableNumber = match.Groups[1].Value;

                                    var spTableReservationObj3 = await _WhatsappServices.reserveOrderTable( spCredentialsObj1.userid, custMobile, tableNumber);

                                    if (spTableReservationObj3.Count() > 0)
                                    {
                                        var spTableReservationObj31 = spTableReservationObj3.First();



                                        if (spTableReservationObj31.Id == "Y")
                                        {
                                            var paramArr = spTableReservationObj31.Extra.Split("|");

                                            // Define your variables
                                            string reservationDate = paramArr[1];
                                            string reservationTime = paramArr[2];
                                            string numberOfGuests = "NA";
                                            string restaurantContactNumber = paramArr[4];
                                            string restaurantName = paramArr[3];

                                            // Use string interpolation to replace placeholders
                                             var requestUrl = "https://graph.facebook.com/v17.0/" + spCredentialsObj1.phone_no_id + "/messages";
                                            var sendGridToken = spCredentialsObj1.token;
                                            var utilFunction = new WhatsappUtils();
                                            var payload = utilFunction.createTemplatePayLoads("catelog_shoot",new string[] { custMobile , "Hello there! curious to see what we’ve got. Check out our catalog and explore all the amazing options! Tap the link below to start browsing and find your favorites!" });
                                            

                                            
                                            var apiResponse = utilFunction.sendMessage(requestUrl, sendGridToken, payload);
                                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse);

                                        }

                                    }

                                }
                            }

                           
                        }

                        var spResObj3 = await _WhatsappServices.insertWhatsappConversationV2(phoneNumberId, custMobile, messageText ,"","2" );

                    }
                    else if (changesValue.messages[0].type == "order2")
                    {
                        var order = changesValue.messages[0].order;
                        var contact = changesValue.contacts[0];
                        var custMobile = contact.wa_id;
                        var custName = contact.profile.name;
                        var catalogId = order.catalog_id;
                        var orders = order.product_items;
                        var orderId = changesValue.messages[0].timestamp;
                        phoneNumberId = changesValue.metadata.phone_number_id;

                        foreach (var item in orders)
                        {
                            response.ResponseCode = "00";
                            response.ResponseCode = "Catalog Inserted";
                            await _WhatsappServices.insertCatelogOrder(req.entry[0].id, catalogId, item.product_retailer_id, Convert.ToString(item.quantity), Convert.ToString(item.item_price), item.currency, custMobile, custName, JsonConvert.SerializeObject(req), orderId, phoneNumberId,"");
                        }

                        //  https://graph.facebook.com/v17.0/114303904624110/messages
                        var requestUrl = "https://graph.facebook.com/v17.0/" + spCredentialsObj1.phone_no_id + "/messages";
                        var sendGridToken = spCredentialsObj1.token;

                        var apiRequest = new WhatsappHiReplyAPIRequest
                        {
                            messaging_product = "whatsapp",
                            recipient_type = "individual",
                            interactive = new WhatsappHiReplyAPIRequest.Interactive
                            {
                                type = "location_request_message",
                                body = new WhatsappHiReplyAPIRequest.Body
                                {
                                    text = "Please provide delivery address. You can either manually *enter an address* or *share your current location*."
                                },
                                action = new WhatsappHiReplyAPIRequest.Action
                                {
                                    name = "send_location"
                                }
                            },
                            to = custMobile,
                            type = "interactive"
                        };

                        var payload = JsonConvert.SerializeObject(apiRequest);
                        var utilFunction = new WhatsappUtils();
                        var apiResponse = utilFunction.sendMessage(requestUrl, sendGridToken, payload);


                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse);


                    }
                    else if (changesValue.messages[0].type == "order3")
                    {
                        var order = changesValue.messages[0].order;
                        var contact = changesValue.contacts[0];
                        var custMobile = contact.wa_id;
                        var custName = contact.profile.name;
                        var catalogId = order.catalog_id;
                        var orders = order.product_items;
                        var orderId = changesValue.messages[0].timestamp;
                        phoneNumberId = changesValue.metadata.phone_number_id;
                        var insertObjs = new List<InsertCatelogOrderSPResponse>();
                        foreach (var item in orders)
                        {
                            response.ResponseCode = "00";
                            response.ResponseCode = "Catalog Inserted";
                            var insertObj = await _WhatsappServices.insertCatelogOrder(req.entry[0].id, catalogId, item.product_retailer_id, Convert.ToString(item.quantity), Convert.ToString(item.item_price), item.currency, custMobile, custName, JsonConvert.SerializeObject(req), orderId, phoneNumberId,"");
                            insertObjs.Add(insertObj.First());
                        }

                        if (insertObjs.Count() > 0 && insertObjs.First().Extra != "")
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
                                    type = "button",
                                    body = new RequestAddressMetaBody
                                    {
                                        text = "Are you wanted to continue with the previously used address: " + insertObjs.First().Extra + "?"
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


                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse);

                        }



                    }
                    else if (changesValue.messages[0].type == "order")
                    {
                        var order = changesValue.messages[0].order;
                        var contact = changesValue.contacts[0];
                        var custMobile = contact.wa_id;
                        var custName = contact.profile.name;
                        var catalogId = order.catalog_id;
                        var orders = order.product_items;
                        var orderId = changesValue.messages[0].timestamp;
                        phoneNumberId = changesValue.metadata.phone_number_id;


                        var orderGenerate = await _WhatsappServices.generateOrder(phoneNumberId,custMobile);
                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY ORDER ITEMS " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(orders));

                        if (orderGenerate.Count() > 0)
                        {
                            var orderGenerate1 = orderGenerate.First();
                            var orderId2 = orderGenerate1.Extra;
                            // var trackId = responseObj.messages[0].id;
                            var insertObjs = new List<InsertCatelogOrderSPResponse>();
                            foreach (var item in orders)
                            {
                                response.ResponseCode = "00";
                                response.ResponseCode = "Catalog Inserted";
                                var insertObj = await _WhatsappServices.insertCatelogOrder(req.entry[0].id, catalogId, item.product_retailer_id, Convert.ToString(item.quantity), Convert.ToString(item.item_price), item.currency, custMobile, custName, JsonConvert.SerializeObject(req), orderId2, phoneNumberId, "");
                                insertObjs.Add(insertObj.First());
                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY ORDER SINGLE ITEM " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(item));

                            }
                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY ORDER SINGLE ITEM " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(insertObjs));

                            if (insertObjs.Count() > 0 && insertObjs.First().Extra.Contains("|"))
                            {
                                var spResParams = insertObjs.First().Extra.Split("|");
                                var orderType = spResParams[0];

                                if (orderType == "dinning")
                                {

                                    var requestUrl = "https://graph.facebook.com/v17.0/" + spCredentialsObj1.phone_no_id + "/messages";
                                    var sendGridToken = spCredentialsObj1.token;

                                    var utilFunction = new WhatsappUtils();
                                    var message = "Thank you for your order! We’re preparing your meal and will be with you shortly!";
                                    var payload = utilFunction.createTemplatePayLoads("dinning_order_accepted", new string[] { custMobile, message });
                                    
                                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY ORDER SINGLE ITEM " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + payload);

                                    var apiResponse = utilFunction.sendMessage(requestUrl, sendGridToken, payload);

                                    var responseObj = JsonConvert.DeserializeObject<ExecuteTemplateApiResponse>(apiResponse);

                                    var trackId = responseObj.messages[0].id;
                                }
                                else
                                {

                                    var spTemplateOrderConfigObj = await _WhatsappServices.getTemplateFromLibrary(spCredentialsObj1.userid, "order_config_types");

                                    if (spTemplateOrderConfigObj.Count() > 0)
                                    {

                                        //  https://graph.facebook.com/v17.0/114303904624110/messages
                                        var requestUrl = "https://graph.facebook.com/v17.0/" + spCredentialsObj1.phone_no_id + "/messages";
                                        var sendGridToken = spCredentialsObj1.token;
                                        var reqButtons = new List<RequestAddressButton>();


                                        var spTemplateOrderConfigObj1 = spTemplateOrderConfigObj.First();
                                        var orderTypes = spTemplateOrderConfigObj1.message;

                                        var utilFunction = new WhatsappUtils();
                                        var payload = utilFunction.createTemplatePayLoads("order_type_options", new string[] { custMobile, orderTypes });;
                                        
                                        var apiResponse = utilFunction.sendMessage(requestUrl, sendGridToken, payload);

                                        var responseObj = JsonConvert.DeserializeObject<ExecuteTemplateApiResponse>(apiResponse);

                                        var trackId = responseObj.messages[0].id;

                                        await _WhatsappServices.attachOrderTrackingId(orderId2, trackId, "order_type");


                                        

                                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " META RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(responseObj));

                                    }


                                }
                            }
                        }








                     
                        
                        
                       

                  
  

                    }
                    else if (changesValue.messages[0].type == "location")
                    {

                        var contact = changesValue.contacts[0];
                        var custMobile = contact.wa_id;
                        var custName = contact.profile.name;
                        var latitude = changesValue.messages[0].location.latitude;
                        var longitude = changesValue.messages[0].location.longitude;

                        var updateOrderAddressSPRes = await _WhatsappServices.updateCatelogOrderLocation(req.entry[0].id, custMobile, latitude, longitude, "1");

                       

                        //  https://graph.facebook.com/v17.0/114303904624110/messages
                        var requestUrl = "https://graph.facebook.com/v17.0/" + spCredentialsObj1.phone_no_id + "/messages";
                        var sendGridToken = spCredentialsObj1.token;

                        var apiRequest2 = new SendInstantMessageAPIRequest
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

                        var payload = JsonConvert.SerializeObject(apiRequest2);
                        var utilFunction = new WhatsappUtils();
                        var apiResponse = utilFunction.sendMessage(requestUrl, sendGridToken, payload);

                        // Customize your order
                        if (updateOrderAddressSPRes.Count() > 0 && updateOrderAddressSPRes.First().Extra.Contains("|"))
                        {
                            var updateAdressParams = updateOrderAddressSPRes.First().Extra.Split("|");
                            var orderId2 = updateAdressParams[1];
                            var message = "Customize you order according to your test";
                            var payload2 = utilFunction.createTemplatePayLoads("customize_your_test", new string[] { custMobile, message });

                            var apiResponse2 = utilFunction.sendMessage(requestUrl, sendGridToken, payload2);

                            var responseObj2 = JsonConvert.DeserializeObject<ExecuteTemplateApiResponse>(apiResponse2);

                            var trackId2 = responseObj2.messages[0].id;

                            await _WhatsappServices.attachOrderTrackingId(orderId2, trackId2, "customize_order");
                        }
                        
                        //

                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse);

                    }
                    else if (changesValue.messages[0].type == "interactive" && changesValue.messages[0].interactive.type == "nfm_reply")
                    {

                        var contact = changesValue.contacts[0];
                        var custMobile = contact.wa_id;
                        var custName = contact.profile.name;
                        var address_json = changesValue.messages[0].interactive.nfm_reply.response_json;
                        var address_body = changesValue.messages[0].interactive.nfm_reply.body;

                        var saveMessage = await _WhatsappServices.updateCatelogOrderLocation(req.entry[0].id, custMobile, address_json, address_body, "2");

                        if (saveMessage.Count() > 0)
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

                            UtilFunction utilFunction2 = new UtilFunction();
                            string paymentApiResponse = utilFunction2.PostMethod2(applicationBaseUrl +"/api/Order/generatePaymentIntent", "YW5sb29rQGdtYWlsLmNvbTpBbmxvb2tAMTIzNDU=", JsonConvert.SerializeObject(payment));
                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK PAYMENT LINK RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(paymentApiResponse));


                            // Customize your order
                            var utilFunction3 = new WhatsappUtils();
                            var requestUrl2 = "https://graph.facebook.com/v17.0/" + spCredentialsObj1.phone_no_id + "/messages";
                            var sendGridToken2 = spCredentialsObj1.token;
                            var message = "Customize you order according to your test";
                            var payload2 = utilFunction3.createTemplatePayLoads("customize_your_test", new string[] { custMobile, message });

                            var apiResponse2 = utilFunction3.sendMessage(requestUrl2, sendGridToken2, payload2);

                            var responseObj2 = JsonConvert.DeserializeObject<ExecuteTemplateApiResponse>(apiResponse2);

                            var trackId2 = responseObj2.messages[0].id;

                            await _WhatsappServices.attachOrderTrackingId(orderId, trackId2, "customize_order");

                            //


                            // Doordash

                            if (custMobile.StartsWith("1") || custMobile.Contains("9168805979"))
                            {
                                var spOrderObj = await _WhatsappServices.getOrderDetailsForDoordash(orderId);

                                if (spOrderObj.Count() > 0)
                                {
                                    var spOrderObj1 = spOrderObj.First();

                                    if (spOrderObj1.Id == "Y")
                                    {
                                        var resParam = spOrderObj1.Extra.Split("|");
                                        var external_delivery_id = resParam[0];
                                        var pickup_address = resParam[1];
                                        var pickup_business_name = resParam[2];
                                        var pickup_phone_number = resParam[3];
                                        var pickup_external_business_id = resParam[4];
                                        var pickup_external_store_id = resParam[5];
                                        var dropoff_address = resParam[6];

                                        string requestUrlDoordash = "https://openapi.doordash.com/drive/v2/quotes";
                                        var apiResponseDoordash = new DoordashUtil().fetchQuote(requestUrlDoordash, external_delivery_id, pickup_address, pickup_business_name, pickup_phone_number, pickup_external_business_id, pickup_external_store_id, dropoff_address);
                                        var apiResponseDecoded = JsonConvert.DeserializeObject<Objects.Response.Doordash.CreateQuoteResponse>(apiResponseDoordash);
                                    }
                                }
                            }

                            // 
                        }

                        //  https://graph.facebook.com/v17.0/114303904624110/messages
                        var requestUrl = "https://graph.facebook.com/v17.0/" + spCredentialsObj1.phone_no_id + "/messages";
                        var sendGridToken = spCredentialsObj1.token;

                        var apiRequest2 = new SendInstantMessageAPIRequest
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

                        var payload = JsonConvert.SerializeObject(apiRequest2);
                        var utilFunction = new WhatsappUtils();
                        
                        // var apiResponse = utilFunction.sendMessage(requestUrl, sendGridToken, payload);

                        // CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse);

                    }
                    else if (changesValue.messages[0].type == "interactive" && changesValue.messages[0].interactive.type == "button_reply")
                    {
                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(changesValue.messages[0]));


                        var contact = changesValue.contacts[0];
                        var custMobile = contact.wa_id;
                        var custName = contact.profile.name;
                        
                        var message = changesValue.messages[0];
                        var buttonReply = message.interactive.button_reply;
                        if (buttonReply.id == "address-change-button")
                        {
                            //  https://graph.facebook.com/v17.0/114303904624110/messages
                            var requestUrl2 = "https://graph.facebook.com/v17.0/" + spCredentialsObj1.phone_no_id + "/messages";
                            var sendGridToken2 = spCredentialsObj1.token;
                            var utilFunction = new WhatsappUtils();
                            var payload = utilFunction.createTemplatePayLoads("address_form", new string[] { custMobile, "Almost there! Please fill in your delivery address so we can get your order to the right place. Your convenience is our priority! Tap below to add your address" , "IN" });

                            
                            var apiResponse2 = utilFunction.sendMessage(requestUrl2, sendGridToken2, payload);


                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse2);

                        }
                        else if (buttonReply.id == "address-confirm-button")
                        {

                            var saveMessage = await _WhatsappServices.updateOrderType(custMobile, "last_order");
                            
                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(saveMessage));

                            if (saveMessage.Count() > 0)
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
                                string paymentApiResponse = utilFunction.PostMethod2(applicationBaseUrl+"/api/Order/generatePaymentIntent", "YW5sb29rQGdtYWlsLmNvbTpBbmxvb2tAMTIzNDU=", JsonConvert.SerializeObject(payment));
                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK PAYMENT LINK RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(paymentApiResponse));

                                // Doordash

                                if(custMobile.StartsWith("1") || custMobile.Contains("9168805979"))
                                {
                                    var spOrderObj = await _WhatsappServices.getOrderDetailsForDoordash(orderId);

                                    if (spOrderObj.Count() > 0)
                                    {
                                        var spOrderObj1 = spOrderObj.First();

                                        if (spOrderObj1.Id == "Y")
                                        {
                                            var resParam = spOrderObj1.Extra.Split("|");
                                            var external_delivery_id = resParam[0];
                                            var pickup_address = resParam[1];
                                            var pickup_business_name = resParam[2];
                                            var pickup_phone_number = resParam[3];
                                            var pickup_external_business_id = resParam[4];
                                            var pickup_external_store_id = resParam[5];
                                            var dropoff_address = resParam[6];

                                            string requestUrlDoordash = "https://openapi.doordash.com/drive/v2/quotes";
                                            var apiResponseDoordash = new DoordashUtil().fetchQuote(requestUrlDoordash, external_delivery_id, pickup_address, pickup_business_name, pickup_phone_number, pickup_external_business_id, pickup_external_store_id, dropoff_address);
                                            var apiResponseDecoded = JsonConvert.DeserializeObject<Objects.Response.Doordash.CreateQuoteResponse>(apiResponseDoordash);
                                        }
                                    }
                                }

                                // 

                            }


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
                            
                            // var apiResponse2 = utilFunction2.sendMessage(requestUrl2, sendGridToken2, payload2);

                            // CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse2);

                        }
                        else if (buttonReply.id == "delivery-picked-button")
                        {
                            var saveMessage = await _WhatsappServices.updateOrderTrackId("", message.context.id, "dispatched");

                            if(saveMessage.Count()>0 && saveMessage.First().Extra.Contains("|"))
                            {
                                var paramArr = saveMessage.First().Extra.Split("|");

                                var requestUrl = "https://graph.facebook.com/v17.0/" + spCredentialsObj1.phone_no_id + "/messages";
                                var sendGridToken = spCredentialsObj1.token;
                                var utilFunction = new WhatsappUtils();
                                var mobile = paramArr[0];
                                var messageShoot = paramArr[1];
                                var payload = utilFunction.createTemplatePayLoads("message_shoot", new string[] { mobile, messageShoot });
                                var apiResponse = utilFunction.sendMessage(requestUrl, sendGridToken, payload);
                            }
                        }
                        else if (buttonReply.id == "delivery-delivered-button")
                        {
                            var saveMessage = await _WhatsappServices.updateOrderTrackId("", message.context.id , "delivered");

                            if (saveMessage.Count() > 0 && saveMessage.First().Extra.Contains("|"))
                            {
                                var paramArr = saveMessage.First().Extra.Split("|");

                                var requestUrl = "https://graph.facebook.com/v17.0/" + spCredentialsObj1.phone_no_id + "/messages";
                                var sendGridToken = spCredentialsObj1.token;
                                var utilFunction = new WhatsappUtils();
                                var mobile = paramArr[0];
                                var messageShoot = paramArr[1];
                                var payload = utilFunction.createTemplatePayLoads("message_shoot", new string[] { mobile, messageShoot });
                                var apiResponse = utilFunction.sendMessage(requestUrl, sendGridToken, payload);
                            }
                        }
                        else if (buttonReply.id == "delivery-not-delivered-button")
                        {
                            var saveMessage = await _WhatsappServices.updateOrderTrackId("", message.context.id, "not-delivered");

                            if (saveMessage.Count() > 0 && saveMessage.First().Extra.Contains("|"))
                            {
                                var paramArr = saveMessage.First().Extra.Split("|");

                                var requestUrl = "https://graph.facebook.com/v17.0/" + spCredentialsObj1.phone_no_id + "/messages";
                                var sendGridToken = spCredentialsObj1.token;
                                var utilFunction = new WhatsappUtils();
                                var mobile = paramArr[0];
                                var messageShoot = paramArr[1];
                                var payload = utilFunction.createTemplatePayLoads("message_shoot", new string[] { mobile, messageShoot });
                                var apiResponse = utilFunction.sendMessage(requestUrl, sendGridToken, payload);
                            }
                        }
                        else if (buttonReply.id == "dining-selection")
                        {
                            var saveMessage = await _WhatsappServices.updateOrderType(message.context.id, "dining");



                            if (saveMessage.Count() > 0)
                            {
                                var saveMessage1 = saveMessage.First();
                                var paramArr  = saveMessage1.Extra.Split("|");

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


                            }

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


                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WHATSAPP WEBHOOK DINING SAVE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(saveMessage));

                        }
                        else if (buttonReply.id == "takeway-selection")
                        {
                            var saveMessage2 = await _WhatsappServices.updateOrderType(message.context.id, "takeway");

                            var saveMessage = await _WhatsappServices.updateOrderType(custMobile, "last_order");

                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(saveMessage));

                            if (saveMessage.Count() > 0)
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


                            }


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

                        }
                        else if (buttonReply.id == "home-delivery-selection")
                        {
                            var saveMessage = await _WhatsappServices.updateOrderType(message.context.id, "home_delivery");

                            if (saveMessage.Count() > 0 && saveMessage.First().Extra.Split("|")[0]!="")
                            {
                                //  https://graph.facebook.com/v17.0/114303904624110/messages
                                var requestUrl = "https://graph.facebook.com/v17.0/" + spCredentialsObj1.phone_no_id + "/messages";
                                var sendGridToken = spCredentialsObj1.token;

                                string addressMessage = "Are you wanted to continue with the previously used address: " + saveMessage.First().Extra + "?";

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


                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse);

                            }
                        }
                        else if (buttonReply.id == "order-again")
                        {
                            // Use string interpolation to replace placeholders
                            var requestUrl = "https://graph.facebook.com/v17.0/" + spCredentialsObj1.phone_no_id + "/messages";
                            var sendGridToken = spCredentialsObj1.token;
                            var utilFunction = new WhatsappUtils();
                            var payload = utilFunction.createTemplatePayLoads("catelog_shoot", new string[] { custMobile, "Order Items" });



                            var apiResponse = utilFunction.sendMessage(requestUrl, sendGridToken, payload);
                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse);


                            // CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WHATSAPP WEBHOOK " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + payload);


                            // var apiResponse = utilFunction.sendMessage(requestUrl, sendGridToken, payload);
                        }
                        else if (buttonReply.id == "process-billing")
                        {
                            var saveMessage = await _WhatsappServices.updateOrderType(custMobile, "last_order");

                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(saveMessage));

                            if (saveMessage.Count() > 0)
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


                            }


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

                        }
                        var recipient_id = message.from;
                        var status = "responded";
                        var messageId = message.context.id;
                        var updateSpRes = await _WhatsappServices.updateWhatsappLogs(businessId, recipient_id , status, messageId , JsonConvert.SerializeObject(message.interactive.button_reply),"","");

                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WHATSAPP WEBHOOK " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(updateSpRes));
                        

                    }
                    else if (changesValue.messages[0].type == "interactive" && changesValue.messages[0].interactive.type == "list_reply")
                    {
                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(changesValue.messages[0]));


                        var contact = changesValue.contacts[0];
                        var custMobile = contact.wa_id;
                        var custName = contact.profile.name;

                        var message = changesValue.messages[0];
                        var buttonReply = message.interactive.list_reply.title;

                        var saveMessage = await _WhatsappServices.updateOrderTrackIdResponse( message.context.id, "customize_order" , buttonReply);

                        var recipient_id = message.from;
                        var status = "responded";
                        var messageId = message.context.id;
                        var updateSpRes = await _WhatsappServices.updateWhatsappLogs(businessId, recipient_id, status, messageId, JsonConvert.SerializeObject(message.interactive.list_reply),"","");

                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WHATSAPP WEBHOOK " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(updateSpRes));


                    }
                    else if (changesValue.messages[0].type == "button")
                    {

                        var contact = changesValue.contacts[0];
                        var custMobile = contact.wa_id;
                        var custName = contact.profile.name;

                        var message = changesValue.messages[0];
                        var recipient_id = message.from;
                        var status = "responded";
                        var messageId = message.context.id;
                        var updateSpRes = await _WhatsappServices.updateWhatsappLogs(businessId, recipient_id, status, messageId, message.button.text,"","");

                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WHATSAPP WEBHOOK " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(updateSpRes));

                    }
                }
                else if (changesValue.statuses != null && changesValue.statuses.Count() > 0)
                {
                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WHATSAPP WEBHOOK " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(changesValue.statuses));

                    var messageStatus = changesValue.statuses[0];
                    var updateSpRes = await _WhatsappServices.updateWhatsappLogs(businessId, messageStatus.recipient_id, messageStatus.status, messageStatus.id,"","","");

                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WHATSAPP WEBHOOK " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(updateSpRes));

                }
                return Ok(response);
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " EXCEPTION WHATSAPP WEBHOOK " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                response.ResponseMessage = ex.Message;
                return Ok(response);
            }
            return Ok(response);
        }

        bool IsDigitsOnly(string str)
        {
            foreach (char c in str)
            {
                if (c < '0' || c > '9')
                    return false;
            }

            return true;
        }

        [HttpGet]
        [Route("v2/whatsappWebhook")]
        public async Task<IActionResult> whatsappWebhookV2Get([FromQuery(Name = "hub.mode")] string hubMode,
                                       [FromQuery(Name = "hub.verify_token")] string hubVerifyToken,
                                       [FromQuery(Name = "hub.challenge")] string hubChallenge)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Templates Not Found", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
            try
            {
                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var userName = User.Identity?.Name;

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();

                var VERIFY_TOKEN = "R6a8HbTlP0uNk5wS9zG2fQ7jX3cVdY1mO4iEhFyDqWsZrCaBgVnMlOpJtHuIxKeL";

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " GET WHATSAPP WEBHOOK " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(hubMode));
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " GET WHATSAPP WEBHOOK " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(hubVerifyToken));
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " GET WHATSAPP WEBHOOK " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(hubChallenge));


                if (hubMode == "subscribe" && hubVerifyToken == VERIFY_TOKEN)
                {
                    // Return plain text (not JSON)
                    return Content(hubChallenge, "text/plain");
                }
                else
                {
                    return Forbid();
                }

                return Content(hubChallenge, "text/plain");
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " EXCEPTION WHATSAPP WEBHOOK " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                response.ResponseMessage = ex.Message;
                return Ok(hubChallenge);
            }
            return Ok(hubChallenge);
        }

        [HttpPost]
        [Route("v2/whatsappWebhook")]
        public async Task<IActionResult> whatsappWebhookV2(WhatsappWebhookRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Templates Not Found", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
            try
            {
                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var userName = User.Identity?.Name;

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();

                /*
                var authObj = await _WhatsappServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }
               
                var clientId = authObj.First().Id.Split("|")[2];
                 */
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WHATSAPP WEBHOOK " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));

                var changesValue = req.entry[0].changes[0].value;
                var businessId = req.entry[0].id;
                var phoneNumberId = changesValue.metadata.phone_number_id;
                var spCredentialsObj = await _WhatsappServices.getWhatsappCredentials2(phoneNumberId);

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WHATSAPP WEBHOOK " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(spCredentialsObj));


                var spCredentialsObj1 = spCredentialsObj.First();

                if (changesValue.messages != null && changesValue.messages.Count() > 0)
                {
                    if (changesValue.messages[0].type == "text")
                    {
                        EmojiUtility emojiUtility = new EmojiUtility();
                        var messageText = emojiUtility.replaceemoji(changesValue.messages[0].text.body); //  changesValue.messages[0].text.body;
                        var messageId = changesValue.messages[0].id;
                        var replyTo = "";
                        if (changesValue.messages[0].context != null)
                        {
                            replyTo = changesValue.messages[0].context.id;
                        }

                        var contact = changesValue.contacts[0];
                        var custMobile = contact.wa_id;
                        var custName = contact.profile.name;

                        if(messageText.Length==4 && IsDigitsOnly(messageText))
                        {
                            var carNumber = messageText;
                            var saveMessage2 = await _WhatsappServices.updateOrderType(custMobile, "last_order");

                            if (saveMessage2.Count() > 0)
                            {
                                var saveMessage1 = saveMessage2.First();
                                var paramArr = saveMessage1.Extra.Split("|");

                                var address = paramArr[0];
                                var orderId = paramArr[1];
                                var custMobile1 = paramArr[2];
                                var custName1 = paramArr[3];
                                var userid = paramArr[4];
                                var flowToken = paramArr[5];
                                var flowId = paramArr[6];
                                var flowCta = paramArr[7];
                                var flowAction = paramArr[8];
                                var screen = paramArr[9];
                                var subtotal = paramArr[10];
                                var deliveryFee = paramArr[11];
                                var otherFee = paramArr[12];
                                var taxes = paramArr[13];
                                var total = paramArr[14];
                                var flowVersion = paramArr[15];

                                var updateCarNumberSPResponse = await _WhatsappServices.updateCarNumberV1(userid,orderId, carNumber);

                                if (updateCarNumberSPResponse.Count() > 0)
                                {
                                    var updateCarNumberSPResponse1 = updateCarNumberSPResponse.First();

                                    if (updateCarNumberSPResponse1.Id == "Y")
                                    {
                                        GeneratePaymentIntentRequest payment = new GeneratePaymentIntentRequest
                                        {
                                            custMobile = custMobile1,
                                            orderId = orderId,
                                            custName = custName1,
                                            userid = spCredentialsObj1.userid
                                        };
                                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK PAYMENT LINK REQUEST " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(payment));

                                        // UtilFunction utilFunction2 = new UtilFunction();

                                        // Doordash
                                        string paymentApiResponse = new UtilFunction().PostMethod2(applicationBaseUrl + "/api/Order/generatePaymentIntent", "YW5sb29rQGdtYWlsLmNvbTpBbmxvb2tAMTIzNDU=", JsonConvert.SerializeObject(payment));
                                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK PAYMENT LINK RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(paymentApiResponse));

                                        // 
                                    }
                                }

                                

                            }
                        }

                        var messageSaveResponse = await _WhatsappServices.insertWhatsappConversationV3(phoneNumberId, custMobile, messageText, messageId, "2", "text", replyTo);

                        if(messageSaveResponse.Count()>0 && messageSaveResponse.First().Id == "YY")
                        {
                            await _webSocketManager.SendMessageToRoom("new_contact", "System", messageText);
                        }
                        await _webSocketManager.SendMessageToRoom("new_conversation", "System", messageText);

                        await _webSocketManager.SendMessageToRoom(custMobile, "System", messageText);

                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WHATSAPP WEBHOOK MESSAGE SAVE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(messageSaveResponse));


                        var spCheckObj = await _WhatsappServices.checkForBlockedUser(phoneNumberId, custMobile);

                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WHATSAPP WEBHOOK CHECK USER " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(spCheckObj));


                        if (spCheckObj.Count() > 0 && spCheckObj.First().Id == "Y")
                        {
                            if (messageText.ToLower().StartsWith("hi") || (messageText.ToLower().StartsWith("hello") && !messageText.ToLower().StartsWith("hello,")) || messageText.ToLower().StartsWith("order") || messageText.ToLower().StartsWith("hey"))
                            {

                                var spTemplateMessageObj = await _WhatsappServices.getTemplateFromLibrary(spCredentialsObj1.userid, "hi_greeting");
                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WHATSAPP WEBHOOK " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(spTemplateMessageObj));

                                var utilFunction = new WhatsappUtils();
                                var requestUrl = "https://graph.facebook.com/v17.0/" + spCredentialsObj1.phone_no_id + "/messages";
                                var sendGridToken = spCredentialsObj1.token;

                                if (spTemplateMessageObj.Count() > 0)
                                {
                                    var templateList = spTemplateMessageObj.ToList();
                                    foreach (var spTemplateMessageObj1 in templateList)
                                    {
                                        // var spTemplateMessageObj1 = spTemplateMessageObj.First();
                                        //  https://graph.facebook.com/v17.0/114303904624110/messages

                                        if (spTemplateMessageObj1.template_type == "catalogue")
                                        {
                                            if (spCredentialsObj1.phone_no_id == "367337503136198")
                                            {
                                                // New Order Flow

                                                var orderGenerate = await _WhatsappServices.generateOrder(phoneNumberId,custMobile);
                                                if (orderGenerate.Count() > 0)
                                                {
                                                    var orderGenerate1 = orderGenerate.First().Extra;
                                                    var link = "https://www.kamalchickencorner.com/anlook/order" + "?mobile=" + custMobile + "&userid=" + spCredentialsObj1.userid + "&orderid=" + orderGenerate1;
                                                    var apiRequest = new SendPaymentLinkAPIRequest
                                                    {
                                                        messaging_product = "whatsapp",
                                                        recipient_type = "individual",
                                                        to = custMobile,
                                                        type = "interactive",
                                                        interactive = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIInteractive
                                                        {
                                                            type = "cta_url",
                                                            body = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIBody
                                                            {
                                                                text = "Tap the button below to order."
                                                            },
                                                            action = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIAction
                                                            {
                                                                name = "cta_url",
                                                                parameters = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIParameters
                                                                {
                                                                    display_text = "Order Now",
                                                                    url = link
                                                                }
                                                            }
                                                        }
                                                    };

                                                    var payload = JsonConvert.SerializeObject(apiRequest);
                                                    var whatsappUtilFunction = new WhatsappUtils();
                                                    var messageResponse = whatsappUtilFunction.sendMessage(requestUrl, sendGridToken, payload);
                                                }

                                            }
                                            else
                                            {
                                                var apiRequest = new WhatsappHiReplyAPIRequest
                                                {
                                                    messaging_product = "whatsapp",
                                                    recipient_type = "individual",

                                                    interactive = new WhatsappHiReplyAPIRequest.Interactive
                                                    {
                                                        type = "catalog_message",
                                                        body = new WhatsappHiReplyAPIRequest.Body
                                                        {
                                                            text = spTemplateMessageObj1.message
                                                        },
                                                        action = new WhatsappHiReplyAPIRequest.Action
                                                        {
                                                            name = "catalog_message"
                                                        },
                                                        footer = new WhatsappHiReplyAPIRequest.Footer
                                                        {
                                                            text = "Best grocery deals on WhatsApp!"
                                                        }
                                                    },
                                                    to = custMobile,
                                                    type = "interactive"
                                                };

                                                var payload = JsonConvert.SerializeObject(apiRequest);
                                                var apiResponse = utilFunction.sendMessage(requestUrl, sendGridToken, payload);
                                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse);

                                                await _WhatsappServices.insertWhatsappConversationV3(phoneNumberId, custMobile, spTemplateMessageObj1.message, "", "1", "catalogue", replyTo);



                                            }

                                        }
                                        else if (spTemplateMessageObj1.template_type == "text")
                                        {
                                            var apiRequest2 = new SendInstantMessageAPIRequest
                                            {
                                                messaging_product = "whatsapp",
                                                recipient_type = "individual",
                                                text = new SendInstantMessageAPIRequest.SendInstantMessageAPIText
                                                {
                                                    body = spTemplateMessageObj1.message,
                                                    preview_url = true,
                                                },
                                                to = custMobile,
                                                type = "text"
                                            };

                                            var payload2 = JsonConvert.SerializeObject(apiRequest2);

                                            var apiResponse2 = utilFunction.sendMessage(requestUrl, sendGridToken, payload2);

                                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY 2" + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse2);

                                            await _WhatsappServices.insertWhatsappConversationV3(phoneNumberId, custMobile, spTemplateMessageObj1.message, "", "1", "text", replyTo);

                                        }
                                        else if (spTemplateMessageObj1.template_type == "order_flow")
                                        {
                                            var libraryMessage = spTemplateMessageObj1.message;
                                            var libraryMessageArr = libraryMessage.Split("|");
                                            var businessName = libraryMessageArr[0];
                                            var orderLink = libraryMessageArr[1];
                                            var message = string.Format("Hello {0}, 👋 \n Thank you for choosing {1}! 🍽️ We’re delighted to serve you delicious meals. \nYou can place your order by replying to this message or visiting our menu: [menu link].\nLet us know if you have any special requests. Enjoy your meal! 😃🍕🥗🍛 \nLooking forward to serving you! \n{1} Team", custName, businessName);

                                            // New Order Flow

                                            var orderGenerate = await _WhatsappServices.generateOrder(phoneNumberId,custMobile);
                                            if (orderGenerate.Count() > 0)
                                            {
                                                var orderGenerate1 = orderGenerate.First().Extra;
                                                var link = /* "https://www.kamalchickencorner.com/anlook/order" */
                orderLink + "?mobile=" + custMobile + "&userid=" + spCredentialsObj1.userid + "&orderid=" + orderGenerate1 +"&restaurantNumber="+ spCredentialsObj1.phone_no;
                                                var apiRequest = new SendPaymentLinkAPIRequest
                                                {
                                                    messaging_product = "whatsapp",
                                                    recipient_type = "individual",
                                                    to = custMobile,
                                                    type = "interactive",
                                                    interactive = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIInteractive
                                                    {
                                                        type = "cta_url",
                                                        body = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIBody
                                                        {
                                                            text = message
                                                        },
                                                        action = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIAction
                                                        {
                                                            name = "cta_url",
                                                            parameters = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIParameters
                                                            {
                                                                display_text = "Order Now",
                                                                url = link
                                                            }
                                                        }
                                                    }
                                                };

                                                var payload = JsonConvert.SerializeObject(apiRequest);
                                                var whatsappUtilFunction = new WhatsappUtils();
                                                var messageResponse = whatsappUtilFunction.sendMessage(requestUrl, sendGridToken, payload);

                                                await _WhatsappServices.insertWhatsappConversationV3(phoneNumberId, custMobile, link, "", "1", "catalogue", replyTo);
                                            }
                                        }
                                        else if (spTemplateMessageObj1.template_type == "order_flow_v3")
                                        {
                                            var libraryMessage = spTemplateMessageObj1.message;
                                            var libraryMessageArr = libraryMessage.Split("|");
                                            var businessName = libraryMessageArr[0];
                                            var orderLink = libraryMessageArr[1];
                                            // var message = string.Format("Hello {0}, 👋 \n Thank you for choosing {1}! 🍽️ Could you please let us know how you'd like to proceed?\nChoose your preference below: \n{1} Team", custName, businessName);
                                            var message = string.Format("Hi {0}, 👋 \n🌟 Welcome to {1} 🌟 \n🍔 Ab 200 ka khaana, ₹300 mei kyu lena?. \nWith us, you always get lower prices than Swiggy & Zomato 🚀.\n🎉 Plus, enjoy exclusive discounts only for our direct customers! \n📲 Order now through our WhatsApp Bot and save more! \n{1} Team", custName, businessName);

                                            // New Order Flow
                                            var spTemplateOrderConfigObj = await _WhatsappServices.getTemplateFromLibrary(spCredentialsObj1.userid, "order_config_types");

                                            if (spTemplateOrderConfigObj.Count() > 0)
                                            {

                                                //  https://graph.facebook.com/v17.0/114303904624110/messages
                                                var requestUrl22 = "https://graph.facebook.com/v17.0/" + spCredentialsObj1.phone_no_id + "/messages";
                                                var sendGridToken22 = spCredentialsObj1.token;


                                                var spTemplateOrderConfigObj1 = spTemplateOrderConfigObj.First();
                                                var orderTypes = spTemplateOrderConfigObj1.message;

                                                var payload = utilFunction.createTemplatePayLoads("order_type_options_v3", new string[] { custMobile, orderTypes , message }); ;

                                                var apiResponse = utilFunction.sendMessage(requestUrl22, sendGridToken, payload);

                                                var responseObj = JsonConvert.DeserializeObject<ExecuteTemplateApiResponse>(apiResponse);

                                                var trackId = responseObj.messages[0].id;

                                                var orderTypesArr = orderTypes.Split(" | ");
                                                if (orderTypesArr.Length > 0)
                                                {
                                                    await _WhatsappServices.insertWhatsappConversationV3(phoneNumberId, custMobile, "Please Select Your Prefrence", trackId, "1", "text", "");

                                                    foreach (var option in orderTypesArr)
                                                    {
                                                        await _WhatsappServices.insertWhatsappConversationV3(phoneNumberId, custMobile, option, "", "1", "button", "");

                                                    }
                                                }

                                                await _WhatsappServices.orderMessagesCountV1(spCredentialsObj1.phone_no_id, custMobile);

                                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " META RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(responseObj));

                                            }
                                        }
                                        else if (spTemplateMessageObj1.template_type == "order_flow_v2")
                                        {
                                            var libraryMessage = spTemplateMessageObj1.message;
                                            var libraryMessageArr = libraryMessage.Split("|");
                                            var businessName = libraryMessageArr[0];
                                            var orderLink = libraryMessageArr[1];
                                            // var message = string.Format("Hello {0}, 👋 \n Thank you for choosing {1}! 🍽️ We’re delighted to serve you delicious meals. \nYou can place your order by replying to this message or visiting our menu: [menu link].\nLet us know if you have any special requests. Enjoy your meal! 😃🍕🥗🍛 \nLooking forward to serving you! \n{1} Team", custName, businessName);
                                            var message = string.Format("Hi {0}, 👋 \n🌟 Welcome to {1} 🌟 \n🍔 Ab 200 ka khaana, ₹300 mei kyu lena?. \nWith us, you always get lower prices than Swiggy & Zomato 🚀.\n🎉 Plus, enjoy exclusive discounts only for our direct customers! \n📲 Order now through our WhatsApp Bot and save more! \n{1} Team", custName, businessName);

                                            // New Order Flow

                                            var orderGenerate = await _WhatsappServices.generateOrder(phoneNumberId, custMobile);
                                            if (orderGenerate.Count() > 0)
                                            {
                                                var orderGenerate1 = orderGenerate.First().Extra;
                                                var link = /* "https://www.kamalchickencorner.com/anlook/order" */ orderLink + "?mobile=" + custMobile + "&userid=" + spCredentialsObj1.userid + "&orderid=" + orderGenerate1 + "&restaurantNumber=" + spCredentialsObj1.phone_no;
                                                var apiRequest = new SendPaymentLinkAPIRequest
                                                {
                                                    messaging_product = "whatsapp",
                                                    recipient_type = "individual",
                                                    to = custMobile,
                                                    type = "interactive",
                                                    interactive = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIInteractive
                                                    {
                                                        type = "cta_url",
                                                        body = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIBody
                                                        {
                                                            text = message
                                                        },
                                                        action = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIAction
                                                        {
                                                            name = "cta_url",
                                                            parameters = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIParameters
                                                            {
                                                                display_text = "Order Now",
                                                                url = link
                                                            }
                                                        }
                                                    }
                                                };

                                                var payload = JsonConvert.SerializeObject(apiRequest);
                                                var whatsappUtilFunction = new WhatsappUtils();
                                                var messageResponse = whatsappUtilFunction.sendMessage(requestUrl, sendGridToken, payload);

                                                await _WhatsappServices.insertWhatsappConversationV3(phoneNumberId, custMobile, link, "", "1", "catalogue", replyTo);
                                            }
                                        }
                                        else if (spTemplateMessageObj1.template_type == "flow2")
                                        {
                                            var libraryMessage = spTemplateMessageObj1.message;
                                            var libraryMessageArr = libraryMessage.Split("|");
                                            var businessName = libraryMessageArr[0];
                                            var message = string.Format("Hello {0},\n\n🌟 Welcome to {1}! 🌟 \n\nDiscover the secrets of your stars and unlock the path to success, love, and happiness. Explore our exclusive astrology services below.\n\n📅 Book your session today and let the stars guide you!", custName, businessName);

                                            var payload = utilFunction.createTemplatePayLoads("business_services_options_2", new string[] { custMobile, "new_appointment,last_appointment,call_now", message }); ;
                                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WHATSAPP WEBHOOK " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + payload);

                                            var apiResponse = utilFunction.sendMessage(requestUrl, sendGridToken, payload);

                                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WHATSAPP WEBHOOK " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse);

                                            var responseObj = JsonConvert.DeserializeObject<ExecuteTemplateApiResponse>(apiResponse);
                                        }
                                        else if (spTemplateMessageObj1.template_type == "flow")
                                        {
                                            var libraryMessage = spTemplateMessageObj1.message;
                                            var libraryMessageArr = libraryMessage.Split("|");
                                            var businessName = libraryMessageArr[0];
                                            var message = string.Format("Hello {0},\n\n🌟 Welcome to {1}! 🌟 \n\nDiscover the secrets of your stars and unlock the path to success, love, and happiness. Explore our exclusive astrology services below.\n\n📅 Book your session today and let the stars guide you!", custName, businessName);

                                            var apiRequest = new WhatsappHiReplyAPIRequest
                                            {
                                                messaging_product = "whatsapp",
                                                recipient_type = "individual",

                                                interactive = new WhatsappHiReplyAPIRequest.Interactive
                                                {
                                                    type = "catalog_message",
                                                    body = new WhatsappHiReplyAPIRequest.Body
                                                    {
                                                        text = message
                                                    },
                                                    action = new WhatsappHiReplyAPIRequest.Action
                                                    {
                                                        name = "catalog_message"
                                                    },
                                                    footer = new WhatsappHiReplyAPIRequest.Footer
                                                    {
                                                        text = "Best grocery deals on WhatsApp!"
                                                    }
                                                },
                                                to = custMobile,
                                                type = "interactive"
                                            };

                                            var payload = JsonConvert.SerializeObject(apiRequest);
                                            var apiResponse = utilFunction.sendMessage(requestUrl, sendGridToken, payload);
                                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse);

                                            await _WhatsappServices.insertWhatsappConversationV3(phoneNumberId, custMobile, spTemplateMessageObj1.message, "", "1", "catalogue", replyTo);

                                            var apiRequest2 = new SendPaymentLinkAPIRequest
                                            {
                                                messaging_product = "whatsapp",
                                                recipient_type = "individual",
                                                to = custMobile,
                                                type = "interactive",
                                                interactive = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIInteractive
                                                {
                                                    type = "cta_url",

                                                    body = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIBody
                                                    {
                                                        text = "Download App"
                                                    },
                                                    action = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIAction
                                                    {
                                                        name = "cta_url",
                                                        parameters = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIParameters
                                                        {
                                                            display_text = "Download App",
                                                            url = "https://play.google.com/store/apps/details?id=com.app.astroraag"
                                                        }
                                                    }
                                                }
                                            };

                                            var payload2 = JsonConvert.SerializeObject(apiRequest2);
                                            var whatsappUtilFunction = new WhatsappUtils();
                                            var messageResponse = whatsappUtilFunction.sendMessage(requestUrl, sendGridToken, payload2);

                                            var apiRequest3 = new SendPaymentLinkAPIRequest
                                            {
                                                messaging_product = "whatsapp",
                                                recipient_type = "individual",
                                                to = custMobile,
                                                type = "interactive",
                                                interactive = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIInteractive
                                                {
                                                    type = "cta_url",

                                                    body = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIBody
                                                    {
                                                        text = "Visit Website"
                                                    },
                                                    action = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIAction
                                                    {
                                                        name = "cta_url",
                                                        parameters = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIParameters
                                                        {
                                                            display_text = "Visit Website",
                                                            url = "https://astroraag.com"
                                                        }
                                                    }
                                                }
                                            };

                                            var payload3 = JsonConvert.SerializeObject(apiRequest3);
                                            var messageResponse2 = whatsappUtilFunction.sendMessage(requestUrl, sendGridToken, payload3);
                                        }
                                    }

                                }

                            }
                            else if (messageText.ToLower().Contains("table no.") || messageText.Contains("Table No.") || messageText.Contains("Table No"))
                            {
                                string message = messageText;
                                string pattern = @"Table No\. (\d+)";

                                // Use Regex to find the table number
                                Match match = Regex.Match(message, pattern);
                                if (match.Success)
                                {
                                    string tableNumber = match.Groups[1].Value;

                                    var spTableReservationObj3 = await _WhatsappServices.reserveOrderTable(spCredentialsObj1.userid, custMobile, tableNumber);

                                    var spTemplateMessageObj = await _WhatsappServices.getTemplateFromLibrary(spCredentialsObj1.userid, "hi_greeting_2");
                                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WHATSAPP WEBHOOK TABLE FLOW " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(spTemplateMessageObj));

                                    var utilFunction = new WhatsappUtils();
                                    var requestUrl = "https://graph.facebook.com/v17.0/" + spCredentialsObj1.phone_no_id + "/messages";
                                    var sendGridToken = spCredentialsObj1.token;

                                    if (spTemplateMessageObj.Count() > 0)
                                    {
                                        var templateList = spTemplateMessageObj.ToList();
                                        foreach (var spTemplateMessageObj1 in templateList)
                                        {
                                            if (spTemplateMessageObj1.template_type == "order_flow" || spTemplateMessageObj1.template_type == "dining_flow")
                                            {
                                                var libraryMessage = spTemplateMessageObj1.message;
                                                var libraryMessageArr = libraryMessage.Split("|");
                                                var businessName = libraryMessageArr[0];
                                                var orderLink = libraryMessageArr[1];
                                                
                                                message = string.Format("Hello {0}, 👋 \n Thank you for choosing {1}! 🍽️ We’re delighted to serve you delicious meals. \nYou can place your order by replying to this message or visiting our menu: [menu link].\nLet us know if you have any special requests. Enjoy your meal! 😃🍕🥗🍛 \nLooking forward to serving you! \n{1} Team", custName, businessName);

                                                // New Order Flow

                                                // var orderGenerate = await _WhatsappServices.generateOrder(phoneNumberId,custMobile);
                                                var orderGenerate = await _WhatsappServices.generateOrderV1(phoneNumberId, custMobile, "dining", "");
                                                if (orderGenerate.Count() > 0)
                                                {
                                                    var orderGenerate1 = orderGenerate.First().Extra.Split("|")[0];
                                                    // var orderGenerate1 = orderGenerate.First().Extra;
                                                    var link = /* "https://www.kamalchickencorner.com/anlook/order" */ orderLink + "?mobile=" + custMobile + "&userid=" + spCredentialsObj1.userid + "&orderid=" + orderGenerate1 + "&restaurantNumber=" + spCredentialsObj1.phone_no;
                                                    var apiRequest = new SendPaymentLinkAPIRequest
                                                    {
                                                        messaging_product = "whatsapp",
                                                        recipient_type = "individual",
                                                        to = custMobile,
                                                        type = "interactive",
                                                        interactive = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIInteractive
                                                        {
                                                            type = "cta_url",
                                                            body = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIBody
                                                            {
                                                                text = message
                                                            },
                                                            action = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIAction
                                                            {
                                                                name = "cta_url",
                                                                parameters = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIParameters
                                                                {
                                                                    display_text = "Order Now",
                                                                    url = link
                                                                }
                                                            }
                                                        }
                                                    };

                                                    var payload = JsonConvert.SerializeObject(apiRequest);
                                                    var whatsappUtilFunction = new WhatsappUtils();
                                                    var messageResponse = whatsappUtilFunction.sendMessage(requestUrl, sendGridToken, payload);
                                                    await _WhatsappServices.orderMessagesCountV1(spCredentialsObj1.phone_no_id, custMobile);
                                                }
                                            }
                                        }

                                    }

                                }
                            }
                            else if (messageText.ToLower().Contains("table_no."))
                            {
                                string message = messageText;
                                string pattern = @"Table No\. (\d+)";

                                // Use Regex to find the table number
                                Match match = Regex.Match(message, pattern);
                                if (match.Success)
                                {
                                    string tableNumber = match.Groups[1].Value;

                                    var spTableReservationObj3 = await _WhatsappServices.reserveOrderTable(spCredentialsObj1.userid, custMobile, tableNumber);

                                    if (spTableReservationObj3.Count() > 0)
                                    {
                                        var spTableReservationObj31 = spTableReservationObj3.First();



                                        if (spTableReservationObj31.Id == "Y")
                                        {
                                            var paramArr = spTableReservationObj31.Extra.Split("|");

                                            // Define your variables
                                            string reservationDate = paramArr[1];
                                            string reservationTime = paramArr[2];
                                            string numberOfGuests = "NA";
                                            string restaurantContactNumber = paramArr[4];
                                            string restaurantName = paramArr[3];

                                            // Use string interpolation to replace placeholders
                                            var requestUrl = "https://graph.facebook.com/v17.0/" + spCredentialsObj1.phone_no_id + "/messages";
                                            var sendGridToken = spCredentialsObj1.token;
                                            var utilFunction = new WhatsappUtils();
                                            var payload = utilFunction.createTemplatePayLoads("catelog_shoot", new string[] { custMobile, "Hello there! curious to see what we’ve got. Check out our catalog and explore all the amazing options! Tap the link below to start browsing and find your favorites!" });



                                            var apiResponse = utilFunction.sendMessage(requestUrl, sendGridToken, payload);
                                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse);

                                        }

                                    }

                                }
                            }


                        }
                       
                        // var custNameWithoutEmojis = WhatsappUtils.RemoveEmojis(custName);
                        var custNameWithoutEmojis = emojiUtility.replaceemoji(custName);

                        custMobile = custMobile.Replace("+", "");
                        custMobile = custMobile.Replace(" ", "");

                        var spContactInsert = await _WhatsappServices.insertContactFromWhatsappResponse(phoneNumberId, custMobile, custNameWithoutEmojis);
                    }
                    else if (changesValue.messages[0].type == "order2")
                    {
                        var order = changesValue.messages[0].order;
                        var contact = changesValue.contacts[0];
                        var custMobile = contact.wa_id;
                        var custName = contact.profile.name;
                        var catalogId = order.catalog_id;
                        var orders = order.product_items;
                        var orderId = changesValue.messages[0].timestamp;
                        phoneNumberId = changesValue.metadata.phone_number_id;

                        foreach (var item in orders)
                        {
                            response.ResponseCode = "00";
                            response.ResponseCode = "Catalog Inserted";
                            await _WhatsappServices.insertCatelogOrder(req.entry[0].id, catalogId, item.product_retailer_id, Convert.ToString(item.quantity), Convert.ToString(item.item_price), item.currency, custMobile, custName, JsonConvert.SerializeObject(req), orderId, phoneNumberId, "");
                        }

                        //  https://graph.facebook.com/v17.0/114303904624110/messages
                        var requestUrl = "https://graph.facebook.com/v17.0/" + spCredentialsObj1.phone_no_id + "/messages";
                        var sendGridToken = spCredentialsObj1.token;

                        var apiRequest = new WhatsappHiReplyAPIRequest
                        {
                            messaging_product = "whatsapp",
                            recipient_type = "individual",
                            interactive = new WhatsappHiReplyAPIRequest.Interactive
                            {
                                type = "location_request_message",
                                body = new WhatsappHiReplyAPIRequest.Body
                                {
                                    text = "Please provide delivery address. You can either manually *enter an address* or *share your current location*."
                                },
                                action = new WhatsappHiReplyAPIRequest.Action
                                {
                                    name = "send_location"
                                }
                            },
                            to = custMobile,
                            type = "interactive"
                        };

                        var payload = JsonConvert.SerializeObject(apiRequest);
                        var utilFunction = new WhatsappUtils();
                        var apiResponse = utilFunction.sendMessage(requestUrl, sendGridToken, payload);


                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse);


                    }
                    else if (changesValue.messages[0].type == "order3")
                    {
                        var order = changesValue.messages[0].order;
                        var contact = changesValue.contacts[0];
                        var custMobile = contact.wa_id;
                        var custName = contact.profile.name;
                        var catalogId = order.catalog_id;
                        var orders = order.product_items;
                        var orderId = changesValue.messages[0].timestamp;
                        phoneNumberId = changesValue.metadata.phone_number_id;
                        var insertObjs = new List<InsertCatelogOrderSPResponse>();
                        foreach (var item in orders)
                        {
                            response.ResponseCode = "00";
                            response.ResponseCode = "Catalog Inserted";
                            var insertObj = await _WhatsappServices.insertCatelogOrder(req.entry[0].id, catalogId, item.product_retailer_id, Convert.ToString(item.quantity), Convert.ToString(item.item_price), item.currency, custMobile, custName, JsonConvert.SerializeObject(req), orderId, phoneNumberId, "");
                            insertObjs.Add(insertObj.First());
                        }

                        if (insertObjs.Count() > 0 && insertObjs.First().Extra != "")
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
                                    type = "button",
                                    body = new RequestAddressMetaBody
                                    {
                                        text = "Are you wanted to continue with the previously used address: " + insertObjs.First().Extra + "?"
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


                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse);

                        }



                    }
                    else if (changesValue.messages[0].type == "order")
                    {
                        var order = changesValue.messages[0].order;
                        var contact = changesValue.contacts[0];
                        var custMobile = contact.wa_id;
                        var custName = contact.profile.name;
                        var catalogId = order.catalog_id;
                        var orders = order.product_items;
                        var orderId = changesValue.messages[0].timestamp;
                        phoneNumberId = changesValue.metadata.phone_number_id;


                        var orderGenerate = await _WhatsappServices.generateOrder(phoneNumberId,custMobile);
                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY ORDER ITEMS " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(orders));

                        if (orderGenerate.Count() > 0)
                        {
                            var orderGenerate1 = orderGenerate.First();
                            var orderId2 = orderGenerate1.Extra;
                            // var trackId = responseObj.messages[0].id;
                            var insertObjs = new List<InsertCatelogOrderSPResponse>();
                            int itemCount = 0;
                            decimal orderPrice = 0;
                            foreach (var item in orders)
                            {
                                response.ResponseCode = "00";
                                response.ResponseCode = "Catalog Inserted";
                                var insertObj = await _WhatsappServices.insertCatelogOrder(req.entry[0].id, catalogId, item.product_retailer_id, Convert.ToString(item.quantity), Convert.ToString(item.item_price), item.currency, custMobile, custName, JsonConvert.SerializeObject(req), orderId2, phoneNumberId, "");
                                insertObjs.Add(insertObj.First());
                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY ORDER SINGLE ITEM " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(item));
                                itemCount += 1;
                                orderPrice += (item.quantity * item.item_price);
                            }

                            var replyTo = "";
                            if (changesValue.messages[0].context != null)
                            {
                                replyTo = changesValue.messages[0].context.id;
                            }
                            string messageText = itemCount + " items \n"
                                 + $"Rs. {orderPrice:F2}"
                                + " (estimated total)";
                            await _WhatsappServices.insertWhatsappConversationV3(phoneNumberId, custMobile, messageText, changesValue.messages[0].id, "2", "catelogue_order", replyTo);



                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY ORDER SINGLE ITEM " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(insertObjs));

                            if (insertObjs.Count() > 0 && insertObjs.First().Extra.Contains("|"))
                            {
                                var spResParams = insertObjs.First().Extra.Split("|");
                                var orderType = spResParams[0];
                                var customerName = spResParams[2];

                                if (orderType == "dinning")
                                {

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
                                            await _WhatsappServices.insertWhatsappConversationV3(phoneNumberId, custMobile, "Please Select Your Prefrence", trackId, "1", "text", "");

                                            foreach (var option in orderTypesArr)
                                            {
                                                await _WhatsappServices.insertWhatsappConversationV3(phoneNumberId, custMobile, option, "", "1", "button", "");

                                            }
                                        }

                                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " META RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(responseObj));

                                    }

                                }
                            }


                        }


                    }
                    else if (changesValue.messages[0].type == "location")
                    {

                        var contact = changesValue.contacts[0];
                        var custMobile = contact.wa_id;
                        var custName = contact.profile.name;
                        var latitude = changesValue.messages[0].location.latitude;
                        var longitude = changesValue.messages[0].location.longitude;

                        var updateOrderAddressSPRes = await _WhatsappServices.updateCatelogOrderLocation(req.entry[0].id, custMobile, latitude, longitude, "1");



                        //  https://graph.facebook.com/v17.0/114303904624110/messages
                        var requestUrl = "https://graph.facebook.com/v17.0/" + spCredentialsObj1.phone_no_id + "/messages";
                        var sendGridToken = spCredentialsObj1.token;

                        var apiRequest2 = new SendInstantMessageAPIRequest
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

                        var payload = JsonConvert.SerializeObject(apiRequest2);
                        var utilFunction = new WhatsappUtils();
                        // var apiResponse = utilFunction.sendMessage(requestUrl, sendGridToken, payload);

                        await _WhatsappServices.orderMessagesCountV1(spCredentialsObj1.phone_no_id, custMobile);

                        // Customize your order
                        if (updateOrderAddressSPRes.Count() > 0 && updateOrderAddressSPRes.First().Extra.Contains("|"))
                        {
                            var updateAdressParams = updateOrderAddressSPRes.First().Extra.Split("|");
                            var orderId2 = updateAdressParams[1];
                            var message = "Customize you order according to your test";
                            var payload2 = utilFunction.createTemplatePayLoads("customize_your_test", new string[] { custMobile, message });
                            /*
                            var apiResponse2 = utilFunction.sendMessage(requestUrl, sendGridToken, payload2);

                            var responseObj2 = JsonConvert.DeserializeObject<ExecuteTemplateApiResponse>(apiResponse2);

                            var trackId2 = responseObj2.messages[0].id;

                            await _WhatsappServices.attachOrderTrackingId(orderId2, trackId2, "customize_order");

                            */
                        }

                        //

                       // CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse);

                    }
                    else if (changesValue.messages[0].type == "interactive" && changesValue.messages[0].interactive.type == "nfm_reply")
                    {

                        var contact = changesValue.contacts[0];
                        var custMobile = contact.wa_id;
                        var custName = contact.profile.name;


                        if (changesValue.messages[0].interactive.nfm_reply.name == "flow")
                        {
                            var json = changesValue.messages[0].interactive.nfm_reply.response_json;
                            var nfmReplyData = JsonConvert.DeserializeObject<Dictionary<string, dynamic>>(json);
                            // Accessing values
                            var flowToken2 = nfmReplyData["flow_token"];

                            if (flowToken2 == "provide_address")
                            {
                                var address2 = nfmReplyData["address"];
                                var landmark = nfmReplyData["landmark"];
                                var city = nfmReplyData["city"];
                                var pincode = nfmReplyData["pincode"];
                                var formattedAddress = "";
                                if (address2 != null)
                                {
                                    formattedAddress += address2 + " , ";
                                }
                                if (landmark != null)
                                {
                                    formattedAddress += landmark + " ,  ";
                                }

                                if (city != null)
                                {
                                    formattedAddress += city + " ";
                                }
                                if (pincode != null)
                                {
                                    formattedAddress += pincode + " ";
                                }

                                var saveMessage2 = await _WhatsappServices.updateOrderTrackIdResponse(custMobile, "insert_address", formattedAddress);



                                var saveMessage = await _WhatsappServices.updateOrderType(custMobile, "last_order");

                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(saveMessage));

                                if (saveMessage.Count() > 0)
                                {
                                    var saveMessage1 = saveMessage.First();
                                    var paramArr = saveMessage1.Extra.Split("|");

                                    var address = paramArr[0];
                                    var orderId = paramArr[1];
                                    decimal deliveryFee = 0;
                                    if (custMobile.StartsWith("1") || custMobile.Contains("9168805979"))
                                    {
                                        var spOrderObj = await _WhatsappServices.getOrderDetailsForDoordash(orderId);

                                        if (spOrderObj.Count() > 0)
                                        {
                                            var spOrderObj1 = spOrderObj.First();

                                            if (spOrderObj1.Id == "Y")
                                            {
                                                var resParam = spOrderObj1.Extra.Split("|");
                                                var external_delivery_id = resParam[0];
                                                var pickup_address = resParam[1];
                                                var pickup_business_name = resParam[2];
                                                var pickup_phone_number = resParam[3];
                                                var pickup_external_business_id = resParam[4];
                                                var pickup_external_store_id = resParam[5];
                                                var dropoff_address = resParam[6];

                                                string requestUrlDoordash = "https://openapi.doordash.com/drive/v2/quotes";
                                                var apiResponseDoordash = new DoordashUtil().fetchQuote(requestUrlDoordash, external_delivery_id, pickup_address, pickup_business_name, pickup_phone_number, pickup_external_business_id, pickup_external_store_id, dropoff_address);
                                                var apiResponseDecoded = JsonConvert.DeserializeObject<Objects.Response.Doordash.CreateQuoteResponse>(apiResponseDoordash);

                                                deliveryFee = Convert.ToDecimal(apiResponseDecoded.order_value) / 100;

                                                await _WhatsappServices.updateOrderTrackIdResponse(custMobile, "delivery_fee_update", Convert.ToString(apiResponseDecoded.order_value));

                                            }
                                        }
                                    }


                                    var custMobile1 = paramArr[2];
                                    var custName1 = paramArr[3];
                                    var userid = paramArr[4];
                                    var flowToken = paramArr[5];
                                    var flowId = paramArr[6];
                                    var flowCta = paramArr[7];
                                    var flowAction = paramArr[8];
                                    var screen = paramArr[9];
                                    var subtotal = Convert.ToString("Subtotal          : " + paramArr[10]);
                                    var deliveryFee2 = Convert.ToString("Delivery Fee      : " + deliveryFee);
                                    var otherFee = Convert.ToString("Other Fee         : " + paramArr[12]);
                                    var taxes = Convert.ToString("Taxes             : " + paramArr[13]);
                                    var total = Convert.ToString("Total             : " + (deliveryFee + Convert.ToDecimal(paramArr[10])));
                                    var flowVersion = paramArr[15];


                                    // FLOW
                                    //  https://graph.facebook.com/v17.0/114303904624110/messages
                                    var flowRequestUrl = "https://graph.facebook.com/v17.0/" + spCredentialsObj1.phone_no_id + "/messages";
                                    var sendGridToken2 = spCredentialsObj1.token;
                                    var utilFunction = new WhatsappUtils();
                                    var payload = utilFunction.createTemplatePayLoads("order_flow_send", new string[] { custMobile, "Confirm Your Order", flowToken, flowId, flowCta, flowAction, screen, subtotal, deliveryFee2, otherFee, taxes, total, flowVersion });



                                    var apiResponse2 = utilFunction.sendMessage(flowRequestUrl, sendGridToken2, payload);

                                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse2);

                                }

                            }
                            else
                            {

                                var kitchenNotes = "";
                                if (nfmReplyData.ContainsKey("question2RadioButtons"))
                                {
                                    var spice = nfmReplyData["question2RadioButtons"];
                                    kitchenNotes += "Spice :" + spice + " ";
                                }
                                if (nfmReplyData.ContainsKey("question3RadioButtons"))
                                {
                                    var sweet = nfmReplyData["question3RadioButtons"];
                                    kitchenNotes += "Sweetness :" + sweet + " ";
                                }

                                var saveMessage = await _WhatsappServices.updateOrderTrackIdResponse(custMobile, "customize_test", kitchenNotes);

                                var saveMessage2 = await _WhatsappServices.updateOrderType(custMobile, "last_order");

                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK LAST ORDER " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(saveMessage2));


                                if (saveMessage2.Count() > 0)
                                {
                                    var saveMessage1 = saveMessage2.First();
                                    var paramArr = saveMessage1.Extra.Split("|");

                                    var address = paramArr[0];
                                    var orderId = paramArr[1];
                                    var custMobile1 = paramArr[2];
                                    var custName1 = paramArr[3];
                                    var userid = paramArr[4];
                                    var flowToken = paramArr[5];
                                    var flowId = paramArr[6];
                                    var flowCta = paramArr[7];
                                    var flowAction = paramArr[8];
                                    var screen = paramArr[9];
                                    var subtotal = paramArr[10];
                                    var deliveryFee = paramArr[11];
                                    var otherFee = paramArr[12];
                                    var taxes = paramArr[13];
                                    var total = paramArr[14];
                                    var flowVersion = paramArr[15];

                                    GeneratePaymentIntentRequest payment = new GeneratePaymentIntentRequest
                                    {
                                        custMobile = custMobile1,
                                        orderId = orderId,
                                        custName = custName1,
                                        userid = spCredentialsObj1.userid
                                    };
                                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK PAYMENT LINK REQUEST " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(payment));

                                    // UtilFunction utilFunction2 = new UtilFunction();

                                    // Doordash
                                    string paymentApiResponse = new UtilFunction().PostMethod2(applicationBaseUrl + "/api/Order/generatePaymentIntent", "YW5sb29rQGdtYWlsLmNvbTpBbmxvb2tAMTIzNDU=", JsonConvert.SerializeObject(payment));
                                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK PAYMENT LINK RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(paymentApiResponse));

                                    // 

                                }
                            }

                        }
                        else
                        {
                            var address_json = changesValue.messages[0].interactive.nfm_reply.response_json;
                            var address_body = changesValue.messages[0].interactive.nfm_reply.body;

                            var addressJsonDecoded = new WhatsappOrderAddressFormValuesRequest();

                            string addressString = "";

                            try
                            {
                                addressJsonDecoded = JsonConvert.DeserializeObject<WhatsappOrderAddressFormValuesRequest>(address_json);
                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK ADDRESS DECODE 1" + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(addressJsonDecoded));
                                if(addressJsonDecoded!=null && addressJsonDecoded.values!= null)
                                {
                                    addressString = WhatsappUtils.formatAddress(addressJsonDecoded);
                                }
                                else
                                {
                                    var addressJsonDecoded2 = JsonConvert.DeserializeObject<WhatsappOrderAddressFormValuesValues>(address_json);

                                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK ADDRESS DECODE 2" + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(addressJsonDecoded2));
                                    addressJsonDecoded = new WhatsappOrderAddressFormValuesRequest
                                    {
                                        values = addressJsonDecoded2
                                    };
                                    addressString = WhatsappUtils.formatAddress(addressJsonDecoded);
                                }
                               
                            }
                            catch (Exception ex)
                            {
                                var addressJsonDecoded2 = JsonConvert.DeserializeObject<WhatsappOrderAddressFormValuesValues>(address_json);

                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK ADDRESS DECODE 2" + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(addressJsonDecoded2));
                                addressJsonDecoded = new WhatsappOrderAddressFormValuesRequest
                                {
                                    values = addressJsonDecoded2
                                };
                                addressString = WhatsappUtils.formatAddress(addressJsonDecoded);
                            }

                            var saveMessage = await _WhatsappServices.updateCatelogOrderLocation(req.entry[0].id, custMobile, JsonConvert.SerializeObject(addressJsonDecoded), addressString, "2", addressJsonDecoded?.values?.name);


                            if (saveMessage.Count() > 0)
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

                                UtilFunction utilFunction2 = new UtilFunction();
                                /*
                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK PAYMENT LINK REQUEST " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(payment));

                                UtilFunction utilFunction2 = new UtilFunction();
                                string paymentApiResponse = utilFunction2.PostMethod2(applicationBaseUrl + "/api/Order/generatePaymentIntent", "YW5sb29rQGdtYWlsLmNvbTpBbmxvb2tAMTIzNDU=", JsonConvert.SerializeObject(payment));
                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK PAYMENT LINK RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(paymentApiResponse));
                                */

                                // delivery distance
                                var spDeliveryResponse = await _WhatsappServices.deliveryDetailsV1(orderId, "delivery_details", "", "", "");

                                if (spDeliveryResponse.Count() > 0 && spDeliveryResponse.First().Id == "Y")
                                {
                                    var deliveryResponse = spDeliveryResponse.First();
                                    var deliveryParams = deliveryResponse.Extra.Split("|");

                                    var deliveryAddress = deliveryParams[0];
                                    var restaurantName = deliveryParams[1];
                                    var restaurantLatitude = deliveryParams[2];
                                    var restaurantLongitude = deliveryParams[3];

                                    var createQuoteRequest = new CreateDeliveryQuotePackkyRequest
                                    {
                                        deliveryAddress = deliveryAddress,
                                        deliveryLatitude = "",
                                        deliveryLongitude = "",
                                        pickupLatitude = restaurantLatitude,
                                        pickupLongitude = restaurantLongitude,
                                        pickupAddress = ""

                                    };

                                    var deliveryPayload = JsonConvert.SerializeObject(createQuoteRequest);

                                    var quoteResponse = utilFunction2.PostMethod("https://api.packky.com/api/Task/v1.0/createQuote", "cGFja2t5QGdtYWlsLmNvbTpaOTBMVE8zNFJUTlFHVDQ5TENJWVJWVFhKRVJaVEtYOA==", deliveryPayload);

                                    var quoteDecodedResponse = JsonConvert.DeserializeObject<CreateDeliveryQuoteResponse>(quoteResponse);

                                    if (quoteDecodedResponse.responseCode == "00")
                                    {
                                        var spQuoteResponseUpdateResponse = await _WhatsappServices.deliveryDetailsV1(orderId, "delivery_distance_update", quoteDecodedResponse.data.distance, quoteDecodedResponse.data.estimatedTime, "");


                                        if (spQuoteResponseUpdateResponse.Count() > 0 && spQuoteResponseUpdateResponse.First().Id == "Y")
                                        {
                                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK PAYMENT LINK REQUEST " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(payment));

                                            // UtilFunction utilFunction2 = new UtilFunction();
                                            string paymentApiResponse = utilFunction2.PostMethod2(applicationBaseUrl + "/api/Order/generatePaymentIntent", "YW5sb29rQGdtYWlsLmNvbTpBbmxvb2tAMTIzNDU=", JsonConvert.SerializeObject(payment));
                                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK PAYMENT LINK RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(paymentApiResponse));

                                        }
                                        else if (spQuoteResponseUpdateResponse.Count() > 0 && spQuoteResponseUpdateResponse.First().Id == "N")
                                        {
                                            var requestUrl22 = "https://graph.facebook.com/v17.0/" + spCredentialsObj1.phone_no_id + "/messages";

                                            var sendGridToken22 = spCredentialsObj1.token;
                                            var message2 = spQuoteResponseUpdateResponse.First().Message;
                                            // TODO
                                            var apiRequest22 = new SendInstantMessageAPIRequest
                                            {
                                                messaging_product = "whatsapp",
                                                recipient_type = "individual",
                                                text = new SendInstantMessageAPIRequest.SendInstantMessageAPIText
                                                {
                                                    body = message2,
                                                    preview_url = true,
                                                },
                                                to = custMobile,
                                                type = "text"
                                            };

                                            var payload22 = JsonConvert.SerializeObject(apiRequest22);

                                            var apiResponse2 = new WhatsappUtils().sendMessage(requestUrl22, sendGridToken22, payload22);

                                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY 2" + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse2);

                                            await _WhatsappServices.insertWhatsappConversationV3(phoneNumberId, custMobile, message2, "", "1", "text", "");
                                        }
                                    }
                                    else
                                    {
                                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK PAYMENT LINK REQUEST " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(payment));

                                        // UtilFunction utilFunction2 = new UtilFunction();
                                        string paymentApiResponse = utilFunction2.PostMethod2(applicationBaseUrl + "/api/Order/generatePaymentIntent", "YW5sb29rQGdtYWlsLmNvbTpBbmxvb2tAMTIzNDU=", JsonConvert.SerializeObject(payment));
                                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK PAYMENT LINK RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(paymentApiResponse));

                                    }
                                }
                                else
                                {
                                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK PAYMENT LINK REQUEST " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(payment));

                                    // UtilFunction utilFunction2 = new UtilFunction();
                                    string paymentApiResponse = utilFunction2.PostMethod2(applicationBaseUrl + "/api/Order/generatePaymentIntent", "YW5sb29rQGdtYWlsLmNvbTpBbmxvb2tAMTIzNDU=", JsonConvert.SerializeObject(payment));
                                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK PAYMENT LINK RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(paymentApiResponse));

                                }





                                // Customize your order
                                var utilFunction3 = new WhatsappUtils();
                                var requestUrl2 = "https://graph.facebook.com/v17.0/" + spCredentialsObj1.phone_no_id + "/messages";
                                var sendGridToken2 = spCredentialsObj1.token;
                                var message = "Customize you order according to your test";
                                var payload2 = utilFunction3.createTemplatePayLoads("customize_your_test", new string[] { custMobile, message });
                                /*
                                var apiResponse2 = utilFunction3.sendMessage(requestUrl2, sendGridToken2, payload2);

                                var responseObj2 = JsonConvert.DeserializeObject<ExecuteTemplateApiResponse>(apiResponse2);

                                var trackId2 = responseObj2.messages[0].id;

                                await _WhatsappServices.attachOrderTrackingId(orderId, trackId2, "customize_order");
                                */
                                // Doordash

                                if (custMobile.StartsWith("1") || custMobile.Contains("9168805979"))
                                {
                                    var spOrderObj = await _WhatsappServices.getOrderDetailsForDoordash(orderId);

                                    if (spOrderObj.Count() > 0)
                                    {
                                        var spOrderObj1 = spOrderObj.First();

                                        if (spOrderObj1.Id == "Y")
                                        {
                                            var resParam = spOrderObj1.Extra.Split("|");
                                            var external_delivery_id = resParam[0];
                                            var pickup_address = resParam[1];
                                            var pickup_business_name = resParam[2];
                                            var pickup_phone_number = resParam[3];
                                            var pickup_external_business_id = resParam[4];
                                            var pickup_external_store_id = resParam[5];
                                            var dropoff_address = resParam[6];

                                            string requestUrlDoordash = "https://openapi.doordash.com/drive/v2/quotes";
                                            var apiResponseDoordash = new DoordashUtil().fetchQuote(requestUrlDoordash, external_delivery_id, pickup_address, pickup_business_name, pickup_phone_number, pickup_external_business_id, pickup_external_store_id, dropoff_address);
                                            var apiResponseDecoded = JsonConvert.DeserializeObject<Objects.Response.Doordash.CreateQuoteResponse>(apiResponseDoordash);
                                        }
                                    }
                                }

                                // 
                            }

                            //  https://graph.facebook.com/v17.0/114303904624110/messages
                            var requestUrl = "https://graph.facebook.com/v17.0/" + spCredentialsObj1.phone_no_id + "/messages";
                            var sendGridToken = spCredentialsObj1.token;

                            var apiRequest2 = new SendInstantMessageAPIRequest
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

                            var payload = JsonConvert.SerializeObject(apiRequest2);
                            var utilFunction = new WhatsappUtils();

                            // var apiResponse = utilFunction.sendMessage(requestUrl, sendGridToken, payload);

                            // CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse);

                        }





                    }
                    else if (changesValue.messages[0].type == "interactive" && changesValue.messages[0].interactive.type == "button_reply")
                    {
                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(changesValue.messages[0]));


                        var contact = changesValue.contacts[0];
                        var custMobile = contact.wa_id;
                        var custName = contact.profile.name;

                        var message = changesValue.messages[0];
                        var buttonReply = message.interactive.button_reply;

                        string messageText = "";
                        var messageId2 = changesValue.messages[0].id;
                        if (changesValue.messages[0].interactive.button_reply != null)
                        {
                            messageText = changesValue.messages[0].interactive.button_reply.title;
                        }
                        var replyTo = "";
                        if (changesValue.messages[0].context != null)
                        {
                            replyTo = changesValue.messages[0].context.id;
                        }

                        await _WhatsappServices.insertWhatsappConversationV3(phoneNumberId, custMobile, messageText, messageId2, "2", "text", replyTo);

                        if (buttonReply.id == "address-change-button_new")
                        {

                            /*
                            //  https://graph.facebook.com/v17.0/114303904624110/messages
                            var requestUrl2 = "https://graph.facebook.com/v17.0/" + spCredentialsObj1.phone_no_id + "/messages";
                            var sendGridToken2 = spCredentialsObj1.token;
                            var utilFunction = new WhatsappUtils();
                            var payload = utilFunction.createTemplatePayLoads("address_form", new string[] { custMobile, "Almost there! Please fill in your delivery address so we can get your order to the right place. Your convenience is our priority! Tap below to add your address", "IN" });


                            var apiResponse2 = utilFunction.sendMessage(requestUrl2, sendGridToken2, payload);


                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse2);
                            */


                            var saveMessage = await _WhatsappServices.updateOrderType(custMobile, "address_flow");

                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(saveMessage));

                            if (saveMessage.Count() > 0)
                            {
                                var saveMessage1 = saveMessage.First();
                                var paramArr = saveMessage1.Extra.Split("|");

                                var address = paramArr[0];
                                var orderId = paramArr[1];
                                var custMobile1 = paramArr[2];
                                var custName1 = paramArr[3];
                                var userid = paramArr[4];
                                var flowToken = paramArr[5];
                                var flowId = paramArr[6];
                                var flowCta = paramArr[7];
                                var flowAction = paramArr[8];
                                var screen = paramArr[9];
                                var flowVersion = paramArr[10];

                                // FLOW
                                //  https://graph.facebook.com/v17.0/114303904624110/messages
                                var flowRequestUrl = "https://graph.facebook.com/v17.0/" + spCredentialsObj1.phone_no_id + "/messages";
                                var sendGridToken2 = spCredentialsObj1.token;
                                var utilFunction = new WhatsappUtils();
                                var payload = utilFunction.createTemplatePayLoads("address_flow_send", new string[] { custMobile, "Please provide delivery address", flowToken, flowId, flowCta, flowAction, screen, flowVersion });



                                var apiResponse2 = utilFunction.sendMessage(flowRequestUrl, sendGridToken2, payload);

                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse2);


                                // 


                            }




                        }
                        else if (buttonReply.id == "address-confirm-button_new")
                        {

                            var saveMessage = await _WhatsappServices.updateOrderType(custMobile, "last_order");

                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(saveMessage));

                            if (saveMessage.Count() > 0)
                            {
                                var saveMessage1 = saveMessage.First();
                                var paramArr = saveMessage1.Extra.Split("|");

                                var address = paramArr[0];
                                var orderId = paramArr[1];

                                decimal deliveryFee = 0;
                                if (custMobile.StartsWith("1") || custMobile.Contains("9168805979"))
                                {
                                    var spOrderObj = await _WhatsappServices.getOrderDetailsForDoordash(orderId);

                                    if (spOrderObj.Count() > 0)
                                    {
                                        var spOrderObj1 = spOrderObj.First();

                                        if (spOrderObj1.Id == "Y")
                                        {
                                            var resParam = spOrderObj1.Extra.Split("|");
                                            var external_delivery_id = resParam[0];
                                            var pickup_address = resParam[1];
                                            var pickup_business_name = resParam[2];
                                            var pickup_phone_number = resParam[3];
                                            var pickup_external_business_id = resParam[4];
                                            var pickup_external_store_id = resParam[5];
                                            var dropoff_address = resParam[6];

                                            string requestUrlDoordash = "https://openapi.doordash.com/drive/v2/quotes";
                                            var apiResponseDoordash = new DoordashUtil().fetchQuote(requestUrlDoordash, external_delivery_id, pickup_address, pickup_business_name, pickup_phone_number, pickup_external_business_id, pickup_external_store_id, dropoff_address);
                                            var apiResponseDecoded = JsonConvert.DeserializeObject<Objects.Response.Doordash.CreateQuoteResponse>(apiResponseDoordash);

                                            deliveryFee = Convert.ToDecimal(apiResponseDecoded.order_value) / 100;

                                            await _WhatsappServices.updateOrderTrackIdResponse(custMobile, "delivery_fee_update", Convert.ToString(apiResponseDecoded.order_value));

                                        }
                                    }
                                }
                                var custMobile1 = paramArr[2];
                                var custName1 = paramArr[3];
                                var userid = paramArr[4];
                                var flowToken = paramArr[5];
                                var flowId = paramArr[6];
                                var flowCta = paramArr[7];
                                var flowAction = paramArr[8];
                                var screen = paramArr[9];
                                var subtotal = Convert.ToString("Subtotal          : " + paramArr[10]);
                                var deliveryFee2 = Convert.ToString("Delivery Fee      : " + deliveryFee);
                                var otherFee = Convert.ToString("Other Fee         : " + paramArr[12]);
                                var taxes = Convert.ToString("Taxes             : " + paramArr[13]);
                                var total = Convert.ToString("Total             : " + (deliveryFee + Convert.ToDecimal(paramArr[10])));
                                var flowVersion = paramArr[15];


                                // FLOW
                                //  https://graph.facebook.com/v17.0/114303904624110/messages
                                var flowRequestUrl = "https://graph.facebook.com/v17.0/" + spCredentialsObj1.phone_no_id + "/messages";
                                var sendGridToken2 = spCredentialsObj1.token;
                                var utilFunction = new WhatsappUtils();
                                var payload = utilFunction.createTemplatePayLoads("order_flow_send", new string[] { custMobile, "Confirm Your Order", flowToken, flowId, flowCta, flowAction, screen, subtotal, deliveryFee2, otherFee, taxes, total, flowVersion });



                                var apiResponse2 = utilFunction.sendMessage(flowRequestUrl, sendGridToken2, payload);

                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse2);


                                // 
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
                                string paymentApiResponse = new UtilFunction().PostMethod2("https://api.anlook.com/api/Order/generatePaymentIntent", "YW5sb29rQGdtYWlsLmNvbTpBbmxvb2tAMTIzNDU=", JsonConvert.SerializeObject(payment));
                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK PAYMENT LINK RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(paymentApiResponse));

                                // Doordash

                                if (custMobile.StartsWith("1") || custMobile.Contains("9168805979"))
                                {
                                    var spOrderObj = await _WhatsappServices.getOrderDetailsForDoordash(orderId);

                                    if (spOrderObj.Count() > 0)
                                    {
                                        var spOrderObj1 = spOrderObj.First();

                                        if (spOrderObj1.Id == "Y")
                                        {
                                            var resParam = spOrderObj1.Extra.Split("|");
                                            var external_delivery_id = resParam[0];
                                            var pickup_address = resParam[1];
                                            var pickup_business_name = resParam[2];
                                            var pickup_phone_number = resParam[3];
                                            var pickup_external_business_id = resParam[4];
                                            var pickup_external_store_id = resParam[5];
                                            var dropoff_address = resParam[6];

                                            string requestUrlDoordash = "https://openapi.doordash.com/drive/v2/quotes";
                                            var apiResponseDoordash = new DoordashUtil().fetchQuote(requestUrlDoordash, external_delivery_id, pickup_address, pickup_business_name, pickup_phone_number, pickup_external_business_id, pickup_external_store_id, dropoff_address);
                                            var apiResponseDecoded = JsonConvert.DeserializeObject<Objects.Response.Doordash.CreateQuoteResponse>(apiResponseDoordash);
                                        }
                                    }
                                }

                                // 
                                */
                            }


                            //  https://graph.facebook.com/v17.0/114303904624110/messages
                            var requestUrl2 = "https://graph.facebook.com/v17.0/" + spCredentialsObj1.phone_no_id + "/messages";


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

                            // var apiResponse2 = utilFunction2.sendMessage(requestUrl2, sendGridToken2, payload2);

                            // CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse2);

                        }
                        else if (buttonReply.id == "address-change-button")
                        {
                            //  https://graph.facebook.com/v17.0/114303904624110/messages
                            var requestUrl2 = "https://graph.facebook.com/v17.0/" + spCredentialsObj1.phone_no_id + "/messages";
                            var sendGridToken2 = spCredentialsObj1.token;
                            var utilFunction = new WhatsappUtils();
                            string provideAddressMessage = "Almost there! Please fill in your delivery address so we can get your order to the right place. Your convenience is our priority! Tap below to add your address";
                            var payload = utilFunction.createTemplatePayLoads("address_form", new string[] { custMobile, provideAddressMessage, "IN" });


                            var apiResponse2 = utilFunction.sendMessage(requestUrl2, sendGridToken2, payload);
                            await _WhatsappServices.orderMessagesCountV1(spCredentialsObj1.phone_no_id, custMobile);
                            await _WhatsappServices.insertWhatsappConversationV3(phoneNumberId, custMobile, provideAddressMessage, "", "1", "text", "");

                            await _WhatsappServices.insertWhatsappConversationV3(phoneNumberId, custMobile, "Provide Address", "", "1", "button", "");


                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse2);

                        }
                        else if (buttonReply.id == "address-confirm-button")
                        {

                            var saveMessage = await _WhatsappServices.updateOrderType(custMobile, "last_order_address_confirm");
 
                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(saveMessage));

                            if (saveMessage.Count() > 0)
                            {
                                var saveMessage1 = saveMessage.First();
                                var paramArr = saveMessage1.Extra.Split("|");

                                var address = paramArr[0];
                                var orderId = paramArr[1];
                                var custMobile1 = paramArr[2];
                                var custName1 = paramArr[3];
                                var userid = paramArr[4];
                                var selectedAddress = paramArr[11];

                                GeneratePaymentIntentRequest payment = new GeneratePaymentIntentRequest
                                {
                                    custMobile = custMobile1,
                                    orderId = orderId,
                                    custName = custName1,
                                    userid = spCredentialsObj1.userid
                                };

                                // delivery distance
                                var spDeliveryResponse = await _WhatsappServices.deliveryDetailsV1(orderId, "delivery_details", "", "", "");

                                if(spDeliveryResponse.Count()>0 && spDeliveryResponse.First().Id == "Y")
                                {
                                    var deliveryResponse = spDeliveryResponse.First();
                                    var deliveryParams = deliveryResponse.Extra.Split("|");

                                    var deliveryAddress = deliveryParams[0];
                                    var restaurantName = deliveryParams[1];
                                    var restaurantLatitude = deliveryParams[2];
                                    var restaurantLongitude = deliveryParams[3];

                                    var createQuoteRequest = new CreateDeliveryQuotePackkyRequest { 
                                        deliveryAddress = deliveryAddress,
                                        deliveryLatitude = "",
                                        deliveryLongitude = "",
                                        pickupLatitude = restaurantLatitude,
                                        pickupLongitude = restaurantLongitude,
                                        pickupAddress = ""

                                    };

                                    var deliveryPayload = JsonConvert.SerializeObject(createQuoteRequest);

                                    var quoteResponse = utilFunction.PostMethod("https://api.packky.com/api/Task/v1.0/createQuote", "cGFja2t5QGdtYWlsLmNvbTpaOTBMVE8zNFJUTlFHVDQ5TENJWVJWVFhKRVJaVEtYOA==", deliveryPayload);

                                    var quoteDecodedResponse = JsonConvert.DeserializeObject<CreateDeliveryQuoteResponse>(quoteResponse);

                                    if (quoteDecodedResponse.responseCode == "00")
                                    {
                                        var spQuoteResponseUpdateResponse = await _WhatsappServices.deliveryDetailsV1(orderId, "delivery_distance_update", quoteDecodedResponse.data.distance, quoteDecodedResponse.data.estimatedTime, "");


                                        if(spQuoteResponseUpdateResponse.Count()>0 && spQuoteResponseUpdateResponse.First().Id == "Y")
                                        {
                                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK PAYMENT LINK REQUEST " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(payment));

                                            // UtilFunction utilFunction2 = new UtilFunction();
                                            string paymentApiResponse = utilFunction.PostMethod2(applicationBaseUrl + "/api/Order/generatePaymentIntent", "YW5sb29rQGdtYWlsLmNvbTpBbmxvb2tAMTIzNDU=", JsonConvert.SerializeObject(payment));
                                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK PAYMENT LINK RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(paymentApiResponse));

                                        }else if (spQuoteResponseUpdateResponse.Count() > 0 && spQuoteResponseUpdateResponse.First().Id == "N")
                                        {

                                            var requestUrl = "https://graph.facebook.com/v17.0/" + spCredentialsObj1.phone_no_id + "/messages";
                                            var message2 = spQuoteResponseUpdateResponse.First().Message;
                                            // TODO
                                            var apiRequest2 = new SendInstantMessageAPIRequest
                                            {
                                                messaging_product = "whatsapp",
                                                recipient_type = "individual",
                                                text = new SendInstantMessageAPIRequest.SendInstantMessageAPIText
                                                {
                                                    body = message2,
                                                    preview_url = true,
                                                },
                                                to = custMobile,
                                                type = "text"
                                            };

                                            var payload = JsonConvert.SerializeObject(apiRequest2);

                                            var sendGridToken = spCredentialsObj1.token;

                                            var apiResponse2 = new WhatsappUtils().sendMessage(requestUrl, sendGridToken, payload);

                                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY 2" + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse2);

                                            await _WhatsappServices.insertWhatsappConversationV3(phoneNumberId, custMobile, message2, "", "1", "text", replyTo);
                                        }
                                    }
                                    else
                                    {
                                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK PAYMENT LINK REQUEST " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(payment));

                                        // UtilFunction utilFunction2 = new UtilFunction();
                                        string paymentApiResponse = utilFunction.PostMethod2(applicationBaseUrl + "/api/Order/generatePaymentIntent", "YW5sb29rQGdtYWlsLmNvbTpBbmxvb2tAMTIzNDU=", JsonConvert.SerializeObject(payment));
                                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK PAYMENT LINK RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(paymentApiResponse));

                                    }
                                }
                                else
                                {
                                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK PAYMENT LINK REQUEST " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(payment));

                                    // UtilFunction utilFunction2 = new UtilFunction();
                                    string paymentApiResponse = utilFunction.PostMethod2(applicationBaseUrl + "/api/Order/generatePaymentIntent", "YW5sb29rQGdtYWlsLmNvbTpBbmxvb2tAMTIzNDU=", JsonConvert.SerializeObject(payment));
                                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK PAYMENT LINK RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(paymentApiResponse));

                                }



                                // Doordash

                                if (custMobile.StartsWith("1") || custMobile.Contains("++9168805979"))
                                {
                                    var spOrderObj = await _WhatsappServices.getOrderDetailsForDoordash(orderId);

                                    if (spOrderObj.Count() > 0)
                                    {
                                        var spOrderObj1 = spOrderObj.First();

                                        if (spOrderObj1.Id == "Y")
                                        {
                                            var resParam = spOrderObj1.Extra.Split("|");
                                            var external_delivery_id = resParam[0];
                                            var pickup_address = resParam[1];
                                            var pickup_business_name = resParam[2];
                                            var pickup_phone_number = resParam[3];
                                            var pickup_external_business_id = resParam[4];
                                            var pickup_external_store_id = resParam[5];
                                            var dropoff_address = resParam[6];

                                            string requestUrlDoordash = "https://openapi.doordash.com/drive/v2/quotes";
                                            var apiResponseDoordash = new DoordashUtil().fetchQuote(requestUrlDoordash, external_delivery_id, pickup_address, pickup_business_name, pickup_phone_number, pickup_external_business_id, pickup_external_store_id, dropoff_address);
                                            var apiResponseDecoded = JsonConvert.DeserializeObject<Objects.Response.Doordash.CreateQuoteResponse>(apiResponseDoordash);
                                        }
                                    }
                                }

                                // 

                            }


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


                            // PECKY TASK URL 

                            string taskUrl = "https://chaafo.com/driver/api/insertTask?api_key=788a0242c32bd3a6eb47b52bf9fe0f5c&customer_name=Suhas Suryavanshi&delivery_date=2025-03-28&delivery_address=BHA Millenium Tower Sector 62 Noida&task_lat=28.626626&task_long=77.365473&dropoff_contact_name=Suhas Suryavanshi&dropoff_contact_number=1234567890&dropoff_address=BHA Millenium Tower Sector 62 Noida&dropoff_lat=12.8765&dropoff_lng=65.9876&email_address=suhas.suryavanshi@bumppy.com";

                            new UtilFunction().PostMethod(taskUrl, "", "");

                            // var apiResponse2 = utilFunction2.sendMessage(requestUrl2, sendGridToken2, payload2);

                            // CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse2);

                        }
                        else if (buttonReply.id == "delivery-picked-button")
                        {
                            var saveMessage = await _WhatsappServices.updateOrderTrackId("", message.context.id, "dispatched");

                            if (saveMessage.Count() > 0 && saveMessage.First().Extra.Contains("|"))
                            {
                                var paramArr = saveMessage.First().Extra.Split("|");

                                var requestUrl = "https://graph.facebook.com/v17.0/" + spCredentialsObj1.phone_no_id + "/messages";
                                var sendGridToken = spCredentialsObj1.token;
                                var utilFunction = new WhatsappUtils();
                                var mobile = paramArr[0];
                                var messageShoot = paramArr[1];
                                var payload = utilFunction.createTemplatePayLoads("message_shoot", new string[] { mobile, messageShoot });
                                var apiResponse = utilFunction.sendMessage(requestUrl, sendGridToken, payload);
                            }
                        }
                        else if (buttonReply.id == "delivery-delivered-button")
                        {
                            var saveMessage = await _WhatsappServices.updateOrderTrackId("", message.context.id, "delivered");

                            if (saveMessage.Count() > 0 && saveMessage.First().Extra.Contains("|"))
                            {
                                var paramArr = saveMessage.First().Extra.Split("|");

                                var requestUrl = "https://graph.facebook.com/v17.0/" + spCredentialsObj1.phone_no_id + "/messages";
                                var sendGridToken = spCredentialsObj1.token;
                                var utilFunction = new WhatsappUtils();
                                var mobile = paramArr[0];
                                var messageShoot = paramArr[1];
                                var payload = utilFunction.createTemplatePayLoads("message_shoot", new string[] { mobile, messageShoot });
                                var apiResponse = utilFunction.sendMessage(requestUrl, sendGridToken, payload);
                            }
                        }
                        else if (buttonReply.id == "delivery-not-delivered-button")
                        {
                            var saveMessage = await _WhatsappServices.updateOrderTrackId("", message.context.id, "not-delivered");

                            if (saveMessage.Count() > 0 && saveMessage.First().Extra.Contains("|"))
                            {
                                var paramArr = saveMessage.First().Extra.Split("|");

                                var requestUrl = "https://graph.facebook.com/v17.0/" + spCredentialsObj1.phone_no_id + "/messages";
                                var sendGridToken = spCredentialsObj1.token;
                                var utilFunction = new WhatsappUtils();
                                var mobile = paramArr[0];
                                var messageShoot = paramArr[1];
                                var payload = utilFunction.createTemplatePayLoads("message_shoot", new string[] { mobile, messageShoot });
                                var apiResponse = utilFunction.sendMessage(requestUrl, sendGridToken, payload);
                            }
                        }
                        else if (buttonReply.id == "dining-selection")
                        {
                            var saveMessage = await _WhatsappServices.updateOrderType(message.context.id, "dining");



                            if (saveMessage.Count() > 0 && saveMessage.First().Id == "Y")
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
                                string paymentApiResponse = utilFunction.PostMethod2(applicationBaseUrl +"/api/Order/generatePaymentIntent", "YW5sb29rQGdtYWlsLmNvbTpBbmxvb2tAMTIzNDU=", JsonConvert.SerializeObject(payment));
                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK PAYMENT LINK RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(paymentApiResponse));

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

                            */

                            // CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse2);


                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WHATSAPP WEBHOOK DINING SAVE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(saveMessage));

                        }
                        else if (buttonReply.id == "takeway-selection")
                        {
                            var custNameWithoutEmojis = WhatsappUtils.RemoveEmojis(custName);

                            custMobile = custMobile.Replace("+", "");
                            custMobile = custMobile.Replace(" ", "");
                            // var saveMessage = await _WhatsappServices.updateOrderType(message.context.id, "home_delivery", custNameWithoutEmojis, "", "");
                            var saveMessage2 = await _WhatsappServices.updateOrderType(message.context.id, "takeway", custNameWithoutEmojis, "", "");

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
                                string paymentApiResponse = utilFunction.PostMethod2(applicationBaseUrl+"/api/Order/generatePaymentIntent", "YW5sb29rQGdtYWlsLmNvbTpBbmxvb2tAMTIzNDU=", JsonConvert.SerializeObject(payment));
                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK PAYMENT LINK RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(paymentApiResponse));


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
                        else if (buttonReply.id == "home-delivery-selection")
                        {
                            var custNameWithoutEmojis = WhatsappUtils.RemoveEmojis(custName);

                            custMobile = custMobile.Replace("+", "");
                            custMobile = custMobile.Replace(" ", "");
                            var saveMessage = await _WhatsappServices.updateOrderType(message.context.id, "home_delivery", custNameWithoutEmojis, "","");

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

                                await _WhatsappServices.insertWhatsappConversationV3(phoneNumberId, custMobile, addressMessage, messageId3, "1", "text", "");
                                await _WhatsappServices.insertWhatsappConversationV3(phoneNumberId, custMobile, "Yes", "", "1", "button", "");
                                await _WhatsappServices.insertWhatsappConversationV3(phoneNumberId, custMobile, "Change", "", "1", "button", "");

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
                        else if (buttonReply.id == "home-delivery-selection-v3" || buttonReply.id == "dining-selection-v3" || buttonReply.id == "takeway-selection-v3" || buttonReply.id == "car-order-selection-v3")
                        {

                            var checkOrderingStatus = await _WhatsappServices.checkOrderingStatusV1(spCredentialsObj1.userid);

                           

                            if (checkOrderingStatus.Count() > 0)
                            {
                                var checkOrderingStatus1 = checkOrderingStatus.First();
                                if (checkOrderingStatus1.Id=="Y")
                                {
                                    var custNameWithoutEmojis = WhatsappUtils.RemoveEmojis(custName);

                                    custMobile = custMobile.Replace("+", "");
                                    custMobile = custMobile.Replace(" ", "");
                                    string orderType = "takeaway";
                                    string orderTypeString = "Dining";
                                    if (buttonReply.id == "home-delivery-selection-v3")
                                    {
                                        orderType = "home_delivery";
                                        orderTypeString = "🚚 Great! You've selected Home Delivery.\nPlease share your delivery address and contact number so we can get your order to you quickly.\nWhen you're ready, tap the Menu button below to explore our delicious offerings. 😋";
                                    }
                                    else if (buttonReply.id == "takeway-selection-v3")
                                    {
                                        orderType = "takeaway";
                                        orderTypeString = "🛍️ Awesome! You've selected Takeaway.\nPlease tell us your name and preferred pickup time so we can have everything ready for you.\nYou can check out our offerings by clicking the Menu button below. 🍽️";
                                    }
                                    else if (buttonReply.id == "dining-selection-v3")
                                    {
                                        orderType = "dining";
                                        orderTypeString = "Dining";
                                    }
                                    else if (buttonReply.id == "car-order-selection-v3")
                                    {
                                        orderType = "car_order";
                                        orderTypeString = "🛍️ Awesome! You've selected Order In Car Option.\nPlease Enter your car number so we can have everything ready for you.\nYou can check out our offerings by clicking the Menu button below. 🍽️";
                                    }
                                    var orderGenerate = await _WhatsappServices.generateOrderV1(phoneNumberId, custMobile, orderType, "");

                                    // CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY ADDRESS_TRACK " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(saveMessage));


                                    // New Order Flow

                                    // var orderGenerate = await _WhatsappServices.generateOrder(phoneNumberId, custMobile);
                                    if (orderGenerate.Count() > 0)
                                    {
                                        var requestUrl = "https://graph.facebook.com/v17.0/" + spCredentialsObj1.phone_no_id + "/messages";
                                        var sendGridToken = spCredentialsObj1.token;

                                        var libraryMessage = orderGenerate.First().Extra;
                                        var libraryMessageArr = libraryMessage.Split("|");
                                        var businessName = libraryMessageArr[2];
                                        var orderLink = libraryMessageArr[1];
                                        var catalogMessage = string.Format("Hello {0}, 👋 \n Thank you for choosing {1}! 🍽️ We’re delighted to serve you delicious meals. \nYou can place your order by replying to this message or visiting our menu: [menu link].\nLet us know if you have any special requests. Enjoy your meal! 😃🍕🥗🍛 \nLooking forward to serving you! \n{1} Team", custName, businessName);


                                        var orderGenerate1 = libraryMessageArr[0];

                                        var link = /* "https://www.kamalchickencorner.com/anlook/order" */ orderLink + "?mobile=" + custMobile + "&userid=" + spCredentialsObj1.userid + "&orderid=" + orderGenerate1 + "&restaurantNumber=" + spCredentialsObj1.phone_no + "&orderType=" + orderType;
                                        var apiRequest = new SendPaymentLinkAPIRequest
                                        {
                                            messaging_product = "whatsapp",
                                            recipient_type = "individual",
                                            to = custMobile,
                                            type = "interactive",
                                            interactive = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIInteractive
                                            {
                                                type = "cta_url",
                                                body = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIBody
                                                {
                                                    text = orderTypeString
                                                },
                                                action = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIAction
                                                {
                                                    name = "cta_url",
                                                    parameters = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIParameters
                                                    {
                                                        display_text = "Order Now",
                                                        url = link
                                                    }
                                                }
                                            }
                                        };

                                        var payload = JsonConvert.SerializeObject(apiRequest);
                                        var whatsappUtilFunction = new WhatsappUtils();
                                        var messageResponse = whatsappUtilFunction.sendMessage(requestUrl, sendGridToken, payload);

                                        await _WhatsappServices.orderMessagesCountV1(spCredentialsObj1.phone_no_id, custMobile);

                                        await _WhatsappServices.insertWhatsappConversationV3(phoneNumberId, custMobile, link, "", "1", "catalogue", replyTo);
                                    }
                                }
                                else
                                {
                                    //  https://graph.facebook.com/v17.0/114303904624110/messages
                                    var requestUrl = "https://graph.facebook.com/v17.0/" + spCredentialsObj1.phone_no_id + "/messages";
                                    var sendGridToken = spCredentialsObj1.token;

                                    var apiRequest2 = new SendInstantMessageAPIRequest
                                    {
                                        messaging_product = "whatsapp",
                                        recipient_type = "individual",
                                        text = new SendInstantMessageAPIRequest.SendInstantMessageAPIText
                                        {
                                            body = checkOrderingStatus1.Extra,
                                            preview_url = true,
                                        },
                                        to = custMobile,
                                        type = "text"
                                    };

                                    var payload = JsonConvert.SerializeObject(apiRequest2);
                                    var utilFunction = new WhatsappUtils();

                                    var apiResponse = utilFunction.sendMessage(requestUrl, sendGridToken, payload);
                                }
                            }
                          

                        }
                        else if (buttonReply.id == "order-again")
                        {
                            // Use string interpolation to replace placeholders
                            var requestUrl = "https://graph.facebook.com/v17.0/" + spCredentialsObj1.phone_no_id + "/messages";
                            var sendGridToken = spCredentialsObj1.token;
                            var utilFunction = new WhatsappUtils();
                            var saveMessage = await _WhatsappServices.updateOrderType(phoneNumberId, "order_url");
                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WHATSAPP WEBHOOK " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(saveMessage));

                            if (saveMessage.Count() > 0)
                            {
                                var saveMessage1 = saveMessage.First();
                                var paramArr = saveMessage1.Extra.Split("|");

                                var orderLink = paramArr[0];
                                var businessName = paramArr[1];

                                // string waMessage = string.Format("Hello {0}, 👋 \n Thank you for choosing {1}! 🍽️ We’re delighted to serve you delicious meals. \nYou can place your order by replying to this message or visiting our menu: [menu link].\nLet us know if you have any special requests. Enjoy your meal! 😃🍕🥗🍛 \nLooking forward to serving you! \n{1} Team", custName, businessName);
                                string waMessage = "Here's our menu! Feel free to browse and select the items you'd like to add. 😊";
                                // New Order Flow

                                var orderGenerate = await _WhatsappServices.getDinningOrderNumber(phoneNumberId, custMobile);
                                if (orderGenerate.Count() > 0)
                                {
                                    var orderGenerate1 = orderGenerate.First().Extra;
                                    var link = orderLink + "?mobile=" + custMobile + "&userid=" + spCredentialsObj1.userid + "&orderid=" + orderGenerate1 + "&restaurantNumber=" + spCredentialsObj1.phone_no;
                                    var apiRequest = new SendPaymentLinkAPIRequest
                                    {
                                        messaging_product = "whatsapp",
                                        recipient_type = "individual",
                                        to = custMobile,
                                        type = "interactive",
                                        interactive = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIInteractive
                                        {
                                            type = "cta_url",
                                            body = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIBody
                                            {
                                                text = waMessage
                                            },
                                            action = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIAction
                                            {
                                                name = "cta_url",
                                                parameters = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIParameters
                                                {
                                                    display_text = "Add Items",
                                                    url = link
                                                }
                                            }
                                        }
                                    };

                                    var payload = JsonConvert.SerializeObject(apiRequest);
                                    var whatsappUtilFunction = new WhatsappUtils();
                                    var messageResponse = whatsappUtilFunction.sendMessage(requestUrl, sendGridToken, payload);
                                    await _WhatsappServices.orderMessagesCountV1(spCredentialsObj1.phone_no_id, custMobile);
                                }

                            }
                        }
                        else if (buttonReply.id == "process-billing")
                        {
                            var requestUrl2 = "https://graph.facebook.com/v17.0/" + spCredentialsObj1.phone_no_id + "/messages";
                            var sendGridToken2 = spCredentialsObj1.token;

                            var saveMessage = await _WhatsappServices.updateOrderType(custMobile, "process_billing");

                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(saveMessage));

                            if (saveMessage.Count() > 0)
                            {
                                var saveMessage1 = saveMessage.First();
                                var paramArr = saveMessage1.Extra.Split("|");

                                var address = paramArr[0];
                                var orderId = paramArr[1];
                                var custMobile1 = paramArr[2];
                                var custName1 = paramArr[3];
                                var userid = paramArr[4];


                                var utilFunction = new WhatsappUtils();
                                var payload = utilFunction.createTemplatePayLoads("payment_mode_selection_options", new string[] { custMobile, "upi,card", custName1 }); ;

                                var apiResponse = utilFunction.sendMessage(requestUrl2, sendGridToken2, payload);
                                await _WhatsappServices.orderMessagesCountV1(spCredentialsObj1.phone_no_id, custMobile);
                                var responseObj = JsonConvert.DeserializeObject<ExecuteTemplateApiResponse>(apiResponse);

                                await _WhatsappServices.insertWhatsappConversationV3(spCredentialsObj1.phone_no_id, custMobile, "Thank you for choosing our services! Please let us know your preferred payment mode to proceed with your order.", "", "1", "text", "");
                                var orderTypesArr = new List<string> { "UPI", "CARD" };

                                foreach (var option in orderTypesArr)
                                {
                                    await _WhatsappServices.insertWhatsappConversationV3(spCredentialsObj1.phone_no_id, custMobile, option, "", "1", "button", "");

                                }
                            }
                        }
                        else if (buttonReply.id == "upi-payment-mode-selection" || buttonReply.id == "card-payment-mode-selection")
                        {
                            var requestUrl2 = "https://graph.facebook.com/v17.0/" + spCredentialsObj1.phone_no_id + "/messages";
                            var sendGridToken2 = spCredentialsObj1.token;

                            var saveMessage = await _WhatsappServices.updateOrderType(custMobile, "last_order");

                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(saveMessage));

                            if (saveMessage.Count() > 0)
                            {
                                var saveMessage1 = saveMessage.First();
                                var paramArr = saveMessage1.Extra.Split("|");

                                var address = paramArr[0];
                                var orderId = paramArr[1];
                                var custMobile1 = paramArr[2];
                                var custName1 = paramArr[3];
                                var userid = paramArr[4];


                                var utilFunction = new WhatsappUtils();

                                GeneratePaymentIntentRequest payment = new GeneratePaymentIntentRequest
                                {
                                    custMobile = custMobile1,
                                    orderId = orderId,
                                    custName = custName1,
                                    userid = spCredentialsObj1.userid
                                };
                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK PAYMENT LINK REQUEST " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(payment));

                                UtilFunction utilFunction3 = new UtilFunction();
                                string paymentApiResponse = utilFunction3.PostMethod2(applicationBaseUrl + "/api/Order/generatePaymentIntent", "YW5sb29rQGdtYWlsLmNvbTpBbmxvb2tAMTIzNDU=", JsonConvert.SerializeObject(payment));

                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK PAYMENT LINK RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(paymentApiResponse));


                            }

                            //  https://graph.facebook.com/v17.0/114303904624110/messages


                            var apiRequest22 = new SendInstantMessageAPIRequest
                            {
                                messaging_product = "whatsapp",
                                recipient_type = "individual",
                                text = new SendInstantMessageAPIRequest.SendInstantMessageAPIText
                                {
                                    body = "Thanks for your order! \nWe've received it and it's being prepared with care. \nYour delicious meal will be on its way to you soon. Enjoy!",
                                    preview_url = true,
                                },
                                to = custMobile,
                                type = "text"
                            };

                            var payload2 = JsonConvert.SerializeObject(apiRequest22);
                            var utilFunction2 = new WhatsappUtils();
                            // var apiResponse2 = utilFunction2.sendMessage(requestUrl2, sendGridToken2, payload2);

                            // CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse2);

                        }
                        else if (buttonReply.id == "cash-payment-mode-selection")
                        {
                            var requestUrl2 = "https://graph.facebook.com/v17.0/" + spCredentialsObj1.phone_no_id + "/messages";
                            var sendGridToken2 = spCredentialsObj1.token;

                            var saveMessage = await _WhatsappServices.updateOrderType(custMobile, "last_order");

                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(saveMessage));

                            if (saveMessage.Count() > 0)
                            {
                                var saveMessage1 = saveMessage.First();
                                var paramArr = saveMessage1.Extra.Split("|");

                                var address = paramArr[0];
                                var orderId = paramArr[1];
                                var custMobile1 = paramArr[2];
                                var custName1 = paramArr[3];
                                var userid = paramArr[4];
                                var flowToken = paramArr[5];
                                var flowId = paramArr[6];
                                var flowCta = paramArr[7];
                                var flowAction = paramArr[8];
                                var screen = paramArr[9];
                                var subtotal = paramArr[10];
                                var deliveryFee = paramArr[11];
                                var otherFee = paramArr[12];
                                var taxes = paramArr[13];
                                var total = paramArr[14];
                                var flowVersion = paramArr[15];

                                // decimal subtotal = Convert.ToDecimal(orderAmount);
                                // decimal deliveryFee = 19.00M;
                                // decimal taxes = 0.0M;
                                decimal otherFees = 0.0M;
                                decimal discount = 0.0M;
                                // decimal total = subtotal + Convert.ToDecimal(deliveryFee) + taxes + otherFees - Convert.ToDecimal(discount);

                                string orderSummary = $"🧾 **Order Summary**:\n" +
                                                      $"- 🛒 Subtotal: Rs.{subtotal:F2}\n" +
                                                      $"- 💰 Discount: Rs.{discount:F2}\n" +
                                                      $"- 🚚 Delivery Fee: Rs.{deliveryFee:F2}\n" +
                                                      $"- 💰 Taxes: Rs.{taxes:F2}\n" +
                                                      // $"- 🏷️ Other Fees: Rs.{otherFees:F2}\n" +
                                                      "----------------------\n" +
                                                      $"**💵 Total: Rs.{total:F2}**";


                                var utilFunction = new WhatsappUtils();

                                string message2 = string.Format("Thank you for your order, {0}! Please pay by cash at the counter when you arrive. If you have any questions, feel free to ask. We look forward to serving you!", custName1);
                                var apiRequest22 = new SendInstantMessageAPIRequest
                                {
                                    messaging_product = "whatsapp",
                                    recipient_type = "individual",
                                    text = new SendInstantMessageAPIRequest.SendInstantMessageAPIText
                                    {
                                        body = message2,
                                        preview_url = true,
                                    },
                                    to = custMobile,
                                    type = "text"
                                };

                                var apiRequest222 = new SendInstantMessageAPIRequest
                                {
                                    messaging_product = "whatsapp",
                                    recipient_type = "individual",
                                    text = new SendInstantMessageAPIRequest.SendInstantMessageAPIText
                                    {
                                        body = orderSummary,
                                        preview_url = true,
                                    },
                                    to = custMobile,
                                    type = "text"
                                };

                                var payload2 = JsonConvert.SerializeObject(apiRequest22);
                                var payload22 = JsonConvert.SerializeObject(apiRequest222);
                                var utilFunction2 = new WhatsappUtils();
                                var apiResponse2 = utilFunction2.sendMessage(requestUrl2, sendGridToken2, payload2);

                                var apiResponse22 = utilFunction2.sendMessage(requestUrl2, sendGridToken2, payload22);
                                await _WhatsappServices.orderMessagesCountV1(spCredentialsObj1.phone_no_id, custMobile);
                                await _WhatsappServices.orderMessagesCountV1(spCredentialsObj1.phone_no_id, custMobile);


                                // CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse2);

                            }
                        }
                        else if (buttonReply.id == "new-order")
                        {
                            var requestUrl = "https://graph.facebook.com/v17.0/" + spCredentialsObj1.phone_no_id + "/messages";
                            var sendGridToken = spCredentialsObj1.token;

                            var apiRequest = new WhatsappHiReplyAPIRequest
                            {
                                messaging_product = "whatsapp",
                                recipient_type = "individual",

                                interactive = new WhatsappHiReplyAPIRequest.Interactive
                                {
                                    type = "catalog_message",
                                    body = new WhatsappHiReplyAPIRequest.Body
                                    {
                                        text = "Excellent choice! Our menu catalogue is on its way. Please hold on for a moment. You can also explore it in the profile section if you prefer."
                                    },
                                    action = new WhatsappHiReplyAPIRequest.Action
                                    {
                                        name = "catalog_message"
                                    },
                                    footer = new WhatsappHiReplyAPIRequest.Footer
                                    {
                                        text = "Best grocery deals on WhatsApp!"
                                    }
                                },
                                to = custMobile,
                                type = "interactive"
                            };
                            var utilFunction = new WhatsappUtils();
                            var payload = JsonConvert.SerializeObject(apiRequest);
                            var apiResponse = utilFunction.sendMessage(requestUrl, sendGridToken, payload);
                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse);


                        }
                        else if (buttonReply.id == "last-order")
                        {
                            var requestUrl2 = "https://graph.facebook.com/v17.0/" + spCredentialsObj1.phone_no_id + "/messages";
                            var sendGridToken2 = spCredentialsObj1.token;

                            var saveMessage = await _WhatsappServices.updateOrderType(custMobile, "last_order");

                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(saveMessage));

                            if (saveMessage.Count() > 0)
                            {
                                var saveMessage1 = saveMessage.First();
                                var paramArr = saveMessage1.Extra.Split("|");

                                var address = paramArr[0];
                                var orderId = paramArr[1];
                                var custMobile1 = paramArr[2];
                                var custName1 = paramArr[3];
                                var userid = paramArr[4];
                                var flowToken = paramArr[5];
                                var flowId = paramArr[6];
                                var flowCta = paramArr[7];
                                var flowAction = paramArr[8];
                                var screen = paramArr[9];
                                var subtotal = paramArr[10];
                                var deliveryFee = paramArr[11];
                                var otherFee = paramArr[12];
                                var taxes = paramArr[13];
                                var total = paramArr[14];
                                var flowVersion = paramArr[15];
                                decimal otherFees = 0.0M;
                                decimal discount = 0.0M;

                                string orderSummary = $"🧾 **Order Summary**:\n" +
                                                      $"- 🛒 Subtotal: Rs.{subtotal:F2}\n" +
                                                      $"- 💰 Discount: Rs.{discount:F2}\n" +
                                                      $"- 🚚 Delivery Fee: Rs.{deliveryFee:F2}\n" +
                                                      $"- 💰 Taxes: Rs.{taxes:F2}\n" +
                                                      // $"- 🏷️ Other Fees: Rs.{otherFees:F2}\n" +
                                                      "----------------------\n" +
                                                      $"**💵 Total: Rs.{total:F2}**";


                                var utilFunction = new WhatsappUtils();

                                var apiRequest222 = new SendInstantMessageAPIRequest
                                {
                                    messaging_product = "whatsapp",
                                    recipient_type = "individual",
                                    text = new SendInstantMessageAPIRequest.SendInstantMessageAPIText
                                    {
                                        body = orderSummary,
                                        preview_url = true,
                                    },
                                    to = custMobile,
                                    type = "text"
                                };
                                var payload22 = JsonConvert.SerializeObject(apiRequest222);
                                var utilFunction2 = new WhatsappUtils();
                                var apiResponse22 = utilFunction2.sendMessage(requestUrl2, sendGridToken2, payload22);

                                // CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse2);

                            }
                            else
                            {
                                var utilFunction = new WhatsappUtils();

                                var apiRequest222 = new SendInstantMessageAPIRequest
                                {
                                    messaging_product = "whatsapp",
                                    recipient_type = "individual",
                                    text = new SendInstantMessageAPIRequest.SendInstantMessageAPIText
                                    {
                                        body = "No Order Found",
                                        preview_url = true,
                                    },
                                    to = custMobile,
                                    type = "text"
                                };
                                var payload22 = JsonConvert.SerializeObject(apiRequest222);
                                var utilFunction2 = new WhatsappUtils();
                                var apiResponse22 = utilFunction2.sendMessage(requestUrl2, sendGridToken2, payload22);
                            }

                        }
                        else if (buttonReply.id == "new-appointment")
                        {
                            var requestUrl = "https://graph.facebook.com/v17.0/" + spCredentialsObj1.phone_no_id + "/messages";
                            var sendGridToken = spCredentialsObj1.token;

                            var apiRequest = new WhatsappHiReplyAPIRequest
                            {
                                messaging_product = "whatsapp",
                                recipient_type = "individual",

                                interactive = new WhatsappHiReplyAPIRequest.Interactive
                                {
                                    type = "catalog_message",
                                    body = new WhatsappHiReplyAPIRequest.Body
                                    {
                                        text = "Discover the secrets of your stars and unlock the path to success, love, and happiness. Explore our exclusive astrology services below:"
                                    },
                                    action = new WhatsappHiReplyAPIRequest.Action
                                    {
                                        name = "catalog_message"
                                    },
                                    /*
                                    footer = new WhatsappHiReplyAPIRequest.Footer
                                    {
                                        text = "Best grocery deals on WhatsApp!"
                                    }
                                    */
                                },
                                to = custMobile,
                                type = "interactive"
                            };
                            var utilFunction = new WhatsappUtils();
                            var payload = JsonConvert.SerializeObject(apiRequest);
                            var apiResponse = utilFunction.sendMessage(requestUrl, sendGridToken, payload);
                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse);


                        }
                        else if (buttonReply.id == "last-appointment")
                        {
                            var requestUrl2 = "https://graph.facebook.com/v17.0/" + spCredentialsObj1.phone_no_id + "/messages";
                            var sendGridToken2 = spCredentialsObj1.token;

                            var utilFunction = new WhatsappUtils();

                            var messageText2 = string.Format("Hello {0},\n\nWe couldn't find any appointment associated with your request. If you'd like to book a new appointment or need further assistance, please let us know.\n\n Thank you!", custName);


                            var apiRequest222 = new SendInstantMessageAPIRequest
                            {
                                messaging_product = "whatsapp",
                                recipient_type = "individual",
                                text = new SendInstantMessageAPIRequest.SendInstantMessageAPIText
                                {
                                    body = messageText2,
                                    preview_url = true,
                                },
                                to = custMobile,
                                type = "text"
                            };
                            var payload22 = JsonConvert.SerializeObject(apiRequest222);
                            var utilFunction2 = new WhatsappUtils();
                            var apiResponse22 = utilFunction2.sendMessage(requestUrl2, sendGridToken2, payload22);

                        }

                        var recipient_id = message.from;
                        var status = "responded";
                        var messageId = message.context.id;
                        var updateSpRes = await _WhatsappServices.updateWhatsappLogs(businessId, recipient_id, status, messageId, JsonConvert.SerializeObject(message.interactive.button_reply),"","");

                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WHATSAPP WEBHOOK " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(updateSpRes));



                    }
                    else if (changesValue.messages[0].type == "interactive" && changesValue.messages[0].interactive.type == "list_reply")
                    {
                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(changesValue.messages[0]));


                        var contact = changesValue.contacts[0];
                        var custMobile = contact.wa_id;
                        var custName = contact.profile.name;

                        var message = changesValue.messages[0];
                        var buttonReply = message.interactive.list_reply.title;

                        var saveMessage = await _WhatsappServices.updateOrderTrackIdResponse(message.context.id, "customize_order", buttonReply);

                        var recipient_id = message.from;
                        var status = "responded";
                        var messageId = message.context.id;
                        var updateSpRes = await _WhatsappServices.updateWhatsappLogs(businessId, recipient_id, status, messageId, JsonConvert.SerializeObject(message.interactive.list_reply),"","");

                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WHATSAPP WEBHOOK " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(updateSpRes));


                    }
                    else if (changesValue.messages[0].type == "button")
                    {

                        var contact = changesValue.contacts[0];
                        var custMobile = contact.wa_id;
                        var custName = contact.profile.name;

                        var message = changesValue.messages[0];
                        var recipient_id = message.from;
                        var status = "responded";
                        var messageId = message.context.id;
                        var updateSpRes = await _WhatsappServices.updateWhatsappLogs(businessId, recipient_id, status, messageId, message.button.text,"","");

                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WHATSAPP WEBHOOK " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(updateSpRes));

                    }
                }
                else if (changesValue.statuses != null && changesValue.statuses.Count() > 0)
                {
                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WHATSAPP WEBHOOK " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(changesValue.statuses));

                    var messageStatus = changesValue.statuses[0];
                    string errorMessage = "",messageType = "",errorCode = "";
                    if(messageStatus.errors!= null && messageStatus.errors.Count() > 0)
                    {
                        errorMessage = messageStatus.errors[0].error_data.details;
                        errorCode = Convert.ToString( messageStatus.errors[0].code);
                    }

                    if (messageStatus.conversation != null && messageStatus.conversation.origin!= null)
                    {
                        messageType = messageStatus.conversation.origin.type;
                    }
                    var updateSpRes = await _WhatsappServices.updateWhatsappLogs(businessId, messageStatus.recipient_id, messageStatus.status, messageStatus.id, errorMessage, messageType, errorCode);
                    var updateSpRes1 = await _WhatsappServices.updateWhatsappLogsV1(businessId, messageStatus.recipient_id, messageStatus.status, messageStatus.id, errorMessage, messageType, errorCode);

                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WHATSAPP WEBHOOK " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(updateSpRes));

                }
                return Ok(response);
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " EXCEPTION WHATSAPP WEBHOOK " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                response.ResponseMessage = ex.Message;
                return Ok(response);
            }
            return Ok(response);
        }

        [HttpPost]
        [Route("v3.0/whatsappWebhook")]
        public async Task<IActionResult> whatsappWebhookV30(object req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Templates Not Found", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
            try
            {
                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var userName = User.Identity?.Name;

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _WhatsappServices.authorization(authHeader, IpAddress);

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " AIRTEL WHATSAPP WEBHOOK " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));


                return Ok(response);
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " EXCEPTION WHATSAPP WEBHOOK " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                response.ResponseMessage = ex.Message;
                return Ok(response);
            }
            return Ok(response);
        }

        [HttpPost]
        [Route("v2/whatsappWebhookSave")]
        public async Task<IActionResult> whatsappWebhookV2Save(WhatsappWebhookRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Templates Not Found", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
            try
            {
                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var userName = User.Identity?.Name;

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

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WHATSAPP WEBHOOK " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));

                var changesValue = req.entry[0].changes[0].value;
                var businessId = req.entry[0].id;
                var phoneNumberId = changesValue.metadata.phone_number_id;
                var spCredentialsObj = await _WhatsappServices.getWhatsappCredentials2(phoneNumberId);

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WHATSAPP WEBHOOK " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(spCredentialsObj));


                var spCredentialsObj1 = spCredentialsObj.First();

                if (changesValue.messages != null && changesValue.messages.Count() > 0)
                {
                    if (changesValue.messages[0].type == "text")
                    {

                        var messageText = changesValue.messages[0].text.body;
                        var messageId = changesValue.messages[0].id;
                        var replyTo = "";
                        if (changesValue.messages[0].context != null)
                        {
                            replyTo = changesValue.messages[0].context.id;
                        }

                        var contact = changesValue.contacts[0];
                        var custMobile = contact.wa_id;
                        var custName = contact.profile.name;

                        var messageSaveResponse = await _WhatsappServices.insertWhatsappConversationV3(phoneNumberId, custMobile, messageText, messageId, "2", "text", replyTo);

                        if (messageSaveResponse.Count() > 0 && messageSaveResponse.First().Id == "YY")
                        {
                            await _webSocketManager.SendMessageToRoom("new_contact", "System", messageText);
                        }
                        await _webSocketManager.SendMessageToRoom("new_conversation", "System", messageText);

                        await _webSocketManager.SendMessageToRoom(custMobile, "System", messageText);

                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WHATSAPP WEBHOOK MESSAGE SAVE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(messageSaveResponse));


                        var spCheckObj = await _WhatsappServices.checkForBlockedUser(phoneNumberId, custMobile);

                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WHATSAPP WEBHOOK CHECK USER " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(spCheckObj));


                        if (spCheckObj.Count() > 0 && spCheckObj.First().Id == "Y")
                        {
                            if (messageText.ToLower().StartsWith("hi"))
                            {

                                var spTemplateMessageObj = await _WhatsappServices.getTemplateFromLibrary(spCredentialsObj1.userid, "hi_greeting");
                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WHATSAPP WEBHOOK " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(spTemplateMessageObj));

                                var utilFunction = new WhatsappUtils();
                                var requestUrl = "https://graph.facebook.com/v17.0/" + spCredentialsObj1.phone_no_id + "/messages";
                                var sendGridToken = spCredentialsObj1.token;

                                if (spTemplateMessageObj.Count() > 0)
                                {
                                    var templateList = spTemplateMessageObj.ToList();
                                    foreach (var spTemplateMessageObj1 in templateList)
                                    {
                                        // var spTemplateMessageObj1 = spTemplateMessageObj.First();
                                        //  https://graph.facebook.com/v17.0/114303904624110/messages

                                        if (spTemplateMessageObj1.template_type == "catalogue")
                                        {
                                            if (spCredentialsObj1.phone_no_id == "367337503136198")
                                            {
                                                // New Order Flow

                                                var orderGenerate = await _WhatsappServices.generateOrder(phoneNumberId, custMobile);
                                                if (orderGenerate.Count() > 0)
                                                {
                                                    var orderGenerate1 = orderGenerate.First().Extra;
                                                    var link = "https://www.kamalchickencorner.com/anlook/order" + "?mobile=" + custMobile + "&userid=" + spCredentialsObj1.userid + "&orderid=" + orderGenerate1;
                                                    var apiRequest = new SendPaymentLinkAPIRequest
                                                    {
                                                        messaging_product = "whatsapp",
                                                        recipient_type = "individual",
                                                        to = custMobile,
                                                        type = "interactive",
                                                        interactive = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIInteractive
                                                        {
                                                            type = "cta_url",
                                                            body = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIBody
                                                            {
                                                                text = "Tap the button below to order."
                                                            },
                                                            action = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIAction
                                                            {
                                                                name = "cta_url",
                                                                parameters = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIParameters
                                                                {
                                                                    display_text = "Order Now",
                                                                    url = link
                                                                }
                                                            }
                                                        }
                                                    };

                                                    var payload = JsonConvert.SerializeObject(apiRequest);
                                                    var whatsappUtilFunction = new WhatsappUtils();
                                                    var messageResponse = whatsappUtilFunction.sendMessage(requestUrl, sendGridToken, payload);
                                                }

                                            }
                                            else
                                            {
                                                var apiRequest = new WhatsappHiReplyAPIRequest
                                                {
                                                    messaging_product = "whatsapp",
                                                    recipient_type = "individual",

                                                    interactive = new WhatsappHiReplyAPIRequest.Interactive
                                                    {
                                                        type = "catalog_message",
                                                        body = new WhatsappHiReplyAPIRequest.Body
                                                        {
                                                            text = spTemplateMessageObj1.message
                                                        },
                                                        action = new WhatsappHiReplyAPIRequest.Action
                                                        {
                                                            name = "catalog_message"
                                                        },
                                                        footer = new WhatsappHiReplyAPIRequest.Footer
                                                        {
                                                            text = "Best grocery deals on WhatsApp!"
                                                        }
                                                    },
                                                    to = custMobile,
                                                    type = "interactive"
                                                };

                                                var payload = JsonConvert.SerializeObject(apiRequest);
                                                var apiResponse = utilFunction.sendMessage(requestUrl, sendGridToken, payload);
                                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse);

                                                await _WhatsappServices.insertWhatsappConversationV3(phoneNumberId, custMobile, spTemplateMessageObj1.message, "", "1", "catalogue", replyTo);



                                            }

                                        }
                                        else if (spTemplateMessageObj1.template_type == "text")
                                        {
                                            var apiRequest2 = new SendInstantMessageAPIRequest
                                            {
                                                messaging_product = "whatsapp",
                                                recipient_type = "individual",
                                                text = new SendInstantMessageAPIRequest.SendInstantMessageAPIText
                                                {
                                                    body = spTemplateMessageObj1.message,
                                                    preview_url = true,
                                                },
                                                to = custMobile,
                                                type = "text"
                                            };

                                            var payload2 = JsonConvert.SerializeObject(apiRequest2);

                                            var apiResponse2 = utilFunction.sendMessage(requestUrl, sendGridToken, payload2);

                                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY 2" + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse2);

                                            await _WhatsappServices.insertWhatsappConversationV3(phoneNumberId, custMobile, spTemplateMessageObj1.message, "", "1", "text", replyTo);

                                        }
                                        else if (spTemplateMessageObj1.template_type == "order_flow")
                                        {
                                            var libraryMessage = spTemplateMessageObj1.message;
                                            var libraryMessageArr = libraryMessage.Split("|");
                                            var businessName = libraryMessageArr[0];
                                            var orderLink = libraryMessageArr[1];
                                            var message = string.Format("Hello {0}, 👋 \n Thank you for choosing {1}! 🍽️ We’re delighted to serve you delicious meals. \nYou can place your order by replying to this message or visiting our menu: [menu link].\nLet us know if you have any special requests. Enjoy your meal! 😃🍕🥗🍛 \nLooking forward to serving you! \n{1} Team", custName, businessName);

                                            // New Order Flow

                                            var orderGenerate = await _WhatsappServices.generateOrder(phoneNumberId, custMobile);
                                            if (orderGenerate.Count() > 0)
                                            {
                                                var orderGenerate1 = orderGenerate.First().Extra;
                                                var link = /* "https://www.kamalchickencorner.com/anlook/order" */ orderLink + "?mobile=" + custMobile + "&userid=" + spCredentialsObj1.userid + "&orderid=" + orderGenerate1 + "&restaurantNumber=" + spCredentialsObj1.phone_no;
                                                var apiRequest = new SendPaymentLinkAPIRequest
                                                {
                                                    messaging_product = "whatsapp",
                                                    recipient_type = "individual",
                                                    to = custMobile,
                                                    type = "interactive",
                                                    interactive = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIInteractive
                                                    {
                                                        type = "cta_url",
                                                        body = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIBody
                                                        {
                                                            text = message
                                                        },
                                                        action = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIAction
                                                        {
                                                            name = "cta_url",
                                                            parameters = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIParameters
                                                            {
                                                                display_text = "Order Now",
                                                                url = link
                                                            }
                                                        }
                                                    }
                                                };

                                                var payload = JsonConvert.SerializeObject(apiRequest);
                                                var whatsappUtilFunction = new WhatsappUtils();
                                                var messageResponse = whatsappUtilFunction.sendMessage(requestUrl, sendGridToken, payload);

                                                await _WhatsappServices.insertWhatsappConversationV3(phoneNumberId, custMobile, link, "", "1", "catalogue", replyTo);
                                            }
                                        }
                                        else if (spTemplateMessageObj1.template_type == "order_flow_v2")
                                        {
                                            var libraryMessage = spTemplateMessageObj1.message;
                                            var libraryMessageArr = libraryMessage.Split("|");
                                            var businessName = libraryMessageArr[0];
                                            var orderLink = libraryMessageArr[1];
                                            var message = string.Format("Hello {0}, 👋 \n Thank you for choosing {1}! 🍽️ We’re delighted to serve you delicious meals. \nYou can place your order by replying to this message or visiting our menu: [menu link].\nLet us know if you have any special requests. Enjoy your meal! 😃🍕🥗🍛 \nLooking forward to serving you! \n{1} Team", custName, businessName);

                                            // New Order Flow

                                            var orderGenerate = await _WhatsappServices.generateOrder(phoneNumberId, custMobile);
                                            if (orderGenerate.Count() > 0)
                                            {
                                                var orderGenerate1 = orderGenerate.First().Extra;
                                                var link = /* "https://www.kamalchickencorner.com/anlook/order" */ orderLink + "?mobile=" + custMobile + "&userid=" + spCredentialsObj1.userid + "&orderid=" + orderGenerate1 + "&restaurantNumber=" + spCredentialsObj1.phone_no;
                                                var apiRequest = new SendPaymentLinkAPIRequest
                                                {
                                                    messaging_product = "whatsapp",
                                                    recipient_type = "individual",
                                                    to = custMobile,
                                                    type = "interactive",
                                                    interactive = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIInteractive
                                                    {
                                                        type = "cta_url",
                                                        body = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIBody
                                                        {
                                                            text = message
                                                        },
                                                        action = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIAction
                                                        {
                                                            name = "cta_url",
                                                            parameters = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIParameters
                                                            {
                                                                display_text = "Order Now",
                                                                url = link
                                                            }
                                                        }
                                                    }
                                                };

                                                var payload = JsonConvert.SerializeObject(apiRequest);
                                                var whatsappUtilFunction = new WhatsappUtils();
                                                var messageResponse = whatsappUtilFunction.sendMessage(requestUrl, sendGridToken, payload);

                                                await _WhatsappServices.insertWhatsappConversationV3(phoneNumberId, custMobile, link, "", "1", "catalogue", replyTo);
                                            }
                                        }
                                        else if (spTemplateMessageObj1.template_type == "flow2")
                                        {
                                            var libraryMessage = spTemplateMessageObj1.message;
                                            var libraryMessageArr = libraryMessage.Split("|");
                                            var businessName = libraryMessageArr[0];
                                            var message = string.Format("Hello {0},\n\n🌟 Welcome to {1}! 🌟 \n\nDiscover the secrets of your stars and unlock the path to success, love, and happiness. Explore our exclusive astrology services below.\n\n📅 Book your session today and let the stars guide you!", custName, businessName);

                                            var payload = utilFunction.createTemplatePayLoads("business_services_options_2", new string[] { custMobile, "new_appointment,last_appointment,call_now", message }); ;
                                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WHATSAPP WEBHOOK " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + payload);

                                            var apiResponse = utilFunction.sendMessage(requestUrl, sendGridToken, payload);

                                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WHATSAPP WEBHOOK " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse);

                                            var responseObj = JsonConvert.DeserializeObject<ExecuteTemplateApiResponse>(apiResponse);
                                        }
                                        else if (spTemplateMessageObj1.template_type == "flow")
                                        {
                                            var libraryMessage = spTemplateMessageObj1.message;
                                            var libraryMessageArr = libraryMessage.Split("|");
                                            var businessName = libraryMessageArr[0];
                                            var message = string.Format("Hello {0},\n\n🌟 Welcome to {1}! 🌟 \n\nDiscover the secrets of your stars and unlock the path to success, love, and happiness. Explore our exclusive astrology services below.\n\n📅 Book your session today and let the stars guide you!", custName, businessName);

                                            var apiRequest = new WhatsappHiReplyAPIRequest
                                            {
                                                messaging_product = "whatsapp",
                                                recipient_type = "individual",

                                                interactive = new WhatsappHiReplyAPIRequest.Interactive
                                                {
                                                    type = "catalog_message",
                                                    body = new WhatsappHiReplyAPIRequest.Body
                                                    {
                                                        text = message
                                                    },
                                                    action = new WhatsappHiReplyAPIRequest.Action
                                                    {
                                                        name = "catalog_message"
                                                    },
                                                    footer = new WhatsappHiReplyAPIRequest.Footer
                                                    {
                                                        text = "Best grocery deals on WhatsApp!"
                                                    }
                                                },
                                                to = custMobile,
                                                type = "interactive"
                                            };

                                            var payload = JsonConvert.SerializeObject(apiRequest);
                                            var apiResponse = utilFunction.sendMessage(requestUrl, sendGridToken, payload);
                                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse);

                                            await _WhatsappServices.insertWhatsappConversationV3(phoneNumberId, custMobile, spTemplateMessageObj1.message, "", "1", "catalogue", replyTo);

                                            var apiRequest2 = new SendPaymentLinkAPIRequest
                                            {
                                                messaging_product = "whatsapp",
                                                recipient_type = "individual",
                                                to = custMobile,
                                                type = "interactive",
                                                interactive = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIInteractive
                                                {
                                                    type = "cta_url",

                                                    body = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIBody
                                                    {
                                                        text = "Download App"
                                                    },
                                                    action = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIAction
                                                    {
                                                        name = "cta_url",
                                                        parameters = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIParameters
                                                        {
                                                            display_text = "Download App",
                                                            url = "https://play.google.com/store/apps/details?id=com.app.astroraag"
                                                        }
                                                    }
                                                }
                                            };

                                            var payload2 = JsonConvert.SerializeObject(apiRequest2);
                                            var whatsappUtilFunction = new WhatsappUtils();
                                            var messageResponse = whatsappUtilFunction.sendMessage(requestUrl, sendGridToken, payload2);

                                            var apiRequest3 = new SendPaymentLinkAPIRequest
                                            {
                                                messaging_product = "whatsapp",
                                                recipient_type = "individual",
                                                to = custMobile,
                                                type = "interactive",
                                                interactive = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIInteractive
                                                {
                                                    type = "cta_url",

                                                    body = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIBody
                                                    {
                                                        text = "Visit Website"
                                                    },
                                                    action = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIAction
                                                    {
                                                        name = "cta_url",
                                                        parameters = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIParameters
                                                        {
                                                            display_text = "Visit Website",
                                                            url = "https://astroraag.com"
                                                        }
                                                    }
                                                }
                                            };

                                            var payload3 = JsonConvert.SerializeObject(apiRequest3);
                                            var messageResponse2 = whatsappUtilFunction.sendMessage(requestUrl, sendGridToken, payload3);
                                        }
                                    }

                                }

                            }
                            else if (messageText.ToLower().Contains("table no."))
                            {
                                string message = messageText;
                                string pattern = @"Table No\. (\d+)";

                                // Use Regex to find the table number
                                Match match = Regex.Match(message, pattern);
                                if (match.Success)
                                {
                                    string tableNumber = match.Groups[1].Value;

                                    var spTableReservationObj3 = await _WhatsappServices.reserveOrderTable(spCredentialsObj1.userid, custMobile, tableNumber);

                                    var spTemplateMessageObj = await _WhatsappServices.getTemplateFromLibrary(spCredentialsObj1.userid, "hi_greeting");
                                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WHATSAPP WEBHOOK " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(spTemplateMessageObj));

                                    var utilFunction = new WhatsappUtils();
                                    var requestUrl = "https://graph.facebook.com/v17.0/" + spCredentialsObj1.phone_no_id + "/messages";
                                    var sendGridToken = spCredentialsObj1.token;

                                    if (spTemplateMessageObj.Count() > 0)
                                    {
                                        var templateList = spTemplateMessageObj.ToList();
                                        foreach (var spTemplateMessageObj1 in templateList)
                                        {
                                            if (spTemplateMessageObj1.template_type == "order_flow")
                                            {
                                                var libraryMessage = spTemplateMessageObj1.message;
                                                var libraryMessageArr = libraryMessage.Split("|");
                                                var businessName = libraryMessageArr[0];
                                                var orderLink = libraryMessageArr[1];

                                                message = string.Format("Hello {0}, 👋 \n Thank you for choosing {1}! 🍽️ We’re delighted to serve you delicious meals. \nYou can place your order by replying to this message or visiting our menu: [menu link].\nLet us know if you have any special requests. Enjoy your meal! 😃🍕🥗🍛 \nLooking forward to serving you! \n{1} Team", custName, businessName);

                                                // New Order Flow

                                                var orderGenerate = await _WhatsappServices.generateOrder(phoneNumberId, custMobile);
                                                if (orderGenerate.Count() > 0)
                                                {
                                                    var orderGenerate1 = orderGenerate.First().Extra;
                                                    var link = /* "https://www.kamalchickencorner.com/anlook/order" */ orderLink + "?mobile=" + custMobile + "&userid=" + spCredentialsObj1.userid + "&orderid=" + orderGenerate1 + "&restaurantNumber=" + spCredentialsObj1.phone_no;
                                                    var apiRequest = new SendPaymentLinkAPIRequest
                                                    {
                                                        messaging_product = "whatsapp",
                                                        recipient_type = "individual",
                                                        to = custMobile,
                                                        type = "interactive",
                                                        interactive = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIInteractive
                                                        {
                                                            type = "cta_url",
                                                            body = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIBody
                                                            {
                                                                text = message
                                                            },
                                                            action = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIAction
                                                            {
                                                                name = "cta_url",
                                                                parameters = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIParameters
                                                                {
                                                                    display_text = "Order Now",
                                                                    url = link
                                                                }
                                                            }
                                                        }
                                                    };

                                                    var payload = JsonConvert.SerializeObject(apiRequest);
                                                    var whatsappUtilFunction = new WhatsappUtils();
                                                    var messageResponse = whatsappUtilFunction.sendMessage(requestUrl, sendGridToken, payload);
                                                    await _WhatsappServices.orderMessagesCountV1(spCredentialsObj1.phone_no_id, custMobile);
                                                }
                                            }
                                        }

                                    }

                                }
                            }
                            else if (messageText.ToLower().Contains("table_no."))
                            {
                                string message = messageText;
                                string pattern = @"Table No\. (\d+)";

                                // Use Regex to find the table number
                                Match match = Regex.Match(message, pattern);
                                if (match.Success)
                                {
                                    string tableNumber = match.Groups[1].Value;

                                    var spTableReservationObj3 = await _WhatsappServices.reserveOrderTable(spCredentialsObj1.userid, custMobile, tableNumber);

                                    if (spTableReservationObj3.Count() > 0)
                                    {
                                        var spTableReservationObj31 = spTableReservationObj3.First();



                                        if (spTableReservationObj31.Id == "Y")
                                        {
                                            var paramArr = spTableReservationObj31.Extra.Split("|");

                                            // Define your variables
                                            string reservationDate = paramArr[1];
                                            string reservationTime = paramArr[2];
                                            string numberOfGuests = "NA";
                                            string restaurantContactNumber = paramArr[4];
                                            string restaurantName = paramArr[3];

                                            // Use string interpolation to replace placeholders
                                            var requestUrl = "https://graph.facebook.com/v17.0/" + spCredentialsObj1.phone_no_id + "/messages";
                                            var sendGridToken = spCredentialsObj1.token;
                                            var utilFunction = new WhatsappUtils();
                                            var payload = utilFunction.createTemplatePayLoads("catelog_shoot", new string[] { custMobile, "Hello there! curious to see what we’ve got. Check out our catalog and explore all the amazing options! Tap the link below to start browsing and find your favorites!" });



                                            var apiResponse = utilFunction.sendMessage(requestUrl, sendGridToken, payload);
                                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse);

                                        }

                                    }

                                }
                            }


                        }

                        var custNameWithoutEmojis = WhatsappUtils.RemoveEmojis(custName);

                        custMobile = custMobile.Replace("+", "");
                        custMobile = custMobile.Replace(" ", "");

                        var spContactInsert = await _WhatsappServices.insertContactFromWhatsappResponse(phoneNumberId, custMobile, custNameWithoutEmojis);
                    }
                    else if (changesValue.messages[0].type == "order2")
                    {
                        var order = changesValue.messages[0].order;
                        var contact = changesValue.contacts[0];
                        var custMobile = contact.wa_id;
                        var custName = contact.profile.name;
                        var catalogId = order.catalog_id;
                        var orders = order.product_items;
                        var orderId = changesValue.messages[0].timestamp;
                        phoneNumberId = changesValue.metadata.phone_number_id;

                        foreach (var item in orders)
                        {
                            response.ResponseCode = "00";
                            response.ResponseCode = "Catalog Inserted";
                            await _WhatsappServices.insertCatelogOrder(req.entry[0].id, catalogId, item.product_retailer_id, Convert.ToString(item.quantity), Convert.ToString(item.item_price), item.currency, custMobile, custName, JsonConvert.SerializeObject(req), orderId, phoneNumberId, "");
                        }

                        //  https://graph.facebook.com/v17.0/114303904624110/messages
                        var requestUrl = "https://graph.facebook.com/v17.0/" + spCredentialsObj1.phone_no_id + "/messages";
                        var sendGridToken = spCredentialsObj1.token;

                        var apiRequest = new WhatsappHiReplyAPIRequest
                        {
                            messaging_product = "whatsapp",
                            recipient_type = "individual",
                            interactive = new WhatsappHiReplyAPIRequest.Interactive
                            {
                                type = "location_request_message",
                                body = new WhatsappHiReplyAPIRequest.Body
                                {
                                    text = "Please provide delivery address. You can either manually *enter an address* or *share your current location*."
                                },
                                action = new WhatsappHiReplyAPIRequest.Action
                                {
                                    name = "send_location"
                                }
                            },
                            to = custMobile,
                            type = "interactive"
                        };

                        var payload = JsonConvert.SerializeObject(apiRequest);
                        var utilFunction = new WhatsappUtils();
                        var apiResponse = utilFunction.sendMessage(requestUrl, sendGridToken, payload);


                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse);


                    }
                    else if (changesValue.messages[0].type == "order3")
                    {
                        var order = changesValue.messages[0].order;
                        var contact = changesValue.contacts[0];
                        var custMobile = contact.wa_id;
                        var custName = contact.profile.name;
                        var catalogId = order.catalog_id;
                        var orders = order.product_items;
                        var orderId = changesValue.messages[0].timestamp;
                        phoneNumberId = changesValue.metadata.phone_number_id;
                        var insertObjs = new List<InsertCatelogOrderSPResponse>();
                        foreach (var item in orders)
                        {
                            response.ResponseCode = "00";
                            response.ResponseCode = "Catalog Inserted";
                            var insertObj = await _WhatsappServices.insertCatelogOrder(req.entry[0].id, catalogId, item.product_retailer_id, Convert.ToString(item.quantity), Convert.ToString(item.item_price), item.currency, custMobile, custName, JsonConvert.SerializeObject(req), orderId, phoneNumberId, "");
                            insertObjs.Add(insertObj.First());
                        }

                        if (insertObjs.Count() > 0 && insertObjs.First().Extra != "")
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
                                    type = "button",
                                    body = new RequestAddressMetaBody
                                    {
                                        text = "Are you wanted to continue with the previously used address: " + insertObjs.First().Extra + "?"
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


                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse);

                        }



                    }
                    else if (changesValue.messages[0].type == "order")
                    {
                        var order = changesValue.messages[0].order;
                        var contact = changesValue.contacts[0];
                        var custMobile = contact.wa_id;
                        var custName = contact.profile.name;
                        var catalogId = order.catalog_id;
                        var orders = order.product_items;
                        var orderId = changesValue.messages[0].timestamp;
                        phoneNumberId = changesValue.metadata.phone_number_id;


                        var orderGenerate = await _WhatsappServices.generateOrder(phoneNumberId, custMobile);
                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY ORDER ITEMS " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(orders));

                        if (orderGenerate.Count() > 0)
                        {
                            var orderGenerate1 = orderGenerate.First();
                            var orderId2 = orderGenerate1.Extra;
                            // var trackId = responseObj.messages[0].id;
                            var insertObjs = new List<InsertCatelogOrderSPResponse>();
                            int itemCount = 0;
                            decimal orderPrice = 0;
                            foreach (var item in orders)
                            {
                                response.ResponseCode = "00";
                                response.ResponseCode = "Catalog Inserted";
                                var insertObj = await _WhatsappServices.insertCatelogOrder(req.entry[0].id, catalogId, item.product_retailer_id, Convert.ToString(item.quantity), Convert.ToString(item.item_price), item.currency, custMobile, custName, JsonConvert.SerializeObject(req), orderId2, phoneNumberId, "");
                                insertObjs.Add(insertObj.First());
                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY ORDER SINGLE ITEM " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(item));
                                itemCount += 1;
                                orderPrice += (item.quantity * item.item_price);
                            }

                            var replyTo = "";
                            if (changesValue.messages[0].context != null)
                            {
                                replyTo = changesValue.messages[0].context.id;
                            }
                            string messageText = itemCount + " items \n"
                                 + $"Rs. {orderPrice:F2}"
                                + " (estimated total)";
                            await _WhatsappServices.insertWhatsappConversationV3(phoneNumberId, custMobile, messageText, changesValue.messages[0].id, "2", "catelogue_order", replyTo);



                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY ORDER SINGLE ITEM " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(insertObjs));

                            if (insertObjs.Count() > 0 && insertObjs.First().Extra.Contains("|"))
                            {
                                var spResParams = insertObjs.First().Extra.Split("|");
                                var orderType = spResParams[0];
                                var customerName = spResParams[2];

                                if (orderType == "dinning")
                                {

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
                                            await _WhatsappServices.insertWhatsappConversationV3(phoneNumberId, custMobile, "Please Select Your Prefrence", trackId, "1", "text", "");

                                            foreach (var option in orderTypesArr)
                                            {
                                                await _WhatsappServices.insertWhatsappConversationV3(phoneNumberId, custMobile, option, "", "1", "button", "");

                                            }
                                        }

                                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " META RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(responseObj));

                                    }

                                }
                            }


                        }


                    }
                    else if (changesValue.messages[0].type == "location")
                    {

                        var contact = changesValue.contacts[0];
                        var custMobile = contact.wa_id;
                        var custName = contact.profile.name;
                        var latitude = changesValue.messages[0].location.latitude;
                        var longitude = changesValue.messages[0].location.longitude;

                        var updateOrderAddressSPRes = await _WhatsappServices.updateCatelogOrderLocation(req.entry[0].id, custMobile, latitude, longitude, "1");



                        //  https://graph.facebook.com/v17.0/114303904624110/messages
                        var requestUrl = "https://graph.facebook.com/v17.0/" + spCredentialsObj1.phone_no_id + "/messages";
                        var sendGridToken = spCredentialsObj1.token;

                        var apiRequest2 = new SendInstantMessageAPIRequest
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

                        var payload = JsonConvert.SerializeObject(apiRequest2);
                        var utilFunction = new WhatsappUtils();
                        var apiResponse = utilFunction.sendMessage(requestUrl, sendGridToken, payload);

                        await _WhatsappServices.orderMessagesCountV1(spCredentialsObj1.phone_no_id, custMobile);

                        // Customize your order
                        if (updateOrderAddressSPRes.Count() > 0 && updateOrderAddressSPRes.First().Extra.Contains("|"))
                        {
                            var updateAdressParams = updateOrderAddressSPRes.First().Extra.Split("|");
                            var orderId2 = updateAdressParams[1];
                            var message = "Customize you order according to your test";
                            var payload2 = utilFunction.createTemplatePayLoads("customize_your_test", new string[] { custMobile, message });
                            /*
                            var apiResponse2 = utilFunction.sendMessage(requestUrl, sendGridToken, payload2);

                            var responseObj2 = JsonConvert.DeserializeObject<ExecuteTemplateApiResponse>(apiResponse2);

                            var trackId2 = responseObj2.messages[0].id;

                            await _WhatsappServices.attachOrderTrackingId(orderId2, trackId2, "customize_order");

                            */
                        }

                        //

                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse);

                    }
                    else if (changesValue.messages[0].type == "interactive" && changesValue.messages[0].interactive.type == "nfm_reply")
                    {

                        var contact = changesValue.contacts[0];
                        var custMobile = contact.wa_id;
                        var custName = contact.profile.name;


                        if (changesValue.messages[0].interactive.nfm_reply.name == "flow")
                        {
                            var json = changesValue.messages[0].interactive.nfm_reply.response_json;
                            var nfmReplyData = JsonConvert.DeserializeObject<Dictionary<string, dynamic>>(json);
                            // Accessing values
                            var flowToken2 = nfmReplyData["flow_token"];

                            if (flowToken2 == "provide_address")
                            {
                                var address2 = nfmReplyData["address"];
                                var landmark = nfmReplyData["landmark"];
                                var city = nfmReplyData["city"];
                                var pincode = nfmReplyData["pincode"];
                                var formattedAddress = "";
                                if (address2 != null)
                                {
                                    formattedAddress += address2 + " , ";
                                }
                                if (landmark != null)
                                {
                                    formattedAddress += landmark + " ,  ";
                                }

                                if (city != null)
                                {
                                    formattedAddress += city + " ";
                                }
                                if (pincode != null)
                                {
                                    formattedAddress += pincode + " ";
                                }

                                var saveMessage2 = await _WhatsappServices.updateOrderTrackIdResponse(custMobile, "insert_address", formattedAddress);



                                var saveMessage = await _WhatsappServices.updateOrderType(custMobile, "last_order");

                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(saveMessage));

                                if (saveMessage.Count() > 0)
                                {
                                    var saveMessage1 = saveMessage.First();
                                    var paramArr = saveMessage1.Extra.Split("|");

                                    var address = paramArr[0];
                                    var orderId = paramArr[1];
                                    decimal deliveryFee = 0;
                                    if (custMobile.StartsWith("1") || custMobile.Contains("9168805979"))
                                    {
                                        var spOrderObj = await _WhatsappServices.getOrderDetailsForDoordash(orderId);

                                        if (spOrderObj.Count() > 0)
                                        {
                                            var spOrderObj1 = spOrderObj.First();

                                            if (spOrderObj1.Id == "Y")
                                            {
                                                var resParam = spOrderObj1.Extra.Split("|");
                                                var external_delivery_id = resParam[0];
                                                var pickup_address = resParam[1];
                                                var pickup_business_name = resParam[2];
                                                var pickup_phone_number = resParam[3];
                                                var pickup_external_business_id = resParam[4];
                                                var pickup_external_store_id = resParam[5];
                                                var dropoff_address = resParam[6];

                                                string requestUrlDoordash = "https://openapi.doordash.com/drive/v2/quotes";
                                                var apiResponseDoordash = new DoordashUtil().fetchQuote(requestUrlDoordash, external_delivery_id, pickup_address, pickup_business_name, pickup_phone_number, pickup_external_business_id, pickup_external_store_id, dropoff_address);
                                                var apiResponseDecoded = JsonConvert.DeserializeObject<Objects.Response.Doordash.CreateQuoteResponse>(apiResponseDoordash);

                                                deliveryFee = Convert.ToDecimal(apiResponseDecoded.order_value) / 100;

                                                await _WhatsappServices.updateOrderTrackIdResponse(custMobile, "delivery_fee_update", Convert.ToString(apiResponseDecoded.order_value));

                                            }
                                        }
                                    }


                                    var custMobile1 = paramArr[2];
                                    var custName1 = paramArr[3];
                                    var userid = paramArr[4];
                                    var flowToken = paramArr[5];
                                    var flowId = paramArr[6];
                                    var flowCta = paramArr[7];
                                    var flowAction = paramArr[8];
                                    var screen = paramArr[9];
                                    var subtotal = Convert.ToString("Subtotal          : " + paramArr[10]);
                                    var deliveryFee2 = Convert.ToString("Delivery Fee      : " + deliveryFee);
                                    var otherFee = Convert.ToString("Other Fee         : " + paramArr[12]);
                                    var taxes = Convert.ToString("Taxes             : " + paramArr[13]);
                                    var total = Convert.ToString("Total             : " + (deliveryFee + Convert.ToDecimal(paramArr[10])));
                                    var flowVersion = paramArr[15];


                                    // FLOW
                                    //  https://graph.facebook.com/v17.0/114303904624110/messages
                                    var flowRequestUrl = "https://graph.facebook.com/v17.0/" + spCredentialsObj1.phone_no_id + "/messages";
                                    var sendGridToken2 = spCredentialsObj1.token;
                                    var utilFunction = new WhatsappUtils();
                                    var payload = utilFunction.createTemplatePayLoads("order_flow_send", new string[] { custMobile, "Confirm Your Order", flowToken, flowId, flowCta, flowAction, screen, subtotal, deliveryFee2, otherFee, taxes, total, flowVersion });



                                    var apiResponse2 = utilFunction.sendMessage(flowRequestUrl, sendGridToken2, payload);

                                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse2);

                                }

                            }
                            else
                            {

                                var kitchenNotes = "";
                                if (nfmReplyData.ContainsKey("question2RadioButtons"))
                                {
                                    var spice = nfmReplyData["question2RadioButtons"];
                                    kitchenNotes += "Spice :" + spice + " ";
                                }
                                if (nfmReplyData.ContainsKey("question3RadioButtons"))
                                {
                                    var sweet = nfmReplyData["question3RadioButtons"];
                                    kitchenNotes += "Sweetness :" + sweet + " ";
                                }

                                var saveMessage = await _WhatsappServices.updateOrderTrackIdResponse(custMobile, "customize_test", kitchenNotes);

                                var saveMessage2 = await _WhatsappServices.updateOrderType(custMobile, "last_order");

                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK LAST ORDER " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(saveMessage2));


                                if (saveMessage2.Count() > 0)
                                {
                                    var saveMessage1 = saveMessage2.First();
                                    var paramArr = saveMessage1.Extra.Split("|");

                                    var address = paramArr[0];
                                    var orderId = paramArr[1];
                                    var custMobile1 = paramArr[2];
                                    var custName1 = paramArr[3];
                                    var userid = paramArr[4];
                                    var flowToken = paramArr[5];
                                    var flowId = paramArr[6];
                                    var flowCta = paramArr[7];
                                    var flowAction = paramArr[8];
                                    var screen = paramArr[9];
                                    var subtotal = paramArr[10];
                                    var deliveryFee = paramArr[11];
                                    var otherFee = paramArr[12];
                                    var taxes = paramArr[13];
                                    var total = paramArr[14];
                                    var flowVersion = paramArr[15];

                                    GeneratePaymentIntentRequest payment = new GeneratePaymentIntentRequest
                                    {
                                        custMobile = custMobile1,
                                        orderId = orderId,
                                        custName = custName1,
                                        userid = spCredentialsObj1.userid
                                    };
                                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK PAYMENT LINK REQUEST " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(payment));

                                    // UtilFunction utilFunction2 = new UtilFunction();

                                    // Doordash
                                    string paymentApiResponse = new UtilFunction().PostMethod2(applicationBaseUrl + "/api/Order/generatePaymentIntent", "YW5sb29rQGdtYWlsLmNvbTpBbmxvb2tAMTIzNDU=", JsonConvert.SerializeObject(payment));
                                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK PAYMENT LINK RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(paymentApiResponse));

                                    // 

                                }
                            }

                        }
                        else
                        {
                            var address_json = changesValue.messages[0].interactive.nfm_reply.response_json;
                            var address_body = changesValue.messages[0].interactive.nfm_reply.body;

                            var addressJsonDecoded = new WhatsappOrderAddressFormValuesRequest();

                            string addressString = "";

                            try
                            {
                                addressJsonDecoded = JsonConvert.DeserializeObject<WhatsappOrderAddressFormValuesRequest>(address_json);
                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK ADDRESS DECODE 1" + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(addressJsonDecoded));
                                if (addressJsonDecoded != null && addressJsonDecoded.values != null)
                                {
                                    addressString = WhatsappUtils.formatAddress(addressJsonDecoded);
                                }
                                else
                                {
                                    var addressJsonDecoded2 = JsonConvert.DeserializeObject<WhatsappOrderAddressFormValuesValues>(address_json);

                                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK ADDRESS DECODE 2" + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(addressJsonDecoded2));
                                    addressJsonDecoded = new WhatsappOrderAddressFormValuesRequest
                                    {
                                        values = addressJsonDecoded2
                                    };
                                    addressString = WhatsappUtils.formatAddress(addressJsonDecoded);
                                }

                            }
                            catch (Exception ex)
                            {
                                var addressJsonDecoded2 = JsonConvert.DeserializeObject<WhatsappOrderAddressFormValuesValues>(address_json);

                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK ADDRESS DECODE 2" + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(addressJsonDecoded2));
                                addressJsonDecoded = new WhatsappOrderAddressFormValuesRequest
                                {
                                    values = addressJsonDecoded2
                                };
                                addressString = WhatsappUtils.formatAddress(addressJsonDecoded);
                            }

                            var saveMessage = await _WhatsappServices.updateCatelogOrderLocation(req.entry[0].id, custMobile, JsonConvert.SerializeObject(addressJsonDecoded), addressString, "2", addressJsonDecoded?.values?.name);


                            if (saveMessage.Count() > 0)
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

                                UtilFunction utilFunction2 = new UtilFunction();
                                string paymentApiResponse = utilFunction2.PostMethod2(applicationBaseUrl + "/api/Order/generatePaymentIntent", "YW5sb29rQGdtYWlsLmNvbTpBbmxvb2tAMTIzNDU=", JsonConvert.SerializeObject(payment));
                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK PAYMENT LINK RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(paymentApiResponse));


                                // Customize your order
                                var utilFunction3 = new WhatsappUtils();
                                var requestUrl2 = "https://graph.facebook.com/v17.0/" + spCredentialsObj1.phone_no_id + "/messages";
                                var sendGridToken2 = spCredentialsObj1.token;
                                var message = "Customize you order according to your test";
                                var payload2 = utilFunction3.createTemplatePayLoads("customize_your_test", new string[] { custMobile, message });
                                /*
                                var apiResponse2 = utilFunction3.sendMessage(requestUrl2, sendGridToken2, payload2);

                                var responseObj2 = JsonConvert.DeserializeObject<ExecuteTemplateApiResponse>(apiResponse2);

                                var trackId2 = responseObj2.messages[0].id;

                                await _WhatsappServices.attachOrderTrackingId(orderId, trackId2, "customize_order");
                                */
                                // Doordash

                                if (custMobile.StartsWith("1") || custMobile.Contains("9168805979"))
                                {
                                    var spOrderObj = await _WhatsappServices.getOrderDetailsForDoordash(orderId);

                                    if (spOrderObj.Count() > 0)
                                    {
                                        var spOrderObj1 = spOrderObj.First();

                                        if (spOrderObj1.Id == "Y")
                                        {
                                            var resParam = spOrderObj1.Extra.Split("|");
                                            var external_delivery_id = resParam[0];
                                            var pickup_address = resParam[1];
                                            var pickup_business_name = resParam[2];
                                            var pickup_phone_number = resParam[3];
                                            var pickup_external_business_id = resParam[4];
                                            var pickup_external_store_id = resParam[5];
                                            var dropoff_address = resParam[6];

                                            string requestUrlDoordash = "https://openapi.doordash.com/drive/v2/quotes";
                                            var apiResponseDoordash = new DoordashUtil().fetchQuote(requestUrlDoordash, external_delivery_id, pickup_address, pickup_business_name, pickup_phone_number, pickup_external_business_id, pickup_external_store_id, dropoff_address);
                                            var apiResponseDecoded = JsonConvert.DeserializeObject<Objects.Response.Doordash.CreateQuoteResponse>(apiResponseDoordash);
                                        }
                                    }
                                }

                                // 
                            }

                            //  https://graph.facebook.com/v17.0/114303904624110/messages
                            var requestUrl = "https://graph.facebook.com/v17.0/" + spCredentialsObj1.phone_no_id + "/messages";
                            var sendGridToken = spCredentialsObj1.token;

                            var apiRequest2 = new SendInstantMessageAPIRequest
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

                            var payload = JsonConvert.SerializeObject(apiRequest2);
                            var utilFunction = new WhatsappUtils();

                            // var apiResponse = utilFunction.sendMessage(requestUrl, sendGridToken, payload);

                            // CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse);

                        }





                    }
                    else if (changesValue.messages[0].type == "interactive" && changesValue.messages[0].interactive.type == "button_reply")
                    {
                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(changesValue.messages[0]));


                        var contact = changesValue.contacts[0];
                        var custMobile = contact.wa_id;
                        var custName = contact.profile.name;

                        var message = changesValue.messages[0];
                        var buttonReply = message.interactive.button_reply;

                        string messageText = "";
                        var messageId2 = changesValue.messages[0].id;
                        if (changesValue.messages[0].interactive.button_reply != null)
                        {
                            messageText = changesValue.messages[0].interactive.button_reply.title;
                        }
                        var replyTo = "";
                        if (changesValue.messages[0].context != null)
                        {
                            replyTo = changesValue.messages[0].context.id;
                        }

                        await _WhatsappServices.insertWhatsappConversationV3(phoneNumberId, custMobile, messageText, messageId2, "2", "text", replyTo);

                        if (buttonReply.id == "address-change-button_new")
                        {

                            /*
                            //  https://graph.facebook.com/v17.0/114303904624110/messages
                            var requestUrl2 = "https://graph.facebook.com/v17.0/" + spCredentialsObj1.phone_no_id + "/messages";
                            var sendGridToken2 = spCredentialsObj1.token;
                            var utilFunction = new WhatsappUtils();
                            var payload = utilFunction.createTemplatePayLoads("address_form", new string[] { custMobile, "Almost there! Please fill in your delivery address so we can get your order to the right place. Your convenience is our priority! Tap below to add your address", "IN" });


                            var apiResponse2 = utilFunction.sendMessage(requestUrl2, sendGridToken2, payload);


                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse2);
                            */


                            var saveMessage = await _WhatsappServices.updateOrderType(custMobile, "address_flow");

                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(saveMessage));

                            if (saveMessage.Count() > 0)
                            {
                                var saveMessage1 = saveMessage.First();
                                var paramArr = saveMessage1.Extra.Split("|");

                                var address = paramArr[0];
                                var orderId = paramArr[1];
                                var custMobile1 = paramArr[2];
                                var custName1 = paramArr[3];
                                var userid = paramArr[4];
                                var flowToken = paramArr[5];
                                var flowId = paramArr[6];
                                var flowCta = paramArr[7];
                                var flowAction = paramArr[8];
                                var screen = paramArr[9];
                                var flowVersion = paramArr[10];

                                // FLOW
                                //  https://graph.facebook.com/v17.0/114303904624110/messages
                                var flowRequestUrl = "https://graph.facebook.com/v17.0/" + spCredentialsObj1.phone_no_id + "/messages";
                                var sendGridToken2 = spCredentialsObj1.token;
                                var utilFunction = new WhatsappUtils();
                                var payload = utilFunction.createTemplatePayLoads("address_flow_send", new string[] { custMobile, "Please provide delivery address", flowToken, flowId, flowCta, flowAction, screen, flowVersion });



                                var apiResponse2 = utilFunction.sendMessage(flowRequestUrl, sendGridToken2, payload);

                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse2);


                                // 


                            }




                        }
                        else if (buttonReply.id == "address-confirm-button_new")
                        {

                            var saveMessage = await _WhatsappServices.updateOrderType(custMobile, "last_order");

                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(saveMessage));

                            if (saveMessage.Count() > 0)
                            {
                                var saveMessage1 = saveMessage.First();
                                var paramArr = saveMessage1.Extra.Split("|");

                                var address = paramArr[0];
                                var orderId = paramArr[1];

                                decimal deliveryFee = 0;
                                if (custMobile.StartsWith("1") || custMobile.Contains("9168805979"))
                                {
                                    var spOrderObj = await _WhatsappServices.getOrderDetailsForDoordash(orderId);

                                    if (spOrderObj.Count() > 0)
                                    {
                                        var spOrderObj1 = spOrderObj.First();

                                        if (spOrderObj1.Id == "Y")
                                        {
                                            var resParam = spOrderObj1.Extra.Split("|");
                                            var external_delivery_id = resParam[0];
                                            var pickup_address = resParam[1];
                                            var pickup_business_name = resParam[2];
                                            var pickup_phone_number = resParam[3];
                                            var pickup_external_business_id = resParam[4];
                                            var pickup_external_store_id = resParam[5];
                                            var dropoff_address = resParam[6];

                                            string requestUrlDoordash = "https://openapi.doordash.com/drive/v2/quotes";
                                            var apiResponseDoordash = new DoordashUtil().fetchQuote(requestUrlDoordash, external_delivery_id, pickup_address, pickup_business_name, pickup_phone_number, pickup_external_business_id, pickup_external_store_id, dropoff_address);
                                            var apiResponseDecoded = JsonConvert.DeserializeObject<Objects.Response.Doordash.CreateQuoteResponse>(apiResponseDoordash);

                                            deliveryFee = Convert.ToDecimal(apiResponseDecoded.order_value) / 100;

                                            await _WhatsappServices.updateOrderTrackIdResponse(custMobile, "delivery_fee_update", Convert.ToString(apiResponseDecoded.order_value));

                                        }
                                    }
                                }
                                var custMobile1 = paramArr[2];
                                var custName1 = paramArr[3];
                                var userid = paramArr[4];
                                var flowToken = paramArr[5];
                                var flowId = paramArr[6];
                                var flowCta = paramArr[7];
                                var flowAction = paramArr[8];
                                var screen = paramArr[9];
                                var subtotal = Convert.ToString("Subtotal          : " + paramArr[10]);
                                var deliveryFee2 = Convert.ToString("Delivery Fee      : " + deliveryFee);
                                var otherFee = Convert.ToString("Other Fee         : " + paramArr[12]);
                                var taxes = Convert.ToString("Taxes             : " + paramArr[13]);
                                var total = Convert.ToString("Total             : " + (deliveryFee + Convert.ToDecimal(paramArr[10])));
                                var flowVersion = paramArr[15];


                                // FLOW
                                //  https://graph.facebook.com/v17.0/114303904624110/messages
                                var flowRequestUrl = "https://graph.facebook.com/v17.0/" + spCredentialsObj1.phone_no_id + "/messages";
                                var sendGridToken2 = spCredentialsObj1.token;
                                var utilFunction = new WhatsappUtils();
                                var payload = utilFunction.createTemplatePayLoads("order_flow_send", new string[] { custMobile, "Confirm Your Order", flowToken, flowId, flowCta, flowAction, screen, subtotal, deliveryFee2, otherFee, taxes, total, flowVersion });



                                var apiResponse2 = utilFunction.sendMessage(flowRequestUrl, sendGridToken2, payload);

                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse2);


                                // 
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
                                string paymentApiResponse = new UtilFunction().PostMethod2("https://api.anlook.com/api/Order/generatePaymentIntent", "YW5sb29rQGdtYWlsLmNvbTpBbmxvb2tAMTIzNDU=", JsonConvert.SerializeObject(payment));
                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK PAYMENT LINK RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(paymentApiResponse));

                                // Doordash

                                if (custMobile.StartsWith("1") || custMobile.Contains("9168805979"))
                                {
                                    var spOrderObj = await _WhatsappServices.getOrderDetailsForDoordash(orderId);

                                    if (spOrderObj.Count() > 0)
                                    {
                                        var spOrderObj1 = spOrderObj.First();

                                        if (spOrderObj1.Id == "Y")
                                        {
                                            var resParam = spOrderObj1.Extra.Split("|");
                                            var external_delivery_id = resParam[0];
                                            var pickup_address = resParam[1];
                                            var pickup_business_name = resParam[2];
                                            var pickup_phone_number = resParam[3];
                                            var pickup_external_business_id = resParam[4];
                                            var pickup_external_store_id = resParam[5];
                                            var dropoff_address = resParam[6];

                                            string requestUrlDoordash = "https://openapi.doordash.com/drive/v2/quotes";
                                            var apiResponseDoordash = new DoordashUtil().fetchQuote(requestUrlDoordash, external_delivery_id, pickup_address, pickup_business_name, pickup_phone_number, pickup_external_business_id, pickup_external_store_id, dropoff_address);
                                            var apiResponseDecoded = JsonConvert.DeserializeObject<Objects.Response.Doordash.CreateQuoteResponse>(apiResponseDoordash);
                                        }
                                    }
                                }

                                // 
                                */
                            }


                            //  https://graph.facebook.com/v17.0/114303904624110/messages
                            var requestUrl2 = "https://graph.facebook.com/v17.0/" + spCredentialsObj1.phone_no_id + "/messages";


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

                            // var apiResponse2 = utilFunction2.sendMessage(requestUrl2, sendGridToken2, payload2);

                            // CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse2);

                        }
                        else if (buttonReply.id == "address-change-button")
                        {
                            //  https://graph.facebook.com/v17.0/114303904624110/messages
                            var requestUrl2 = "https://graph.facebook.com/v17.0/" + spCredentialsObj1.phone_no_id + "/messages";
                            var sendGridToken2 = spCredentialsObj1.token;
                            var utilFunction = new WhatsappUtils();
                            string provideAddressMessage = "Almost there! Please fill in your delivery address so we can get your order to the right place. Your convenience is our priority! Tap below to add your address";
                            var payload = utilFunction.createTemplatePayLoads("address_form", new string[] { custMobile, provideAddressMessage, "IN" });


                            var apiResponse2 = utilFunction.sendMessage(requestUrl2, sendGridToken2, payload);
                            await _WhatsappServices.orderMessagesCountV1(spCredentialsObj1.phone_no_id, custMobile);
                            await _WhatsappServices.insertWhatsappConversationV3(phoneNumberId, custMobile, provideAddressMessage, "", "1", "text", "");

                            await _WhatsappServices.insertWhatsappConversationV3(phoneNumberId, custMobile, "Provide Address", "", "1", "button", "");


                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse2);

                        }
                        else if (buttonReply.id == "address-confirm-button")
                        {

                            var saveMessage = await _WhatsappServices.updateOrderType(custMobile, "last_order_address_confirm");

                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(saveMessage));

                            if (saveMessage.Count() > 0)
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

                                // Doordash

                                if (custMobile.StartsWith("1") || custMobile.Contains("++9168805979"))
                                {
                                    var spOrderObj = await _WhatsappServices.getOrderDetailsForDoordash(orderId);

                                    if (spOrderObj.Count() > 0)
                                    {
                                        var spOrderObj1 = spOrderObj.First();

                                        if (spOrderObj1.Id == "Y")
                                        {
                                            var resParam = spOrderObj1.Extra.Split("|");
                                            var external_delivery_id = resParam[0];
                                            var pickup_address = resParam[1];
                                            var pickup_business_name = resParam[2];
                                            var pickup_phone_number = resParam[3];
                                            var pickup_external_business_id = resParam[4];
                                            var pickup_external_store_id = resParam[5];
                                            var dropoff_address = resParam[6];

                                            string requestUrlDoordash = "https://openapi.doordash.com/drive/v2/quotes";
                                            var apiResponseDoordash = new DoordashUtil().fetchQuote(requestUrlDoordash, external_delivery_id, pickup_address, pickup_business_name, pickup_phone_number, pickup_external_business_id, pickup_external_store_id, dropoff_address);
                                            var apiResponseDecoded = JsonConvert.DeserializeObject<Objects.Response.Doordash.CreateQuoteResponse>(apiResponseDoordash);
                                        }
                                    }
                                }

                                // 

                            }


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


                            // PECKY TASK URL 

                            string taskUrl = "https://chaafo.com/driver/api/insertTask?api_key=788a0242c32bd3a6eb47b52bf9fe0f5c&customer_name=Suhas Suryavanshi&delivery_date=2025-03-28&delivery_address=BHA Millenium Tower Sector 62 Noida&task_lat=28.626626&task_long=77.365473&dropoff_contact_name=Suhas Suryavanshi&dropoff_contact_number=1234567890&dropoff_address=BHA Millenium Tower Sector 62 Noida&dropoff_lat=12.8765&dropoff_lng=65.9876&email_address=suhas.suryavanshi@bumppy.com";

                            new UtilFunction().PostMethod(taskUrl, "", "");

                            // var apiResponse2 = utilFunction2.sendMessage(requestUrl2, sendGridToken2, payload2);

                            // CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse2);

                        }
                        else if (buttonReply.id == "delivery-picked-button")
                        {
                            var saveMessage = await _WhatsappServices.updateOrderTrackId("", message.context.id, "dispatched");

                            if (saveMessage.Count() > 0 && saveMessage.First().Extra.Contains("|"))
                            {
                                var paramArr = saveMessage.First().Extra.Split("|");

                                var requestUrl = "https://graph.facebook.com/v17.0/" + spCredentialsObj1.phone_no_id + "/messages";
                                var sendGridToken = spCredentialsObj1.token;
                                var utilFunction = new WhatsappUtils();
                                var mobile = paramArr[0];
                                var messageShoot = paramArr[1];
                                var payload = utilFunction.createTemplatePayLoads("message_shoot", new string[] { mobile, messageShoot });
                                var apiResponse = utilFunction.sendMessage(requestUrl, sendGridToken, payload);
                            }
                        }
                        else if (buttonReply.id == "delivery-delivered-button")
                        {
                            var saveMessage = await _WhatsappServices.updateOrderTrackId("", message.context.id, "delivered");

                            if (saveMessage.Count() > 0 && saveMessage.First().Extra.Contains("|"))
                            {
                                var paramArr = saveMessage.First().Extra.Split("|");

                                var requestUrl = "https://graph.facebook.com/v17.0/" + spCredentialsObj1.phone_no_id + "/messages";
                                var sendGridToken = spCredentialsObj1.token;
                                var utilFunction = new WhatsappUtils();
                                var mobile = paramArr[0];
                                var messageShoot = paramArr[1];
                                var payload = utilFunction.createTemplatePayLoads("message_shoot", new string[] { mobile, messageShoot });
                                var apiResponse = utilFunction.sendMessage(requestUrl, sendGridToken, payload);
                            }
                        }
                        else if (buttonReply.id == "delivery-not-delivered-button")
                        {
                            var saveMessage = await _WhatsappServices.updateOrderTrackId("", message.context.id, "not-delivered");

                            if (saveMessage.Count() > 0 && saveMessage.First().Extra.Contains("|"))
                            {
                                var paramArr = saveMessage.First().Extra.Split("|");

                                var requestUrl = "https://graph.facebook.com/v17.0/" + spCredentialsObj1.phone_no_id + "/messages";
                                var sendGridToken = spCredentialsObj1.token;
                                var utilFunction = new WhatsappUtils();
                                var mobile = paramArr[0];
                                var messageShoot = paramArr[1];
                                var payload = utilFunction.createTemplatePayLoads("message_shoot", new string[] { mobile, messageShoot });
                                var apiResponse = utilFunction.sendMessage(requestUrl, sendGridToken, payload);
                            }
                        }
                        else if (buttonReply.id == "dining-selection")
                        {
                            var saveMessage = await _WhatsappServices.updateOrderType(message.context.id, "dining");



                            if (saveMessage.Count() > 0 && saveMessage.First().Id == "Y")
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

                            */

                            // CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse2);


                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WHATSAPP WEBHOOK DINING SAVE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(saveMessage));

                        }
                        else if (buttonReply.id == "takeway-selection")
                        {
                            var custNameWithoutEmojis = WhatsappUtils.RemoveEmojis(custName);

                            custMobile = custMobile.Replace("+", "");
                            custMobile = custMobile.Replace(" ", "");
                            // var saveMessage = await _WhatsappServices.updateOrderType(message.context.id, "home_delivery", custNameWithoutEmojis, "", "");
                            var saveMessage2 = await _WhatsappServices.updateOrderType(message.context.id, "takeway", custNameWithoutEmojis, "", "");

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
                        else if (buttonReply.id == "home-delivery-selection")
                        {
                            var custNameWithoutEmojis = WhatsappUtils.RemoveEmojis(custName);

                            custMobile = custMobile.Replace("+", "");
                            custMobile = custMobile.Replace(" ", "");
                            var saveMessage = await _WhatsappServices.updateOrderType(message.context.id, "home_delivery", custNameWithoutEmojis, "", "");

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

                                await _WhatsappServices.insertWhatsappConversationV3(phoneNumberId, custMobile, addressMessage, messageId3, "1", "text", "");
                                await _WhatsappServices.insertWhatsappConversationV3(phoneNumberId, custMobile, "Yes", "", "1", "button", "");
                                await _WhatsappServices.insertWhatsappConversationV3(phoneNumberId, custMobile, "Change", "", "1", "button", "");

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
                        else if (buttonReply.id == "order-again")
                        {
                            // Use string interpolation to replace placeholders
                            var requestUrl = "https://graph.facebook.com/v17.0/" + spCredentialsObj1.phone_no_id + "/messages";
                            var sendGridToken = spCredentialsObj1.token;
                            var utilFunction = new WhatsappUtils();
                            var saveMessage = await _WhatsappServices.updateOrderType(phoneNumberId, "order_url");
                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WHATSAPP WEBHOOK " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(saveMessage));

                            if (saveMessage.Count() > 0)
                            {
                                var saveMessage1 = saveMessage.First();
                                var paramArr = saveMessage1.Extra.Split("|");

                                var orderLink = paramArr[0];
                                var businessName = paramArr[1];

                                // string waMessage = string.Format("Hello {0}, 👋 \n Thank you for choosing {1}! 🍽️ We’re delighted to serve you delicious meals. \nYou can place your order by replying to this message or visiting our menu: [menu link].\nLet us know if you have any special requests. Enjoy your meal! 😃🍕🥗🍛 \nLooking forward to serving you! \n{1} Team", custName, businessName);
                                string waMessage = "Here's our menu! Feel free to browse and select the items you'd like to add. 😊";
                                // New Order Flow

                                var orderGenerate = await _WhatsappServices.getDinningOrderNumber(phoneNumberId, custMobile);
                                if (orderGenerate.Count() > 0)
                                {
                                    var orderGenerate1 = orderGenerate.First().Extra;
                                    var link = orderLink + "?mobile=" + custMobile + "&userid=" + spCredentialsObj1.userid + "&orderid=" + orderGenerate1 + "&restaurantNumber=" + spCredentialsObj1.phone_no;
                                    var apiRequest = new SendPaymentLinkAPIRequest
                                    {
                                        messaging_product = "whatsapp",
                                        recipient_type = "individual",
                                        to = custMobile,
                                        type = "interactive",
                                        interactive = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIInteractive
                                        {
                                            type = "cta_url",
                                            body = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIBody
                                            {
                                                text = waMessage
                                            },
                                            action = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIAction
                                            {
                                                name = "cta_url",
                                                parameters = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIParameters
                                                {
                                                    display_text = "Add Items",
                                                    url = link
                                                }
                                            }
                                        }
                                    };

                                    var payload = JsonConvert.SerializeObject(apiRequest);
                                    var whatsappUtilFunction = new WhatsappUtils();
                                    var messageResponse = whatsappUtilFunction.sendMessage(requestUrl, sendGridToken, payload);
                                    await _WhatsappServices.orderMessagesCountV1(spCredentialsObj1.phone_no_id, custMobile);
                                }

                            }
                        }
                        else if (buttonReply.id == "process-billing")
                        {
                            var requestUrl2 = "https://graph.facebook.com/v17.0/" + spCredentialsObj1.phone_no_id + "/messages";
                            var sendGridToken2 = spCredentialsObj1.token;

                            var saveMessage = await _WhatsappServices.updateOrderType(custMobile, "process_billing");

                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(saveMessage));

                            if (saveMessage.Count() > 0)
                            {
                                var saveMessage1 = saveMessage.First();
                                var paramArr = saveMessage1.Extra.Split("|");

                                var address = paramArr[0];
                                var orderId = paramArr[1];
                                var custMobile1 = paramArr[2];
                                var custName1 = paramArr[3];
                                var userid = paramArr[4];


                                var utilFunction = new WhatsappUtils();
                                var payload = utilFunction.createTemplatePayLoads("payment_mode_selection_options", new string[] { custMobile, "upi,card", custName1 }); ;

                                var apiResponse = utilFunction.sendMessage(requestUrl2, sendGridToken2, payload);
                                await _WhatsappServices.orderMessagesCountV1(spCredentialsObj1.phone_no_id, custMobile);
                                var responseObj = JsonConvert.DeserializeObject<ExecuteTemplateApiResponse>(apiResponse);

                                await _WhatsappServices.insertWhatsappConversationV3(spCredentialsObj1.phone_no_id, custMobile, "Thank you for choosing our services! Please let us know your preferred payment mode to proceed with your order.", "", "1", "text", "");
                                var orderTypesArr = new List<string> { "UPI", "CARD" };

                                foreach (var option in orderTypesArr)
                                {
                                    await _WhatsappServices.insertWhatsappConversationV3(spCredentialsObj1.phone_no_id, custMobile, option, "", "1", "button", "");

                                }
                            }
                        }
                        else if (buttonReply.id == "upi-payment-mode-selection" || buttonReply.id == "card-payment-mode-selection")
                        {
                            var requestUrl2 = "https://graph.facebook.com/v17.0/" + spCredentialsObj1.phone_no_id + "/messages";
                            var sendGridToken2 = spCredentialsObj1.token;

                            var saveMessage = await _WhatsappServices.updateOrderType(custMobile, "last_order");

                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(saveMessage));

                            if (saveMessage.Count() > 0)
                            {
                                var saveMessage1 = saveMessage.First();
                                var paramArr = saveMessage1.Extra.Split("|");

                                var address = paramArr[0];
                                var orderId = paramArr[1];
                                var custMobile1 = paramArr[2];
                                var custName1 = paramArr[3];
                                var userid = paramArr[4];


                                var utilFunction = new WhatsappUtils();

                                GeneratePaymentIntentRequest payment = new GeneratePaymentIntentRequest
                                {
                                    custMobile = custMobile1,
                                    orderId = orderId,
                                    custName = custName1,
                                    userid = spCredentialsObj1.userid
                                };
                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK PAYMENT LINK REQUEST " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(payment));

                                UtilFunction utilFunction3 = new UtilFunction();
                                string paymentApiResponse = utilFunction3.PostMethod2(applicationBaseUrl + "/api/Order/generatePaymentIntent", "YW5sb29rQGdtYWlsLmNvbTpBbmxvb2tAMTIzNDU=", JsonConvert.SerializeObject(payment));

                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK PAYMENT LINK RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(paymentApiResponse));


                            }

                            //  https://graph.facebook.com/v17.0/114303904624110/messages


                            var apiRequest22 = new SendInstantMessageAPIRequest
                            {
                                messaging_product = "whatsapp",
                                recipient_type = "individual",
                                text = new SendInstantMessageAPIRequest.SendInstantMessageAPIText
                                {
                                    body = "Thanks for your order! \nWe've received it and it's being prepared with care. \nYour delicious meal will be on its way to you soon. Enjoy!",
                                    preview_url = true,
                                },
                                to = custMobile,
                                type = "text"
                            };

                            var payload2 = JsonConvert.SerializeObject(apiRequest22);
                            var utilFunction2 = new WhatsappUtils();
                            // var apiResponse2 = utilFunction2.sendMessage(requestUrl2, sendGridToken2, payload2);

                            // CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse2);

                        }
                        else if (buttonReply.id == "cash-payment-mode-selection")
                        {
                            var requestUrl2 = "https://graph.facebook.com/v17.0/" + spCredentialsObj1.phone_no_id + "/messages";
                            var sendGridToken2 = spCredentialsObj1.token;

                            var saveMessage = await _WhatsappServices.updateOrderType(custMobile, "last_order");

                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(saveMessage));

                            if (saveMessage.Count() > 0)
                            {
                                var saveMessage1 = saveMessage.First();
                                var paramArr = saveMessage1.Extra.Split("|");

                                var address = paramArr[0];
                                var orderId = paramArr[1];
                                var custMobile1 = paramArr[2];
                                var custName1 = paramArr[3];
                                var userid = paramArr[4];
                                var flowToken = paramArr[5];
                                var flowId = paramArr[6];
                                var flowCta = paramArr[7];
                                var flowAction = paramArr[8];
                                var screen = paramArr[9];
                                var subtotal = paramArr[10];
                                var deliveryFee = paramArr[11];
                                var otherFee = paramArr[12];
                                var taxes = paramArr[13];
                                var total = paramArr[14];
                                var flowVersion = paramArr[15];

                                // decimal subtotal = Convert.ToDecimal(orderAmount);
                                // decimal deliveryFee = 19.00M;
                                // decimal taxes = 0.0M;
                                decimal otherFees = 0.0M;
                                decimal discount = 0.0M;
                                // decimal total = subtotal + Convert.ToDecimal(deliveryFee) + taxes + otherFees - Convert.ToDecimal(discount);

                                string orderSummary = $"🧾 **Order Summary**:\n" +
                                                      $"- 🛒 Subtotal: Rs.{subtotal:F2}\n" +
                                                      $"- 💰 Discount: Rs.{discount:F2}\n" +
                                                      $"- 🚚 Delivery Fee: Rs.{deliveryFee:F2}\n" +
                                                      $"- 💰 Taxes: Rs.{taxes:F2}\n" +
                                                      // $"- 🏷️ Other Fees: Rs.{otherFees:F2}\n" +
                                                      "----------------------\n" +
                                                      $"**💵 Total: Rs.{total:F2}**";


                                var utilFunction = new WhatsappUtils();

                                string message2 = string.Format("Thank you for your order, {0}! Please pay by cash at the counter when you arrive. If you have any questions, feel free to ask. We look forward to serving you!", custName1);
                                var apiRequest22 = new SendInstantMessageAPIRequest
                                {
                                    messaging_product = "whatsapp",
                                    recipient_type = "individual",
                                    text = new SendInstantMessageAPIRequest.SendInstantMessageAPIText
                                    {
                                        body = message2,
                                        preview_url = true,
                                    },
                                    to = custMobile,
                                    type = "text"
                                };

                                var apiRequest222 = new SendInstantMessageAPIRequest
                                {
                                    messaging_product = "whatsapp",
                                    recipient_type = "individual",
                                    text = new SendInstantMessageAPIRequest.SendInstantMessageAPIText
                                    {
                                        body = orderSummary,
                                        preview_url = true,
                                    },
                                    to = custMobile,
                                    type = "text"
                                };

                                var payload2 = JsonConvert.SerializeObject(apiRequest22);
                                var payload22 = JsonConvert.SerializeObject(apiRequest222);
                                var utilFunction2 = new WhatsappUtils();
                                var apiResponse2 = utilFunction2.sendMessage(requestUrl2, sendGridToken2, payload2);

                                var apiResponse22 = utilFunction2.sendMessage(requestUrl2, sendGridToken2, payload22);
                                await _WhatsappServices.orderMessagesCountV1(spCredentialsObj1.phone_no_id, custMobile);
                                await _WhatsappServices.orderMessagesCountV1(spCredentialsObj1.phone_no_id, custMobile);


                                // CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse2);

                            }
                        }
                        else if (buttonReply.id == "new-order")
                        {
                            var requestUrl = "https://graph.facebook.com/v17.0/" + spCredentialsObj1.phone_no_id + "/messages";
                            var sendGridToken = spCredentialsObj1.token;

                            var apiRequest = new WhatsappHiReplyAPIRequest
                            {
                                messaging_product = "whatsapp",
                                recipient_type = "individual",

                                interactive = new WhatsappHiReplyAPIRequest.Interactive
                                {
                                    type = "catalog_message",
                                    body = new WhatsappHiReplyAPIRequest.Body
                                    {
                                        text = "Excellent choice! Our menu catalogue is on its way. Please hold on for a moment. You can also explore it in the profile section if you prefer."
                                    },
                                    action = new WhatsappHiReplyAPIRequest.Action
                                    {
                                        name = "catalog_message"
                                    },
                                    footer = new WhatsappHiReplyAPIRequest.Footer
                                    {
                                        text = "Best grocery deals on WhatsApp!"
                                    }
                                },
                                to = custMobile,
                                type = "interactive"
                            };
                            var utilFunction = new WhatsappUtils();
                            var payload = JsonConvert.SerializeObject(apiRequest);
                            var apiResponse = utilFunction.sendMessage(requestUrl, sendGridToken, payload);
                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse);


                        }
                        else if (buttonReply.id == "last-order")
                        {
                            var requestUrl2 = "https://graph.facebook.com/v17.0/" + spCredentialsObj1.phone_no_id + "/messages";
                            var sendGridToken2 = spCredentialsObj1.token;

                            var saveMessage = await _WhatsappServices.updateOrderType(custMobile, "last_order");

                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(saveMessage));

                            if (saveMessage.Count() > 0)
                            {
                                var saveMessage1 = saveMessage.First();
                                var paramArr = saveMessage1.Extra.Split("|");

                                var address = paramArr[0];
                                var orderId = paramArr[1];
                                var custMobile1 = paramArr[2];
                                var custName1 = paramArr[3];
                                var userid = paramArr[4];
                                var flowToken = paramArr[5];
                                var flowId = paramArr[6];
                                var flowCta = paramArr[7];
                                var flowAction = paramArr[8];
                                var screen = paramArr[9];
                                var subtotal = paramArr[10];
                                var deliveryFee = paramArr[11];
                                var otherFee = paramArr[12];
                                var taxes = paramArr[13];
                                var total = paramArr[14];
                                var flowVersion = paramArr[15];
                                decimal otherFees = 0.0M;
                                decimal discount = 0.0M;

                                string orderSummary = $"🧾 **Order Summary**:\n" +
                                                      $"- 🛒 Subtotal: Rs.{subtotal:F2}\n" +
                                                      $"- 💰 Discount: Rs.{discount:F2}\n" +
                                                      $"- 🚚 Delivery Fee: Rs.{deliveryFee:F2}\n" +
                                                      $"- 💰 Taxes: Rs.{taxes:F2}\n" +
                                                      // $"- 🏷️ Other Fees: Rs.{otherFees:F2}\n" +
                                                      "----------------------\n" +
                                                      $"**💵 Total: Rs.{total:F2}**";


                                var utilFunction = new WhatsappUtils();

                                var apiRequest222 = new SendInstantMessageAPIRequest
                                {
                                    messaging_product = "whatsapp",
                                    recipient_type = "individual",
                                    text = new SendInstantMessageAPIRequest.SendInstantMessageAPIText
                                    {
                                        body = orderSummary,
                                        preview_url = true,
                                    },
                                    to = custMobile,
                                    type = "text"
                                };
                                var payload22 = JsonConvert.SerializeObject(apiRequest222);
                                var utilFunction2 = new WhatsappUtils();
                                var apiResponse22 = utilFunction2.sendMessage(requestUrl2, sendGridToken2, payload22);

                                // CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse2);

                            }
                            else
                            {
                                var utilFunction = new WhatsappUtils();

                                var apiRequest222 = new SendInstantMessageAPIRequest
                                {
                                    messaging_product = "whatsapp",
                                    recipient_type = "individual",
                                    text = new SendInstantMessageAPIRequest.SendInstantMessageAPIText
                                    {
                                        body = "No Order Found",
                                        preview_url = true,
                                    },
                                    to = custMobile,
                                    type = "text"
                                };
                                var payload22 = JsonConvert.SerializeObject(apiRequest222);
                                var utilFunction2 = new WhatsappUtils();
                                var apiResponse22 = utilFunction2.sendMessage(requestUrl2, sendGridToken2, payload22);
                            }

                        }
                        else if (buttonReply.id == "new-appointment")
                        {
                            var requestUrl = "https://graph.facebook.com/v17.0/" + spCredentialsObj1.phone_no_id + "/messages";
                            var sendGridToken = spCredentialsObj1.token;

                            var apiRequest = new WhatsappHiReplyAPIRequest
                            {
                                messaging_product = "whatsapp",
                                recipient_type = "individual",

                                interactive = new WhatsappHiReplyAPIRequest.Interactive
                                {
                                    type = "catalog_message",
                                    body = new WhatsappHiReplyAPIRequest.Body
                                    {
                                        text = "Discover the secrets of your stars and unlock the path to success, love, and happiness. Explore our exclusive astrology services below:"
                                    },
                                    action = new WhatsappHiReplyAPIRequest.Action
                                    {
                                        name = "catalog_message"
                                    },
                                    /*
                                    footer = new WhatsappHiReplyAPIRequest.Footer
                                    {
                                        text = "Best grocery deals on WhatsApp!"
                                    }
                                    */
                                },
                                to = custMobile,
                                type = "interactive"
                            };
                            var utilFunction = new WhatsappUtils();
                            var payload = JsonConvert.SerializeObject(apiRequest);
                            var apiResponse = utilFunction.sendMessage(requestUrl, sendGridToken, payload);
                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse);


                        }
                        else if (buttonReply.id == "last-appointment")
                        {
                            var requestUrl2 = "https://graph.facebook.com/v17.0/" + spCredentialsObj1.phone_no_id + "/messages";
                            var sendGridToken2 = spCredentialsObj1.token;

                            var utilFunction = new WhatsappUtils();

                            var messageText2 = string.Format("Hello {0},\n\nWe couldn't find any appointment associated with your request. If you'd like to book a new appointment or need further assistance, please let us know.\n\n Thank you!", custName);


                            var apiRequest222 = new SendInstantMessageAPIRequest
                            {
                                messaging_product = "whatsapp",
                                recipient_type = "individual",
                                text = new SendInstantMessageAPIRequest.SendInstantMessageAPIText
                                {
                                    body = messageText2,
                                    preview_url = true,
                                },
                                to = custMobile,
                                type = "text"
                            };
                            var payload22 = JsonConvert.SerializeObject(apiRequest222);
                            var utilFunction2 = new WhatsappUtils();
                            var apiResponse22 = utilFunction2.sendMessage(requestUrl2, sendGridToken2, payload22);

                        }

                        var recipient_id = message.from;
                        var status = "responded";
                        var messageId = message.context.id;
                        var updateSpRes = await _WhatsappServices.updateWhatsappLogs(businessId, recipient_id, status, messageId, JsonConvert.SerializeObject(message.interactive.button_reply), "", "");

                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WHATSAPP WEBHOOK " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(updateSpRes));



                    }
                    else if (changesValue.messages[0].type == "interactive" && changesValue.messages[0].interactive.type == "list_reply")
                    {
                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(changesValue.messages[0]));


                        var contact = changesValue.contacts[0];
                        var custMobile = contact.wa_id;
                        var custName = contact.profile.name;

                        var message = changesValue.messages[0];
                        var buttonReply = message.interactive.list_reply.title;

                        var saveMessage = await _WhatsappServices.updateOrderTrackIdResponse(message.context.id, "customize_order", buttonReply);

                        var recipient_id = message.from;
                        var status = "responded";
                        var messageId = message.context.id;
                        var updateSpRes = await _WhatsappServices.updateWhatsappLogs(businessId, recipient_id, status, messageId, JsonConvert.SerializeObject(message.interactive.list_reply), "", "");

                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WHATSAPP WEBHOOK " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(updateSpRes));


                    }
                    else if (changesValue.messages[0].type == "button")
                    {

                        var contact = changesValue.contacts[0];
                        var custMobile = contact.wa_id;
                        var custName = contact.profile.name;

                        var message = changesValue.messages[0];
                        var recipient_id = message.from;
                        var status = "responded";
                        var messageId = message.context.id;
                        var updateSpRes = await _WhatsappServices.updateWhatsappLogs(businessId, recipient_id, status, messageId, message.button.text, "", "");

                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WHATSAPP WEBHOOK " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(updateSpRes));

                    }
                }
                else if (changesValue.statuses != null && changesValue.statuses.Count() > 0)
                {
                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WHATSAPP WEBHOOK " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(changesValue.statuses));

                    var messageStatus = changesValue.statuses[0];
                    string errorMessage = "", messageType = "", errorCode = "";
                    if (messageStatus.errors != null && messageStatus.errors.Count() > 0)
                    {
                        errorMessage = messageStatus.errors[0].error_data.details;
                        errorCode = Convert.ToString(messageStatus.errors[0].code);
                    }

                    if (messageStatus.conversation != null && messageStatus.conversation.origin != null)
                    {
                        messageType = messageStatus.conversation.origin.type;
                    }
                    var updateSpRes = await _WhatsappServices.updateWhatsappLogs(businessId, messageStatus.recipient_id, messageStatus.status, messageStatus.id, errorMessage, messageType, errorCode);

                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WHATSAPP WEBHOOK " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(updateSpRes));

                }
                return Ok(response);
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " EXCEPTION WHATSAPP WEBHOOK " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                response.ResponseMessage = ex.Message;
                return Ok(response);
            }
            return Ok(response);
        }


        [HttpPost]
        [Route("v4/whatsappWebhook")]
        public async Task<IActionResult> whatsappWebhookV4(WhatsappWebhookRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Templates Not Found", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
            try
            {
                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var userName = User.Identity?.Name;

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

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WHATSAPP WEBHOOK " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));

                var changesValue = req.entry[0].changes[0].value;
                var businessId = req.entry[0].id;
                var phoneNumberId = changesValue.metadata.phone_number_id;
                var spCredentialsObj = await _WhatsappServices.getWhatsappCredentials2(phoneNumberId);

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WHATSAPP WEBHOOK " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(spCredentialsObj));


                var spCredentialsObj1 = spCredentialsObj.First();

                if (changesValue.messages != null && changesValue.messages.Count() > 0)
                {
                    if (changesValue.messages[0].type == "text")
                    {

                        var messageText = changesValue.messages[0].text.body;
                        var contact = changesValue.contacts[0];
                        var custMobile = contact.wa_id;
                        var custName = contact.profile.name;

                        var spCheckObj = await _WhatsappServices.checkForBlockedUser(phoneNumberId, custMobile);

                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WHATSAPP WEBHOOK CHECK USER " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(spCheckObj));


                        if (spCheckObj.Count() > 0 && spCheckObj.First().Id == "Y")
                        {
                            if (messageText.ToLower().StartsWith("hi"))
                            {

                                var spTemplateMessageObj = await _WhatsappServices.getTemplateFromLibrary(spCredentialsObj1.userid, "hi_greeting");
                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WHATSAPP WEBHOOK " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(spTemplateMessageObj));

                                var utilFunction = new WhatsappUtils();

                                if (spTemplateMessageObj.Count() > 0)
                                {
                                    var templateList = spTemplateMessageObj.ToList();
                                    foreach (var spTemplateMessageObj1 in templateList)
                                    {
                                        // var spTemplateMessageObj1 = spTemplateMessageObj.First();
                                        //  https://graph.facebook.com/v17.0/114303904624110/messages
                                        var requestUrl = "https://graph.facebook.com/v17.0/" + spCredentialsObj1.phone_no_id + "/messages";
                                        var sendGridToken = spCredentialsObj1.token;

                                        var message = "Hello {0},\nWelcome to {1}! 🍽️ \nThank you for choosing us! \nPlease select an option below";

                                        if (spTemplateMessageObj1.template_type == "catalogue")
                                        {

                                            var apiRequest = new WhatsappHiReplyAPIRequest
                                            {
                                                messaging_product = "whatsapp",
                                                recipient_type = "individual",

                                                interactive = new WhatsappHiReplyAPIRequest.Interactive
                                                {
                                                    type = "catalog_message",
                                                    body = new WhatsappHiReplyAPIRequest.Body
                                                    {
                                                        text = spTemplateMessageObj1.message
                                                    },
                                                    action = new WhatsappHiReplyAPIRequest.Action
                                                    {
                                                        name = "catalog_message"
                                                    },
                                                    footer = new WhatsappHiReplyAPIRequest.Footer
                                                    {
                                                        text = "Best grocery deals on WhatsApp!"
                                                    }
                                                },
                                                to = custMobile,
                                                type = "interactive"
                                            };

                                            var payload = JsonConvert.SerializeObject(apiRequest);
                                            var apiResponse = utilFunction.sendMessage(requestUrl, sendGridToken, payload);
                                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse);
                                        }
                                        else if (spTemplateMessageObj1.template_type == "text")
                                        {
                                            var apiRequest2 = new SendInstantMessageAPIRequest
                                            {
                                                messaging_product = "whatsapp",
                                                recipient_type = "individual",
                                                text = new SendInstantMessageAPIRequest.SendInstantMessageAPIText
                                                {
                                                    body = spTemplateMessageObj1.message,
                                                    preview_url = true,
                                                },
                                                to = custMobile,
                                                type = "text"
                                            };

                                            var payload2 = JsonConvert.SerializeObject(apiRequest2);

                                            var apiResponse2 = utilFunction.sendMessage(requestUrl, sendGridToken, payload2);

                                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY 2" + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse2);

                                        }
                                        else if (spTemplateMessageObj1.template_type == "flow")
                                        {

                                        }
                                    }

                                }

                            }
                            else if (messageText.ToLower().Contains("table no."))
                            {
                                string message = messageText;
                                string pattern = @"Table No\. (\d+)";

                                // Use Regex to find the table number
                                Match match = Regex.Match(message, pattern);
                                if (match.Success)
                                {
                                    string tableNumber = match.Groups[1].Value;

                                    var spTableReservationObj3 = await _WhatsappServices.reserveOrderTable(spCredentialsObj1.userid, custMobile, tableNumber);

                                    if (spTableReservationObj3.Count() > 0)
                                    {
                                        var spTableReservationObj31 = spTableReservationObj3.First();



                                        if (spTableReservationObj31.Id == "Y")
                                        {
                                            var paramArr = spTableReservationObj31.Extra.Split("|");

                                            // Define your variables
                                            string reservationDate = paramArr[1];
                                            string reservationTime = paramArr[2];
                                            string numberOfGuests = "NA";
                                            string restaurantContactNumber = paramArr[4];
                                            string restaurantName = paramArr[3];

                                            // Use string interpolation to replace placeholders
                                            var requestUrl = "https://graph.facebook.com/v17.0/" + spCredentialsObj1.phone_no_id + "/messages";
                                            var sendGridToken = spCredentialsObj1.token;
                                            var utilFunction = new WhatsappUtils();
                                            var payload = utilFunction.createTemplatePayLoads("catelog_shoot", new string[] { custMobile, "Hello there! curious to see what we’ve got. Check out our catalog and explore all the amazing options! Tap the link below to start browsing and find your favorites!" });

                                            var apiResponse = utilFunction.sendMessage(requestUrl, sendGridToken, payload);
                                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse);

                                        }

                                    }

                                }
                            }


                        }

                        var spResObj3 = await _WhatsappServices.insertWhatsappConversationV2(phoneNumberId, custMobile, messageText, "", "2");

                    }
                    else if (changesValue.messages[0].type == "order2")
                    {
                        var order = changesValue.messages[0].order;
                        var contact = changesValue.contacts[0];
                        var custMobile = contact.wa_id;
                        var custName = contact.profile.name;
                        var catalogId = order.catalog_id;
                        var orders = order.product_items;
                        var orderId = changesValue.messages[0].timestamp;
                        phoneNumberId = changesValue.metadata.phone_number_id;

                        foreach (var item in orders)
                        {
                            response.ResponseCode = "00";
                            response.ResponseCode = "Catalog Inserted";
                            await _WhatsappServices.insertCatelogOrder(req.entry[0].id, catalogId, item.product_retailer_id, Convert.ToString(item.quantity), Convert.ToString(item.item_price), item.currency, custMobile, custName, JsonConvert.SerializeObject(req), orderId, phoneNumberId, "");
                        }

                        //  https://graph.facebook.com/v17.0/114303904624110/messages
                        var requestUrl = "https://graph.facebook.com/v17.0/" + spCredentialsObj1.phone_no_id + "/messages";
                        var sendGridToken = spCredentialsObj1.token;

                        var apiRequest = new WhatsappHiReplyAPIRequest
                        {
                            messaging_product = "whatsapp",
                            recipient_type = "individual",
                            interactive = new WhatsappHiReplyAPIRequest.Interactive
                            {
                                type = "location_request_message",
                                body = new WhatsappHiReplyAPIRequest.Body
                                {
                                    text = "Please provide delivery address. You can either manually *enter an address* or *share your current location*."
                                },
                                action = new WhatsappHiReplyAPIRequest.Action
                                {
                                    name = "send_location"
                                }
                            },
                            to = custMobile,
                            type = "interactive"
                        };

                        var payload = JsonConvert.SerializeObject(apiRequest);
                        var utilFunction = new WhatsappUtils();
                        var apiResponse = utilFunction.sendMessage(requestUrl, sendGridToken, payload);


                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse);


                    }
                    else if (changesValue.messages[0].type == "order3")
                    {
                        var order = changesValue.messages[0].order;
                        var contact = changesValue.contacts[0];
                        var custMobile = contact.wa_id;
                        var custName = contact.profile.name;
                        var catalogId = order.catalog_id;
                        var orders = order.product_items;
                        var orderId = changesValue.messages[0].timestamp;
                        phoneNumberId = changesValue.metadata.phone_number_id;
                        var insertObjs = new List<InsertCatelogOrderSPResponse>();
                        foreach (var item in orders)
                        {
                            response.ResponseCode = "00";
                            response.ResponseCode = "Catalog Inserted";
                            var insertObj = await _WhatsappServices.insertCatelogOrder(req.entry[0].id, catalogId, item.product_retailer_id, Convert.ToString(item.quantity), Convert.ToString(item.item_price), item.currency, custMobile, custName, JsonConvert.SerializeObject(req), orderId, phoneNumberId, "");
                            insertObjs.Add(insertObj.First());
                        }

                        if (insertObjs.Count() > 0 && insertObjs.First().Extra != "")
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
                                    type = "button",
                                    body = new RequestAddressMetaBody
                                    {
                                        text = "Are you wanted to continue with the previously used address: " + insertObjs.First().Extra + "?"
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


                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse);

                        }



                    }
                    else if (changesValue.messages[0].type == "order")
                    {
                        var order = changesValue.messages[0].order;
                        var contact = changesValue.contacts[0];
                        var custMobile = contact.wa_id;
                        var custName = contact.profile.name;
                        var catalogId = order.catalog_id;
                        var orders = order.product_items;
                        var orderId = changesValue.messages[0].timestamp;
                        phoneNumberId = changesValue.metadata.phone_number_id;


                        var orderGenerate = await _WhatsappServices.generateOrder(phoneNumberId,custMobile);
                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY ORDER ITEMS " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(orders));

                        if (orderGenerate.Count() > 0)
                        {
                            var orderGenerate1 = orderGenerate.First();
                            var orderId2 = orderGenerate1.Extra;
                            // var trackId = responseObj.messages[0].id;
                            var insertObjs = new List<InsertCatelogOrderSPResponse>();
                            foreach (var item in orders)
                            {
                                response.ResponseCode = "00";
                                response.ResponseCode = "Catalog Inserted";
                                var insertObj = await _WhatsappServices.insertCatelogOrder(req.entry[0].id, catalogId, item.product_retailer_id, Convert.ToString(item.quantity), Convert.ToString(item.item_price), item.currency, custMobile, custName, JsonConvert.SerializeObject(req), orderId2, phoneNumberId, "");
                                insertObjs.Add(insertObj.First());
                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY ORDER SINGLE ITEM " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(item));

                            }
                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY ORDER SINGLE ITEM " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(insertObjs));

                            if (insertObjs.Count() > 0 && insertObjs.First().Extra.Contains("|"))
                            {
                                var spResParams = insertObjs.First().Extra.Split("|");
                                var orderType = spResParams[0];
                                var customerName = spResParams[2];

                                if (orderType == "dinning")
                                {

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

                                    var spTemplateOrderConfigObj = await _WhatsappServices.getTemplateFromLibrary(spCredentialsObj1.userid, "order_config_types");

                                    if (spTemplateOrderConfigObj.Count() > 0)
                                    {

                                        //  https://graph.facebook.com/v17.0/114303904624110/messages
                                        var requestUrl = "https://graph.facebook.com/v17.0/" + spCredentialsObj1.phone_no_id + "/messages";
                                        var sendGridToken = spCredentialsObj1.token;
                                        var reqButtons = new List<RequestAddressButton>();


                                        var spTemplateOrderConfigObj1 = spTemplateOrderConfigObj.First();
                                        var orderTypes = spTemplateOrderConfigObj1.message;

                                        var utilFunction = new WhatsappUtils();
                                        var payload = utilFunction.createTemplatePayLoads("order_type_options", new string[] { custMobile, orderTypes }); ;

                                        var apiResponse = utilFunction.sendMessage(requestUrl, sendGridToken, payload);

                                        var responseObj = JsonConvert.DeserializeObject<ExecuteTemplateApiResponse>(apiResponse);

                                        var trackId = responseObj.messages[0].id;

                                        await _WhatsappServices.attachOrderTrackingId(orderId2, trackId, "order_type");




                                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " META RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(responseObj));

                                    }


                                }
                            }
                        }

                    }
                    else if (changesValue.messages[0].type == "location")
                    {

                        var contact = changesValue.contacts[0];
                        var custMobile = contact.wa_id;
                        var custName = contact.profile.name;
                        var latitude = changesValue.messages[0].location.latitude;
                        var longitude = changesValue.messages[0].location.longitude;

                        var updateOrderAddressSPRes = await _WhatsappServices.updateCatelogOrderLocation(req.entry[0].id, custMobile, latitude, longitude, "1");



                        //  https://graph.facebook.com/v17.0/114303904624110/messages
                        var requestUrl = "https://graph.facebook.com/v17.0/" + spCredentialsObj1.phone_no_id + "/messages";
                        var sendGridToken = spCredentialsObj1.token;

                        var apiRequest2 = new SendInstantMessageAPIRequest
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

                        var payload = JsonConvert.SerializeObject(apiRequest2);
                        var utilFunction = new WhatsappUtils();
                        var apiResponse = utilFunction.sendMessage(requestUrl, sendGridToken, payload);

                        // Customize your order
                        if (updateOrderAddressSPRes.Count() > 0 && updateOrderAddressSPRes.First().Extra.Contains("|"))
                        {
                            var updateAdressParams = updateOrderAddressSPRes.First().Extra.Split("|");
                            var orderId2 = updateAdressParams[1];
                            var message = "Customize you order according to your test";
                            var payload2 = utilFunction.createTemplatePayLoads("customize_your_test", new string[] { custMobile, message });

                            var apiResponse2 = utilFunction.sendMessage(requestUrl, sendGridToken, payload2);

                            var responseObj2 = JsonConvert.DeserializeObject<ExecuteTemplateApiResponse>(apiResponse2);

                            var trackId2 = responseObj2.messages[0].id;

                            await _WhatsappServices.attachOrderTrackingId(orderId2, trackId2, "customize_order");
                        }

                        //

                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse);

                    }
                    else if (changesValue.messages[0].type == "interactive" && changesValue.messages[0].interactive.type == "nfm_reply")
                    {

                        var contact = changesValue.contacts[0];
                        var custMobile = contact.wa_id;
                        var custName = contact.profile.name;


                        if (changesValue.messages[0].interactive.nfm_reply.name == "flow")
                        {
                            var json = changesValue.messages[0].interactive.nfm_reply.response_json;
                            var nfmReplyData = JsonConvert.DeserializeObject<Dictionary<string, dynamic>>(json);
                            // Accessing values
                            var flowToken2 = nfmReplyData["flow_token"];

                            if (flowToken2 == "provide_address")
                            {
                                var address2 = nfmReplyData["address"];
                                var landmark = nfmReplyData["landmark"];
                                var city = nfmReplyData["city"];
                                var pincode = nfmReplyData["pincode"];
                                var formattedAddress = "";
                                if (address2 != null)
                                {
                                    formattedAddress += address2 + " , ";
                                }
                                if (landmark != null)
                                {
                                    formattedAddress += landmark + " ,  ";
                                }

                                if (city != null)
                                {
                                    formattedAddress += city + " ";
                                }
                                if (pincode != null)
                                {
                                    formattedAddress += pincode + " ";
                                }

                                var saveMessage2 = await _WhatsappServices.updateOrderTrackIdResponse(custMobile, "insert_address", formattedAddress);



                                var saveMessage = await _WhatsappServices.updateOrderType(custMobile, "last_order");

                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(saveMessage));

                                if (saveMessage.Count() > 0)
                                {
                                    var saveMessage1 = saveMessage.First();
                                    var paramArr = saveMessage1.Extra.Split("|");

                                    var address = paramArr[0];
                                    var orderId = paramArr[1];
                                    decimal deliveryFee = 0;
                                    if (custMobile.StartsWith("1") || custMobile.Contains("9168805979"))
                                    {
                                        var spOrderObj = await _WhatsappServices.getOrderDetailsForDoordash(orderId);

                                        if (spOrderObj.Count() > 0)
                                        {
                                            var spOrderObj1 = spOrderObj.First();

                                            if (spOrderObj1.Id == "Y")
                                            {
                                                var resParam = spOrderObj1.Extra.Split("|");
                                                var external_delivery_id = resParam[0];
                                                var pickup_address = resParam[1];
                                                var pickup_business_name = resParam[2];
                                                var pickup_phone_number = resParam[3];
                                                var pickup_external_business_id = resParam[4];
                                                var pickup_external_store_id = resParam[5];
                                                var dropoff_address = resParam[6];

                                                string requestUrlDoordash = "https://openapi.doordash.com/drive/v2/quotes";
                                                var apiResponseDoordash = new DoordashUtil().fetchQuote(requestUrlDoordash, external_delivery_id, pickup_address, pickup_business_name, pickup_phone_number, pickup_external_business_id, pickup_external_store_id, dropoff_address);
                                                var apiResponseDecoded = JsonConvert.DeserializeObject<Objects.Response.Doordash.CreateQuoteResponse>(apiResponseDoordash);

                                                deliveryFee = Convert.ToDecimal(apiResponseDecoded.order_value) / 100;

                                                await _WhatsappServices.updateOrderTrackIdResponse(custMobile, "delivery_fee_update", Convert.ToString(apiResponseDecoded.order_value));

                                            }
                                        }
                                    }


                                    var custMobile1 = paramArr[2];
                                    var custName1 = paramArr[3];
                                    var userid = paramArr[4];
                                    var flowToken = paramArr[5];
                                    var flowId = paramArr[6];
                                    var flowCta = paramArr[7];
                                    var flowAction = paramArr[8];
                                    var screen = paramArr[9];
                                    var subtotal = Convert.ToString("Subtotal          : " + paramArr[10]);
                                    var deliveryFee2 = Convert.ToString("Delivery Fee      : " + deliveryFee);
                                    var otherFee = Convert.ToString("Other Fee         : " + paramArr[12]);
                                    var taxes = Convert.ToString("Taxes             : " + paramArr[13]);
                                    var total = Convert.ToString("Total             : " + (deliveryFee + Convert.ToDecimal(paramArr[10])));
                                    var flowVersion = paramArr[15];


                                    // FLOW
                                    //  https://graph.facebook.com/v17.0/114303904624110/messages
                                    var flowRequestUrl = "https://graph.facebook.com/v17.0/" + spCredentialsObj1.phone_no_id + "/messages";
                                    var sendGridToken2 = spCredentialsObj1.token;
                                    var utilFunction = new WhatsappUtils();
                                    var payload = utilFunction.createTemplatePayLoads("order_flow_send", new string[] { custMobile, "Confirm Your Order", flowToken, flowId, flowCta, flowAction, screen, subtotal, deliveryFee2, otherFee, taxes, total, flowVersion });



                                    var apiResponse2 = utilFunction.sendMessage(flowRequestUrl, sendGridToken2, payload);

                                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse2);

                                }

                            }
                            else
                            {

                                var kitchenNotes = "";
                                if (nfmReplyData.ContainsKey("question2RadioButtons"))
                                {
                                    var spice = nfmReplyData["question2RadioButtons"];
                                    kitchenNotes += "Spice :" + spice + " ";
                                }
                                if (nfmReplyData.ContainsKey("question3RadioButtons"))
                                {
                                    var sweet = nfmReplyData["question3RadioButtons"];
                                    kitchenNotes += "Sweetness :" + sweet + " ";
                                }

                                var saveMessage = await _WhatsappServices.updateOrderTrackIdResponse(custMobile, "customize_test", kitchenNotes);

                                var saveMessage2 = await _WhatsappServices.updateOrderType(custMobile, "last_order");

                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK LAST ORDER " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(saveMessage2));


                                if (saveMessage2.Count() > 0)
                                {
                                    var saveMessage1 = saveMessage2.First();
                                    var paramArr = saveMessage1.Extra.Split("|");

                                    var address = paramArr[0];
                                    var orderId = paramArr[1];
                                    var custMobile1 = paramArr[2];
                                    var custName1 = paramArr[3];
                                    var userid = paramArr[4];
                                    var flowToken = paramArr[5];
                                    var flowId = paramArr[6];
                                    var flowCta = paramArr[7];
                                    var flowAction = paramArr[8];
                                    var screen = paramArr[9];
                                    var subtotal = paramArr[10];
                                    var deliveryFee = paramArr[11];
                                    var otherFee = paramArr[12];
                                    var taxes = paramArr[13];
                                    var total = paramArr[14];
                                    var flowVersion = paramArr[15];

                                    GeneratePaymentIntentRequest payment = new GeneratePaymentIntentRequest
                                    {
                                        custMobile = custMobile1,
                                        orderId = orderId,
                                        custName = custName1,
                                        userid = spCredentialsObj1.userid
                                    };
                                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK PAYMENT LINK REQUEST " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(payment));

                                    // UtilFunction utilFunction2 = new UtilFunction();

                                    // Doordash
                                    string paymentApiResponse = new UtilFunction().PostMethod2("https://api.anlook.com/api/Order/generatePaymentIntent", "YW5sb29rQGdtYWlsLmNvbTpBbmxvb2tAMTIzNDU=", JsonConvert.SerializeObject(payment));
                                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK PAYMENT LINK RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(paymentApiResponse));

                                    // 

                                }
                            }

                        }
                        else
                        {
                            var address_json = changesValue.messages[0].interactive.nfm_reply.response_json;
                            var address_body = changesValue.messages[0].interactive.nfm_reply.body;

                            var saveMessage = await _WhatsappServices.updateCatelogOrderLocation(req.entry[0].id, custMobile, address_json, address_body, "2");
                            // CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK PAYMENT LINK REQUEST " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(payment));

                            if (saveMessage.Count() > 0)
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

                                UtilFunction utilFunction2 = new UtilFunction();
                                string paymentApiResponse = utilFunction2.PostMethod2("https://api.anlook.com/api/Order/generatePaymentIntent", "YW5sb29rQGdtYWlsLmNvbTpBbmxvb2tAMTIzNDU=", JsonConvert.SerializeObject(payment));
                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK PAYMENT LINK RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(paymentApiResponse));


                                // Customize your order
                                var utilFunction3 = new WhatsappUtils();
                                var requestUrl2 = "https://graph.facebook.com/v17.0/" + spCredentialsObj1.phone_no_id + "/messages";
                                var sendGridToken2 = spCredentialsObj1.token;
                                var message = "Customize you order according to your test";
                                var payload2 = utilFunction3.createTemplatePayLoads("customize_your_test", new string[] { custMobile, message });

                                var apiResponse2 = utilFunction3.sendMessage(requestUrl2, sendGridToken2, payload2);

                                var responseObj2 = JsonConvert.DeserializeObject<ExecuteTemplateApiResponse>(apiResponse2);

                                var trackId2 = responseObj2.messages[0].id;

                                await _WhatsappServices.attachOrderTrackingId(orderId, trackId2, "customize_order");

                                //


                                // Doordash

                                if (custMobile.StartsWith("1") || custMobile.Contains("9168805979"))
                                {
                                    var spOrderObj = await _WhatsappServices.getOrderDetailsForDoordash(orderId);

                                    if (spOrderObj.Count() > 0)
                                    {
                                        var spOrderObj1 = spOrderObj.First();

                                        if (spOrderObj1.Id == "Y")
                                        {
                                            var resParam = spOrderObj1.Extra.Split("|");
                                            var external_delivery_id = resParam[0];
                                            var pickup_address = resParam[1];
                                            var pickup_business_name = resParam[2];
                                            var pickup_phone_number = resParam[3];
                                            var pickup_external_business_id = resParam[4];
                                            var pickup_external_store_id = resParam[5];
                                            var dropoff_address = resParam[6];

                                            string requestUrlDoordash = "https://openapi.doordash.com/drive/v2/quotes";
                                            var apiResponseDoordash = new DoordashUtil().fetchQuote(requestUrlDoordash, external_delivery_id, pickup_address, pickup_business_name, pickup_phone_number, pickup_external_business_id, pickup_external_store_id, dropoff_address);
                                            var apiResponseDecoded = JsonConvert.DeserializeObject<Objects.Response.Doordash.CreateQuoteResponse>(apiResponseDoordash);
                                        }
                                    }
                                }

                                // 
                            }

                            //  https://graph.facebook.com/v17.0/114303904624110/messages
                            var requestUrl = "https://graph.facebook.com/v17.0/" + spCredentialsObj1.phone_no_id + "/messages";
                            var sendGridToken = spCredentialsObj1.token;

                            var apiRequest2 = new SendInstantMessageAPIRequest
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

                            var payload = JsonConvert.SerializeObject(apiRequest2);
                            var utilFunction = new WhatsappUtils();

                            // var apiResponse = utilFunction.sendMessage(requestUrl, sendGridToken, payload);

                            // CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse);

                        }





                    }
                    else if (changesValue.messages[0].type == "interactive" && changesValue.messages[0].interactive.type == "button_reply")
                    {
                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(changesValue.messages[0]));


                        var contact = changesValue.contacts[0];
                        var custMobile = contact.wa_id;
                        var custName = contact.profile.name;

                        var message = changesValue.messages[0];
                        var buttonReply = message.interactive.button_reply;
                        if (buttonReply.id == "address-change-button_new")
                        {

                            /*
                            //  https://graph.facebook.com/v17.0/114303904624110/messages
                            var requestUrl2 = "https://graph.facebook.com/v17.0/" + spCredentialsObj1.phone_no_id + "/messages";
                            var sendGridToken2 = spCredentialsObj1.token;
                            var utilFunction = new WhatsappUtils();
                            var payload = utilFunction.createTemplatePayLoads("address_form", new string[] { custMobile, "Almost there! Please fill in your delivery address so we can get your order to the right place. Your convenience is our priority! Tap below to add your address", "IN" });


                            var apiResponse2 = utilFunction.sendMessage(requestUrl2, sendGridToken2, payload);


                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse2);
                            */


                            var saveMessage = await _WhatsappServices.updateOrderType(custMobile, "address_flow");

                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(saveMessage));

                            if (saveMessage.Count() > 0)
                            {
                                var saveMessage1 = saveMessage.First();
                                var paramArr = saveMessage1.Extra.Split("|");

                                var address = paramArr[0];
                                var orderId = paramArr[1];
                                var custMobile1 = paramArr[2];
                                var custName1 = paramArr[3];
                                var userid = paramArr[4];
                                var flowToken = paramArr[5];
                                var flowId = paramArr[6];
                                var flowCta = paramArr[7];
                                var flowAction = paramArr[8];
                                var screen = paramArr[9];
                                var flowVersion = paramArr[10];

                                // FLOW
                                //  https://graph.facebook.com/v17.0/114303904624110/messages
                                var flowRequestUrl = "https://graph.facebook.com/v17.0/" + spCredentialsObj1.phone_no_id + "/messages";
                                var sendGridToken2 = spCredentialsObj1.token;
                                var utilFunction = new WhatsappUtils();
                                var payload = utilFunction.createTemplatePayLoads("address_flow_send", new string[] { custMobile, "Please provide delivery address", flowToken, flowId, flowCta, flowAction, screen, flowVersion });



                                var apiResponse2 = utilFunction.sendMessage(flowRequestUrl, sendGridToken2, payload);

                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse2);


                                // 


                            }




                        }
                        else if (buttonReply.id == "address-confirm-button_new")
                        {

                            var saveMessage = await _WhatsappServices.updateOrderType(custMobile, "last_order");

                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(saveMessage));

                            if (saveMessage.Count() > 0)
                            {
                                var saveMessage1 = saveMessage.First();
                                var paramArr = saveMessage1.Extra.Split("|");

                                var address = paramArr[0];
                                var orderId = paramArr[1];

                                decimal deliveryFee = 0;
                                if (custMobile.StartsWith("1") || custMobile.Contains("9168805979"))
                                {
                                    var spOrderObj = await _WhatsappServices.getOrderDetailsForDoordash(orderId);

                                    if (spOrderObj.Count() > 0)
                                    {
                                        var spOrderObj1 = spOrderObj.First();

                                        if (spOrderObj1.Id == "Y")
                                        {
                                            var resParam = spOrderObj1.Extra.Split("|");
                                            var external_delivery_id = resParam[0];
                                            var pickup_address = resParam[1];
                                            var pickup_business_name = resParam[2];
                                            var pickup_phone_number = resParam[3];
                                            var pickup_external_business_id = resParam[4];
                                            var pickup_external_store_id = resParam[5];
                                            var dropoff_address = resParam[6];

                                            string requestUrlDoordash = "https://openapi.doordash.com/drive/v2/quotes";
                                            var apiResponseDoordash = new DoordashUtil().fetchQuote(requestUrlDoordash, external_delivery_id, pickup_address, pickup_business_name, pickup_phone_number, pickup_external_business_id, pickup_external_store_id, dropoff_address);
                                            var apiResponseDecoded = JsonConvert.DeserializeObject<Objects.Response.Doordash.CreateQuoteResponse>(apiResponseDoordash);

                                            deliveryFee = Convert.ToDecimal(apiResponseDecoded.order_value) / 100;

                                            await _WhatsappServices.updateOrderTrackIdResponse(custMobile, "delivery_fee_update", Convert.ToString(apiResponseDecoded.order_value));

                                        }
                                    }
                                }
                                var custMobile1 = paramArr[2];
                                var custName1 = paramArr[3];
                                var userid = paramArr[4];
                                var flowToken = paramArr[5];
                                var flowId = paramArr[6];
                                var flowCta = paramArr[7];
                                var flowAction = paramArr[8];
                                var screen = paramArr[9];
                                var subtotal = Convert.ToString("Subtotal          : " + paramArr[10]);
                                var deliveryFee2 = Convert.ToString("Delivery Fee      : " + deliveryFee);
                                var otherFee = Convert.ToString("Other Fee         : " + paramArr[12]);
                                var taxes = Convert.ToString("Taxes             : " + paramArr[13]);
                                var total = Convert.ToString("Total             : " + (deliveryFee + Convert.ToDecimal(paramArr[10])));
                                var flowVersion = paramArr[15];


                                // FLOW
                                //  https://graph.facebook.com/v17.0/114303904624110/messages
                                var flowRequestUrl = "https://graph.facebook.com/v17.0/" + spCredentialsObj1.phone_no_id + "/messages";
                                var sendGridToken2 = spCredentialsObj1.token;
                                var utilFunction = new WhatsappUtils();
                                var payload = utilFunction.createTemplatePayLoads("order_flow_send", new string[] { custMobile, "Confirm Your Order", flowToken, flowId, flowCta, flowAction, screen, subtotal, deliveryFee2, otherFee, taxes, total, flowVersion });



                                var apiResponse2 = utilFunction.sendMessage(flowRequestUrl, sendGridToken2, payload);

                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse2);


                                // 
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
                                string paymentApiResponse = new UtilFunction().PostMethod2("https://api.anlook.com/api/Order/generatePaymentIntent", "YW5sb29rQGdtYWlsLmNvbTpBbmxvb2tAMTIzNDU=", JsonConvert.SerializeObject(payment));
                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK PAYMENT LINK RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(paymentApiResponse));

                                // Doordash

                                if (custMobile.StartsWith("1") || custMobile.Contains("9168805979"))
                                {
                                    var spOrderObj = await _WhatsappServices.getOrderDetailsForDoordash(orderId);

                                    if (spOrderObj.Count() > 0)
                                    {
                                        var spOrderObj1 = spOrderObj.First();

                                        if (spOrderObj1.Id == "Y")
                                        {
                                            var resParam = spOrderObj1.Extra.Split("|");
                                            var external_delivery_id = resParam[0];
                                            var pickup_address = resParam[1];
                                            var pickup_business_name = resParam[2];
                                            var pickup_phone_number = resParam[3];
                                            var pickup_external_business_id = resParam[4];
                                            var pickup_external_store_id = resParam[5];
                                            var dropoff_address = resParam[6];

                                            string requestUrlDoordash = "https://openapi.doordash.com/drive/v2/quotes";
                                            var apiResponseDoordash = new DoordashUtil().fetchQuote(requestUrlDoordash, external_delivery_id, pickup_address, pickup_business_name, pickup_phone_number, pickup_external_business_id, pickup_external_store_id, dropoff_address);
                                            var apiResponseDecoded = JsonConvert.DeserializeObject<Objects.Response.Doordash.CreateQuoteResponse>(apiResponseDoordash);
                                        }
                                    }
                                }

                                // 
                                */
                            }


                            //  https://graph.facebook.com/v17.0/114303904624110/messages
                            var requestUrl2 = "https://graph.facebook.com/v17.0/" + spCredentialsObj1.phone_no_id + "/messages";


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

                            // var apiResponse2 = utilFunction2.sendMessage(requestUrl2, sendGridToken2, payload2);

                            // CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse2);

                        }
                        else if (buttonReply.id == "address-change-button")
                        {
                            //  https://graph.facebook.com/v17.0/114303904624110/messages
                            var requestUrl2 = "https://graph.facebook.com/v17.0/" + spCredentialsObj1.phone_no_id + "/messages";
                            var sendGridToken2 = spCredentialsObj1.token;
                            var utilFunction = new WhatsappUtils();
                            var payload = utilFunction.createTemplatePayLoads("address_form", new string[] { custMobile, "Almost there! Please fill in your delivery address so we can get your order to the right place. Your convenience is our priority! Tap below to add your address", "IN" });


                            var apiResponse2 = utilFunction.sendMessage(requestUrl2, sendGridToken2, payload);


                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse2);

                        }
                        else if (buttonReply.id == "address-confirm-button")
                        {

                            var saveMessage = await _WhatsappServices.updateOrderType(custMobile, "last_order");

                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(saveMessage));

                            if (saveMessage.Count() > 0)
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
                                string paymentApiResponse = utilFunction.PostMethod2("https://api.anlook.com/api/Order/generatePaymentIntent", "YW5sb29rQGdtYWlsLmNvbTpBbmxvb2tAMTIzNDU=", JsonConvert.SerializeObject(payment));
                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK PAYMENT LINK RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(paymentApiResponse));

                                // Doordash

                                if (custMobile.StartsWith("1") || custMobile.Contains("9168805979"))
                                {
                                    var spOrderObj = await _WhatsappServices.getOrderDetailsForDoordash(orderId);

                                    if (spOrderObj.Count() > 0)
                                    {
                                        var spOrderObj1 = spOrderObj.First();

                                        if (spOrderObj1.Id == "Y")
                                        {
                                            var resParam = spOrderObj1.Extra.Split("|");
                                            var external_delivery_id = resParam[0];
                                            var pickup_address = resParam[1];
                                            var pickup_business_name = resParam[2];
                                            var pickup_phone_number = resParam[3];
                                            var pickup_external_business_id = resParam[4];
                                            var pickup_external_store_id = resParam[5];
                                            var dropoff_address = resParam[6];

                                            string requestUrlDoordash = "https://openapi.doordash.com/drive/v2/quotes";
                                            var apiResponseDoordash = new DoordashUtil().fetchQuote(requestUrlDoordash, external_delivery_id, pickup_address, pickup_business_name, pickup_phone_number, pickup_external_business_id, pickup_external_store_id, dropoff_address);
                                            var apiResponseDecoded = JsonConvert.DeserializeObject<Objects.Response.Doordash.CreateQuoteResponse>(apiResponseDoordash);
                                        }
                                    }
                                }

                                // 

                            }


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

                            // var apiResponse2 = utilFunction2.sendMessage(requestUrl2, sendGridToken2, payload2);

                            // CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse2);

                        }
                        else if (buttonReply.id == "delivery-picked-button")
                        {
                            var saveMessage = await _WhatsappServices.updateOrderTrackId("", message.context.id, "dispatched");

                            if (saveMessage.Count() > 0 && saveMessage.First().Extra.Contains("|"))
                            {
                                var paramArr = saveMessage.First().Extra.Split("|");

                                var requestUrl = "https://graph.facebook.com/v17.0/" + spCredentialsObj1.phone_no_id + "/messages";
                                var sendGridToken = spCredentialsObj1.token;
                                var utilFunction = new WhatsappUtils();
                                var mobile = paramArr[0];
                                var messageShoot = paramArr[1];
                                var payload = utilFunction.createTemplatePayLoads("message_shoot", new string[] { mobile, messageShoot });
                                var apiResponse = utilFunction.sendMessage(requestUrl, sendGridToken, payload);
                            }
                        }
                        else if (buttonReply.id == "delivery-delivered-button")
                        {
                            var saveMessage = await _WhatsappServices.updateOrderTrackId("", message.context.id, "delivered");

                            if (saveMessage.Count() > 0 && saveMessage.First().Extra.Contains("|"))
                            {
                                var paramArr = saveMessage.First().Extra.Split("|");

                                var requestUrl = "https://graph.facebook.com/v17.0/" + spCredentialsObj1.phone_no_id + "/messages";
                                var sendGridToken = spCredentialsObj1.token;
                                var utilFunction = new WhatsappUtils();
                                var mobile = paramArr[0];
                                var messageShoot = paramArr[1];
                                var payload = utilFunction.createTemplatePayLoads("message_shoot", new string[] { mobile, messageShoot });
                                var apiResponse = utilFunction.sendMessage(requestUrl, sendGridToken, payload);
                            }
                        }
                        else if (buttonReply.id == "delivery-not-delivered-button")
                        {
                            var saveMessage = await _WhatsappServices.updateOrderTrackId("", message.context.id, "not-delivered");

                            if (saveMessage.Count() > 0 && saveMessage.First().Extra.Contains("|"))
                            {
                                var paramArr = saveMessage.First().Extra.Split("|");

                                var requestUrl = "https://graph.facebook.com/v17.0/" + spCredentialsObj1.phone_no_id + "/messages";
                                var sendGridToken = spCredentialsObj1.token;
                                var utilFunction = new WhatsappUtils();
                                var mobile = paramArr[0];
                                var messageShoot = paramArr[1];
                                var payload = utilFunction.createTemplatePayLoads("message_shoot", new string[] { mobile, messageShoot });
                                var apiResponse = utilFunction.sendMessage(requestUrl, sendGridToken, payload);
                            }
                        }
                        else if (buttonReply.id == "dining-selection")
                        {
                            var saveMessage = await _WhatsappServices.updateOrderType(message.context.id, "dining");



                            if (saveMessage.Count() > 0)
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
                                string paymentApiResponse = utilFunction.PostMethod2("https://api.anlook.com/api/Order/generatePaymentIntent", "YW5sb29rQGdtYWlsLmNvbTpBbmxvb2tAMTIzNDU=", JsonConvert.SerializeObject(payment));
                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK PAYMENT LINK RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(paymentApiResponse));


                            }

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


                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WHATSAPP WEBHOOK DINING SAVE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(saveMessage));

                        }
                        else if (buttonReply.id == "takeway-selection")
                        {
                            var saveMessage2 = await _WhatsappServices.updateOrderType(message.context.id, "takeway");

                            var saveMessage = await _WhatsappServices.updateOrderType(custMobile, "last_order");

                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(saveMessage));

                            if (saveMessage.Count() > 0)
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
                                string paymentApiResponse = utilFunction.PostMethod2("https://api.anlook.com/api/Order/generatePaymentIntent", "YW5sb29rQGdtYWlsLmNvbTpBbmxvb2tAMTIzNDU=", JsonConvert.SerializeObject(payment));
                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK PAYMENT LINK RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(paymentApiResponse));


                            }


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

                        }
                        else if (buttonReply.id == "home-delivery-selection")
                        {
                            var saveMessage = await _WhatsappServices.updateOrderType(message.context.id, "home_delivery");

                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY ADDRESS_TRACK " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(saveMessage));

                            if (saveMessage.Count() > 0 && saveMessage.First().Extra.Split("|")[0] != "")
                            {
                                //  https://graph.facebook.com/v17.0/114303904624110/messages
                                var requestUrl = "https://graph.facebook.com/v17.0/" + spCredentialsObj1.phone_no_id + "/messages";
                                var sendGridToken = spCredentialsObj1.token;
                                var address = saveMessage.First().Extra.Split("|")[0];
                                var apiRequest = new RequestAddressMetaRequest
                                {
                                    messaging_product = "whatsapp",
                                    recipient_type = "individual",
                                    interactive = new RequestAddressMetaInteractive
                                    {
                                        type = "button",
                                        body = new RequestAddressMetaBody
                                        {
                                            text = "Are you wanted to continue with the previously used address: " + address + "?"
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


                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse);

                            }
                        }
                        else if (buttonReply.id == "order-again")
                        {
                            // Use string interpolation to replace placeholders
                            var requestUrl = "https://graph.facebook.com/v17.0/" + spCredentialsObj1.phone_no_id + "/messages";
                            var sendGridToken = spCredentialsObj1.token;
                            var utilFunction = new WhatsappUtils();
                            var payload = utilFunction.createTemplatePayLoads("catelog_shoot", new string[] { custMobile, "Order Items" });



                            var apiResponse = utilFunction.sendMessage(requestUrl, sendGridToken, payload);
                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse);


                            // CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WHATSAPP WEBHOOK " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + payload);


                            // var apiResponse = utilFunction.sendMessage(requestUrl, sendGridToken, payload);
                        }
                        else if (buttonReply.id == "process-billing")
                        {
                            var requestUrl2 = "https://graph.facebook.com/v17.0/" + spCredentialsObj1.phone_no_id + "/messages";
                            var sendGridToken2 = spCredentialsObj1.token;

                            var saveMessage = await _WhatsappServices.updateOrderType(custMobile, "last_order");

                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(saveMessage));

                            if (saveMessage.Count() > 0)
                            {
                                var saveMessage1 = saveMessage.First();
                                var paramArr = saveMessage1.Extra.Split("|");

                                var address = paramArr[0];
                                var orderId = paramArr[1];
                                var custMobile1 = paramArr[2];
                                var custName1 = paramArr[3];
                                var userid = paramArr[4];


                                var utilFunction = new WhatsappUtils();
                                var payload = utilFunction.createTemplatePayLoads("payment_mode_selection_options", new string[] { custMobile, "upi,card,cash", custName1 }); ;

                                var apiResponse = utilFunction.sendMessage(requestUrl2, sendGridToken2, payload);

                                var responseObj = JsonConvert.DeserializeObject<ExecuteTemplateApiResponse>(apiResponse);
                            }
                        }
                        else if (buttonReply.id == "upi-payment-mode-selection" || buttonReply.id == "card-payment-mode-selection")
                        {
                            var requestUrl2 = "https://graph.facebook.com/v17.0/" + spCredentialsObj1.phone_no_id + "/messages";
                            var sendGridToken2 = spCredentialsObj1.token;

                            var saveMessage = await _WhatsappServices.updateOrderType(custMobile, "last_order");

                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(saveMessage));

                            if (saveMessage.Count() > 0)
                            {
                                var saveMessage1 = saveMessage.First();
                                var paramArr = saveMessage1.Extra.Split("|");

                                var address = paramArr[0];
                                var orderId = paramArr[1];
                                var custMobile1 = paramArr[2];
                                var custName1 = paramArr[3];
                                var userid = paramArr[4];


                                var utilFunction = new WhatsappUtils();

                                GeneratePaymentIntentRequest payment = new GeneratePaymentIntentRequest
                                {
                                    custMobile = custMobile1,
                                    orderId = orderId,
                                    custName = custName1,
                                    userid = spCredentialsObj1.userid
                                };
                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK PAYMENT LINK REQUEST " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(payment));

                                UtilFunction utilFunction3 = new UtilFunction();
                                string paymentApiResponse = utilFunction3.PostMethod2("https://api.anlook.com/api/Order/generatePaymentIntent", "YW5sb29rQGdtYWlsLmNvbTpBbmxvb2tAMTIzNDU=", JsonConvert.SerializeObject(payment));

                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK PAYMENT LINK RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(paymentApiResponse));


                            }

                            //  https://graph.facebook.com/v17.0/114303904624110/messages


                            var apiRequest22 = new SendInstantMessageAPIRequest
                            {
                                messaging_product = "whatsapp",
                                recipient_type = "individual",
                                text = new SendInstantMessageAPIRequest.SendInstantMessageAPIText
                                {
                                    body = "Thanks for your order! \nWe've received it and it's being prepared with care. \nYour delicious meal will be on its way to you soon. Enjoy!",
                                    preview_url = true,
                                },
                                to = custMobile,
                                type = "text"
                            };

                            var payload2 = JsonConvert.SerializeObject(apiRequest22);
                            var utilFunction2 = new WhatsappUtils();
                            // var apiResponse2 = utilFunction2.sendMessage(requestUrl2, sendGridToken2, payload2);

                            // CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse2);

                        }
                        else if (buttonReply.id == "cash-payment-mode-selection")
                        {
                            var requestUrl2 = "https://graph.facebook.com/v17.0/" + spCredentialsObj1.phone_no_id + "/messages";
                            var sendGridToken2 = spCredentialsObj1.token;

                            var saveMessage = await _WhatsappServices.updateOrderType(custMobile, "last_order");

                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(saveMessage));

                            if (saveMessage.Count() > 0)
                            {
                                var saveMessage1 = saveMessage.First();
                                var paramArr = saveMessage1.Extra.Split("|");

                                var address = paramArr[0];
                                var orderId = paramArr[1];
                                var custMobile1 = paramArr[2];
                                var custName1 = paramArr[3];
                                var userid = paramArr[4];
                                var flowToken = paramArr[5];
                                var flowId = paramArr[6];
                                var flowCta = paramArr[7];
                                var flowAction = paramArr[8];
                                var screen = paramArr[9];
                                var subtotal = paramArr[10];
                                var deliveryFee = paramArr[11];
                                var otherFee = paramArr[12];
                                var taxes = paramArr[13];
                                var total = paramArr[14];
                                var flowVersion = paramArr[15];

                                // decimal subtotal = Convert.ToDecimal(orderAmount);
                                // decimal deliveryFee = 19.00M;
                                // decimal taxes = 0.0M;
                                decimal otherFees = 0.0M;
                                decimal discount = 0.0M;
                                // decimal total = subtotal + Convert.ToDecimal(deliveryFee) + taxes + otherFees - Convert.ToDecimal(discount);

                                string orderSummary = $"🧾 **Order Summary**:\n" +
                                                      $"- 🛒 Subtotal: Rs.{subtotal:F2}\n" +
                                                      $"- 💰 Discount: Rs.{discount:F2}\n" +
                                                      $"- 🚚 Delivery Fee: Rs.{deliveryFee:F2}\n" +
                                                      $"- 💰 Taxes: Rs.{taxes:F2}\n" +
                                                      // $"- 🏷️ Other Fees: Rs.{otherFees:F2}\n" +
                                                      "----------------------\n" +
                                                      $"**💵 Total: Rs.{total:F2}**";


                                var utilFunction = new WhatsappUtils();

                                string message2 = string.Format("Thank you for your order, {0}! Please pay by cash at the counter when you arrive. If you have any questions, feel free to ask. We look forward to serving you!", custName1);
                                var apiRequest22 = new SendInstantMessageAPIRequest
                                {
                                    messaging_product = "whatsapp",
                                    recipient_type = "individual",
                                    text = new SendInstantMessageAPIRequest.SendInstantMessageAPIText
                                    {
                                        body = message2,
                                        preview_url = true,
                                    },
                                    to = custMobile,
                                    type = "text"
                                };

                                var apiRequest222 = new SendInstantMessageAPIRequest
                                {
                                    messaging_product = "whatsapp",
                                    recipient_type = "individual",
                                    text = new SendInstantMessageAPIRequest.SendInstantMessageAPIText
                                    {
                                        body = orderSummary,
                                        preview_url = true,
                                    },
                                    to = custMobile,
                                    type = "text"
                                };

                                var payload2 = JsonConvert.SerializeObject(apiRequest22);
                                var payload22 = JsonConvert.SerializeObject(apiRequest222);
                                var utilFunction2 = new WhatsappUtils();
                                var apiResponse2 = utilFunction2.sendMessage(requestUrl2, sendGridToken2, payload2);
                                var apiResponse22 = utilFunction2.sendMessage(requestUrl2, sendGridToken2, payload22);

                                // CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse2);

                            }
                        }
                        var recipient_id = message.from;
                        var status = "responded";
                        var messageId = message.context.id;
                        var updateSpRes = await _WhatsappServices.updateWhatsappLogs(businessId, recipient_id, status, messageId, JsonConvert.SerializeObject(message.interactive.button_reply),"","");

                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WHATSAPP WEBHOOK " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(updateSpRes));


                    }
                    else if (changesValue.messages[0].type == "interactive" && changesValue.messages[0].interactive.type == "list_reply")
                    {
                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WEBHOOK REPLY " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(changesValue.messages[0]));


                        var contact = changesValue.contacts[0];
                        var custMobile = contact.wa_id;
                        var custName = contact.profile.name;

                        var message = changesValue.messages[0];
                        var buttonReply = message.interactive.list_reply.title;

                        var saveMessage = await _WhatsappServices.updateOrderTrackIdResponse(message.context.id, "customize_order", buttonReply);

                        var recipient_id = message.from;
                        var status = "responded";
                        var messageId = message.context.id;
                        var updateSpRes = await _WhatsappServices.updateWhatsappLogs(businessId, recipient_id, status, messageId, JsonConvert.SerializeObject(message.interactive.list_reply),"","");

                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WHATSAPP WEBHOOK " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(updateSpRes));


                    }
                    else if (changesValue.messages[0].type == "button")
                    {

                        var contact = changesValue.contacts[0];
                        var custMobile = contact.wa_id;
                        var custName = contact.profile.name;

                        var message = changesValue.messages[0];
                        var recipient_id = message.from;
                        var status = "responded";
                        var messageId = message.context.id;
                        var updateSpRes = await _WhatsappServices.updateWhatsappLogs(businessId, recipient_id, status, messageId, message.button.text,"","");

                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WHATSAPP WEBHOOK " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(updateSpRes));

                    }
                }
                else if (changesValue.statuses != null && changesValue.statuses.Count() > 0)
                {
                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WHATSAPP WEBHOOK " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(changesValue.statuses));

                    var messageStatus = changesValue.statuses[0];
                    var updateSpRes = await _WhatsappServices.updateWhatsappLogs(businessId, messageStatus.recipient_id, messageStatus.status, messageStatus.id, "","","");

                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WHATSAPP WEBHOOK " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(updateSpRes));

                }
                return Ok(response);
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " EXCEPTION WHATSAPP WEBHOOK " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                response.ResponseMessage = ex.Message;
                return Ok(response);
            }
            return Ok(response);
        }




        [HttpPost]
        [Route("test")]
        public async Task<IActionResult> testV1(GetWhatsappCredentialsRequest req)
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
                response.Response = WhatsappUtils.RemoveEmojis(req.userid);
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
        [Route("getCatalogOrders")]
        public async Task<IActionResult> getCatalogOrders(GetWhatsappCredentialsRequest req)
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
                var spResObj = await _WhatsappServices.getCatalogOrders(req.userid, req.secret , commaSeparatedStatuses, req.fromdate , req.todate );

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.ToList();

                    GetCatalogOrdersSPResponse orderList = new GetCatalogOrdersSPResponse();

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
        [Route("getCatalogOrdersByMerchant")]
        public async Task<IActionResult> getCatalogOrdersByMerchant(GetCalalogueOrdersByPartnerRequest req)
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
               //  string commaSeparatedStatuses = String.Join(",", req.status);
                var spResObj = await _WhatsappServices.getCatalogOrdersByPartner(req.userid, req.partner , req.fromdate, req.todate);

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.ToList();
                    GetCatalogOrdersSPResponse orderList = new GetCatalogOrdersSPResponse();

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
        [Route("getWhatsappConversation")]
        public async Task<IActionResult> getWhatsappConversation(GetWhatsappConversationRequest req)
        {
            Response response = new Response { ResponseCode = "01", ResponseMessage = "Failed", Data = new List<GetWhatsappConversationSPResponse>() };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
            try
            {
                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var userName = User.Identity?.Name;


                var spResObj = await _WhatsappServices.getWhatsappConversation(req);

                if (spResObj.Count() > 0)
                {
                    var spResObjList = spResObj.ToList();

                    var list = new List<GetWhatsappConversationSPResponse3>();
                    
                    foreach(var con in spResObjList)
                    {
                        if(con.message_type == "order_review")
                        {
                            list.Add(new GetWhatsappConversationSPResponse3
                            {
                                contact_email = con.contact_email,
                                contact_name = con.contact_name,
                                contact_number = con.contact_number,
                                datetime = con.datetime,
                                Id = con.Id,
                                message =  JsonConvert.DeserializeObject<OrderReviewPayloadResponse>(con.message),
                                message_id = con.message_id,
                                message_type = con.message_type,
                                reply_to = con.reply_to,
                                sender = con.sender,
                                update_on = con.update_on
                            });
                        }else if (con.message_type == "template")
                        {
                            list.Add(new GetWhatsappConversationSPResponse3
                            {
                                contact_email = con.contact_email,
                                contact_name = con.contact_name,
                                contact_number = con.contact_number,
                                datetime = con.datetime,
                                Id = con.Id,
                                message = JsonConvert.DeserializeObject< GetTemplatesApiResponseDatum>(con.message),
                                message_id = con.message_id,
                                message_type = con.message_type,
                                reply_to = con.reply_to,
                                sender = con.sender,
                                update_on = con.update_on
                            });
                        }
                        else
                        {
                            list.Add(new GetWhatsappConversationSPResponse3
                            {
                                contact_email = con.contact_email,
                                contact_name = con.contact_name,
                                contact_number = con.contact_number,
                                datetime = con.datetime,
                                Id = con.Id,
                                message = con.message,
                                message_id = con.message_id,
                                message_type = con.message_type,
                                reply_to = con.reply_to,
                                sender = con.sender,
                                update_on = con.update_on
                            });
                        }
                        
                    }
                    
                    response.ResponseCode = "00";
                    response.ResponseMessage = "Plans Fetched Successfully";
                    response.Data = list;
                }

                return Ok(response);
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Auth oAuth 5 " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                response.ResponseMessage = ex.Message;
            }
            return Ok(response);
        }

        [HttpPost]
        [Route("v1.0/getWhatsappConversation")]
        public async Task<IActionResult> getWhatsappConversationV1(GetWhatsappConversationV1Request req)
        {
            Response response = new Response { ResponseCode = "01", ResponseMessage = "Failed", Data = new List<GetWhatsappConversationSPResponse>() };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
            try
            {
                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var userName = User.Identity?.Name;


                var spResObj = await _WhatsappServices.getWhatsappConversationV1(req.userid,req.contact,req.pageIndex,req.recordPerPage);

                if (spResObj.Count() > 0)
                {
                    var spResObjList = spResObj.ToList();

                    var list = new List<GetWhatsappConversationSPResponse3>();

                    foreach (var con in spResObjList)
                    {
                        if (con.message_type == "order_review")
                        {
                            list.Add(new GetWhatsappConversationSPResponse3
                            {
                                contact_email = con.contact_email,
                                contact_name = con.contact_name,
                                contact_number = con.contact_number,
                                datetime = con.datetime,
                                Id = con.Id,
                                message = JsonConvert.DeserializeObject<OrderReviewPayloadResponse>(con.message),
                                message_id = con.message_id,
                                message_type = con.message_type,
                                reply_to = con.reply_to,
                                sender = con.sender,
                                update_on = con.update_on
                            });
                        }
                        else if (con.message_type == "template")
                        {
                            var message = JsonConvert.DeserializeObject<GetTemplatesApiResponseDatum>(con.message);

                            if (message.components.Count() > 0)
                            {
                                message.components[0] = message.components[0].decodeEmoji();
                            }
                            if (message.components.Count() > 1)
                            {
                                message.components[1] = message.components[1].decodeEmoji();
                            }
                            if (message.components.Count() > 2)
                            {
                                message.components[2] = message.components[2].decodeEmoji();
                            }
                            list.Add(new GetWhatsappConversationSPResponse3
                            {
                                contact_email = con.contact_email,
                                contact_name = con.contact_name,
                                contact_number = con.contact_number,
                                datetime = con.datetime,
                                Id = con.Id,
                                message = message,
                                message_id = con.message_id,
                                message_type = con.message_type,
                                reply_to = con.reply_to,
                                sender = con.sender,
                                update_on = con.update_on
                            });
                        }
                        else
                        {
                            EmojiUtility emojiUtility = new EmojiUtility();
                            var message = emojiUtility.restoreemoji(con.message);
                            list.Add(new GetWhatsappConversationSPResponse3
                            {
                                contact_email = con.contact_email,
                                contact_name = con.contact_name,
                                contact_number = con.contact_number,
                                datetime = con.datetime,
                                Id = con.Id,
                                message = message,
                                message_id = con.message_id,
                                message_type = con.message_type,
                                reply_to = con.reply_to,
                                sender = con.sender,
                                update_on = con.update_on
                            });
                        }

                    }

                    response.ResponseCode = "00";
                    response.ResponseMessage = "Plans Fetched Successfully";
                    response.Data = list;
                }

                return Ok(response);
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Auth oAuth 5 " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                response.ResponseMessage = ex.Message;
            }
            return Ok(response);
        }


        [HttpPost]
        [Route("sendCatalogue")]
        public async Task<IActionResult> sendCatalogue(SendCatalogueRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Message Not Sent", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {
                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Auth oAuth 1 " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                var userName = User.Identity?.Name;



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


                var spResObj = await _WhatsappServices.getWhatsappCredentials(req.userid, req.secret);

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.First();

                    if (spResObj1.Id == "Y")
                    {
                        //  https://graph.facebook.com/v17.0/114303904624110/messages
                        var requestUrl = "https://graph.facebook.com/v17.0/" + spResObj1.phone_no_id + "/messages";
                        var sendGridToken = spResObj1.token;

                        var parameters = new List<SendCatalogueAPIRequest.Parameter>();

                        foreach(var param in req.bodyParams)
                        {
                            parameters.Add(new SendCatalogueAPIRequest.Parameter
                            {
                                type = "text",
                                text = param
                            });
                        }


                        var apiRequest = new SendCatalogueAPIRequest
                        {
                            messaging_product = "whatsapp",
                            recipient_type = "individual",
                            to = req.contacts[0],
                            type = "template",
                            template = new SendCatalogueAPIRequest.Template
                            {
                                name = req.templateName,
                                language = new SendCatalogueAPIRequest.Language
                                {
                                    code = "en_US"
                                },
                                components = new List<SendCatalogueAPIRequest.Component>
                                {
                                    new SendCatalogueAPIRequest.Component
                                    {
                                        type = "body",
                                        parameters = parameters
                                    },
                                    new SendCatalogueAPIRequest.Component
                                    {
                                        type = "button",
                                        sub_type = "CATALOG",
                                        index = "0"
                                    }
                                }
                            }
                        };


                        var payload = JsonConvert.SerializeObject(apiRequest);
                        var utilFunction = new WhatsappUtils();
                        var apiResponse = utilFunction.sendMessage(requestUrl, sendGridToken, payload);

                        // var templatesResponse = JsonConvert.DeserializeObject<GetTemplateDetailsApiResponse>(apiResponse);

                        /*
                        var spResObj2 = await _WhatsappServices.insertWhatsappConversation(new InsertWhatsappConversationRequest
                        {
                            contact = req.contact,
                            message = req.message,
                            userid = req.userid,
                            meta = "",
                            sender = "1"
                        });

                        */

                        response.ResponseCode = "00";
                        response.ResponseMessage = "Message Sent Successfully";
                        response.Response = apiResponse;

                        return Ok(response);
                    }
                }
              
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Auth oAuth 5 " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok();
        }


        [HttpPost]
        [Route("getDashboardData")]
        public async Task<IActionResult> getDashboardData(GetWhatsappCredentialsRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Data Not Found", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {
                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Auth getDashboardData " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                var userName = User.Identity?.Name;
                var spResObj = await _WhatsappServices.getDashboardData(req.userid, req.secret);

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.First();

                    response.ResponseCode = "00";
                    response.ResponseMessage = "Data Fetched Successfully";
                    response.Response = spResObj1;
                }
                return Ok(response);
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Auth getDashboardData " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));

                response.ResponseMessage = ex.Message;
            
            }
            return Ok(response);
        }


        [HttpPost]
        [Route("getQRCode")]
        public async Task<IActionResult> getQRCode(GetQRCodeRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Failed", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
            try
            {
                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var userName = User.Identity?.Name;


                var spResObj = await _WhatsappServices.getWhatsappQrCode(req.userid, req.secret);

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.First();

                    if (spResObj1.Id == "Y")
                    {

                        response.ResponseCode = "00";
                        response.ResponseMessage = "QR Code generated Successfully";
                        response.Response = new GetQRCodeAPIResponse
                        {
                           qr_image_url = spResObj1.Extra,
                           deep_link_url = spResObj1.Message,
                           code = "00",
                           prefilled_message = "Hii"
                        };
                    }
                }

                return Ok(response);
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Auth oAuth 5 " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                response.ResponseMessage = ex.Message;
            }
            return Ok(response);
        }

        [HttpPost]
        [Route("getWhatsappQRCode")]
        public async Task<IActionResult> getWhatsappQRCode(GetQRCodeRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Failed", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
            try
            {
                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var userName = User.Identity?.Name;


                var spResObj = await _WhatsappServices.getWhatsappCredentials(req.userid, req.secret);

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.First();

                    if (spResObj1.Id == "Y")
                    {
                        var requestUrl = "https://graph.facebook.com/v17.0/" + spResObj1.phone_no_id + "/message_qrdls";
                        var sendGridToken = spResObj1.token;
                        var apiRequest = new GetQRCodeAPIRequest
                        { prefilled_message = req.message,
                            generate_qr_image =  "PNG"
                        };

                    //    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Auth oAuth 5 " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + requestUrl);


                        var payload = JsonConvert.SerializeObject(apiRequest);
                        var utilFunction = new WhatsappUtils();
                        var apiResponse = utilFunction.sendMessage(requestUrl, sendGridToken, payload);

                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Auth oAuth 5 " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse );


                        var templatesResponse = JsonConvert.DeserializeObject<GetQRCodeAPIResponse>(apiResponse);

                        response.ResponseCode = "00";
                        response.ResponseMessage = "QR Code generated Successfully";
                        response.Response = templatesResponse;

                    }
                }

                return Ok(response);
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Auth oAuth 5 " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                response.ResponseMessage = ex.Message;
            }
            return Ok(response);
        }

        [HttpPost]
        [Route("v1.0/generateWhatsappQRCode")]
        public async Task<IActionResult> getWhatsappQRCodeV1(GetQRCodeRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Failed", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
            try
            {
                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var userName = User.Identity?.Name;


                var spResObj = await _WhatsappServices.getWhatsappCredentials(req.userid, req.secret);

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.First();

                    if (spResObj1.Id == "Y")
                    {
                        var requestUrl = "https://graph.facebook.com/v17.0/" + spResObj1.phone_no_id + "/message_qrdls";
                        var sendGridToken = spResObj1.token;
                        var apiRequest = new GetQRCodeAPIRequest
                        {
                            prefilled_message = req.message,
                            generate_qr_image = "PNG"
                        };

                        //    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Auth oAuth 5 " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + requestUrl);


                        var payload = JsonConvert.SerializeObject(apiRequest);
                        var utilFunction = new WhatsappUtils();
                        var apiResponse = utilFunction.sendMessage(requestUrl, sendGridToken, payload);

                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Auth oAuth 5 " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse);


                        var templatesResponse = JsonConvert.DeserializeObject<GetQRCodeAPIResponse>(apiResponse);

                        if(templatesResponse.code!= null && templatesResponse.code.Length > 0)
                        {
                            var spUpdateResObj = await _WhatsappServices.generateWhatsappQrCode(req.userid, templatesResponse.qr_image_url,templatesResponse.deep_link_url);
                        }

                        response.ResponseCode = "00";
                        response.ResponseMessage = "QR Code generated Successfully";
                        response.Response = templatesResponse;

                    }
                }

                return Ok(response);
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Auth oAuth 5 " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                response.ResponseMessage = ex.Message;
            }
            return Ok(response);
        }


        [HttpPost]
        [Route("changeCatelogOrderStatus")]
        public async Task<IActionResult> changeCatelogOrderStatus(ChangeCatelogOrderStatusRequest req)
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

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Campaign changeCatelogOrderStatus " + " User ID: " + clientId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));


                var spResObj = await _WhatsappServices.changeCatelogOrderStatus(req.userid,req.orderid,req.productid,req.status,req.time, req.payment,req.remark);

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Campaign changeCatelogOrderStatus " + " User ID: " + clientId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(spResObj));


                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.First();
                    if (spResObj1.Id == "Y")
                    {
                        response.ResponseCode = "00";
                        response.ResponseMessage = spResObj1.Message;

                        var paramArr = spResObj1.Extra.Split("|");

                        var customerNumber = paramArr[0];
                        var phoneNumberId = paramArr[1];
                        var metaToken = paramArr[2];
                        var payuId = paramArr[3];
                        var custName = paramArr[4];

                        if (req.status == "reject" || req.status == "rejected")
                        {

                            var requestWaUrl = "https://graph.facebook.com/v17.0/" + phoneNumberId + "/messages";
                            
                            var apiRequest2 = new SendInstantMessageAPIRequest
                            {
                                messaging_product = "whatsapp",
                                recipient_type = "individual",
                                text = new SendInstantMessageAPIRequest.SendInstantMessageAPIText
                                {
                                    body = "Dear Customer, we regret to inform you that your order "+req.orderid+" has been rejected due to reason "+req.remark+". Please contact our support team for further assistance. Thank you for your understanding.",
                                    preview_url = true,
                                },
                                to = customerNumber,
                                type = "text"
                            };
                            var payload2 = JsonConvert.SerializeObject(apiRequest2);
                            var utilFunction = new WhatsappUtils();
                            var apiResponse2 = utilFunction.sendMessage(requestWaUrl, metaToken, payload2);

                            // REFUND PROCCESS

                            var requestUrl = "https://payin.remittpe.com/api/Intent/payinTransactionRefund";

                            // var payuId = paramArr[3];

                            var apiRequest = new PayinRefundRequest
                            {
                                amount = "0",
                                intentId = payuId,
                                refId = payuId,
                                merchantId = "1033"
                            };
                            var apiPayload = JsonConvert.SerializeObject(apiRequest);
                            var BASIC_AUTH = "YW5sb29rQGdtYWlsLmNvbTpBbmxvb2tAMTIzNDU=";

                            var refundResponse = new UtilFunction().PostMethod2(requestUrl, BASIC_AUTH, apiPayload);

                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " REFUND RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + refundResponse);


                            // REFUND PROCCESS

                            // delivery 

                            string requestUrl3 = "https://api.packky.com/api/Task/v1.0/changeTaskStatus";

                            var utilFunction2 = new UtilFunction();


                            var chargeTaskStatusRequest = new ChangeTaskStatusPackkyRequest
                            {
                                driverId = "",
                                status = "cancelled",
                                taskId = req.orderid
                            };

                            string chargeTaskStatusPayload = JsonConvert.SerializeObject(chargeTaskStatusRequest);

                            var chargeTaskStatusResponse = utilFunction2.PostMethod(requestUrl3, "cGFja2t5QGdtYWlsLmNvbTpaOTBMVE8zNFJUTlFHVDQ5TENJWVJWVFhKRVJaVEtYOA==", chargeTaskStatusPayload);

                            var changeTaskStatusDecodedResponse = JsonConvert.DeserializeObject<ChangeTaskStatusPackyyAPIResponse>(chargeTaskStatusResponse);
                            /*
                            if (changeTaskStatusDecodedResponse.responseCode == "00")
                            {
                                response.ResponseCode = "00";
                                response.ResponseMessage = "SUCCESS";
                            }
                            */
                        }
                        else  if(req.status== "ready_for_takeway")
                        {
                            var requestWaUrl = "https://graph.facebook.com/v17.0/" + phoneNumberId + "/messages";

                            var apiRequest2 = new SendInstantMessageAPIRequest
                            {
                                messaging_product = "whatsapp",
                                recipient_type = "individual",
                                text = new SendInstantMessageAPIRequest.SendInstantMessageAPIText
                                {
                                    body = "Hi "+ custName  + " 👋,\nYour food is ready! 🎉🍲\nPlease pick up your takeaway order anytime now.",
                                    preview_url = true,
                                },
                                to = customerNumber,
                                type = "text"
                            };
                            var payload2 = JsonConvert.SerializeObject(apiRequest2);
                            var utilFunction = new WhatsappUtils();
                            var apiResponse2 = utilFunction.sendMessage(requestWaUrl, metaToken, payload2);

                            // SEND RECEIPT

                            var data = await _OrderServices.getReceiptDetailsV1(req.orderid, "whatsapp");
                            if (data.Count() > 0)
                            {
                                GetOrderReceiptDetailsV1SPResponse util = data.First();
                                var data2 = await _OrderServices.getReceiptDetailsItemsV1(req.orderid, "whatsapp");
                                var items = data2.ToList();

                                GetOrderReceiptDetailsV1SPResponse util2 = new GetOrderReceiptDetailsV1SPResponse();

                                var apiRequest = util2.toSendReceiptDetails(util, items);

                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "REQUEST GENERATE WHATSAPP RECEIPT " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(apiRequest));


                                UtilFunction utilFunction2 = new UtilFunction();

                                var payload = JsonConvert.SerializeObject(apiRequest);

                                var apiResponse = utilFunction2.PostMethod("https://bumppy.in/anlook/api/v1/generateReceiptImage.php", "", payload);

                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "RESPONSE GENERATE WHATSAPP RECEIPT " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse);


                                var apiResponseDecoded = JsonConvert.DeserializeObject<SendWhatsappReceiptAPIResponse>(apiResponse);

                                if (apiResponseDecoded.image_url != null && apiResponseDecoded.image_url != "")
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

                                    var requestUrl = "https://graph.facebook.com/v17.0/" + phoneNumberId + "/messages";
                                    var sendGridToken = metaToken;
                                    var apiResponse3 = utilFunction.sendMessage(requestUrl, sendGridToken, sendImageMetaRequestPayload);

                                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "RESPONSE META SEND WHATSAPP RECEIPT " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse3);

                                    await _WhatsappServices.orderMessagesCountV1(phoneNumberId, util.custMobile);
                                    try
                                    {
                                        var saveConversationDbResponse = await _WhatsappServices.insertWhatsappConversationV3(phoneNumberId, mobile, apiResponseDecoded.image_url, "" /* responseObj.messages[0].id */, "1", "image", "");

                                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " SAVE CONVERSATION SEND MEDIA " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(saveConversationDbResponse));
                                    }
                                    catch (Exception ex2)
                                    {
                                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " EXCEPTION SEND MEDIA " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex2.ToString()));
                                    }

                                    response.ResponseCode = "00";
                                    response.ResponseMessage = "Receipt Sent Successfully";
                                }
                            }

                            // SEND RECEIPT
                        }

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
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Campaign changeCatelogOrderStatus " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok(response);
        }

        [HttpPost]
        [Route("getWhatsappAnalytics")]
        public async Task<IActionResult> getWhatsappAnalytics(GetWhatsappAnalyticsRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Data Not Found", Response = null };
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

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " getWhatsappAnalytics " + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                var userName = User.Identity?.Name;
                var spResObj = await _WhatsappServices.getWhatsappAnalytics(req.userid, req.secret);

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.First();

                    response.ResponseCode = "00";
                    response.ResponseMessage = "Data Fetched Successfully";
                    response.Response = spResObj1;
                }
                return Ok(response);
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Auth getDashboardData " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));

                response.ResponseMessage = ex.Message;

            }
            return Ok(response);
        }

        [HttpPost]
        [Route("addCatalogItemUpload")]
        public async Task<IActionResult> addCatalogItemUpload(AddCatalogItemUploadRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Item Not Inserted", Response = null };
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

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " addCatalogItemUpload " + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                var userName = User.Identity?.Name;
                var spResObj = await _WhatsappServices.insertCatalogItemUpload(req);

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
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "  addCatalogItemUpload " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));

                response.ResponseMessage = ex.Message;

            }
            return Ok(response);
        }

        [HttpPost]
        [Route("deleteCatalogItemUpload")]
        public async Task<IActionResult> deleteCatalogItemUpload(DeleteCatalogItemUploadRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Item Not Deleted", Response = null };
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

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " deleteCatalogItemUpload " + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                var userName = User.Identity?.Name;
                var spResObj = await _WhatsappServices.deleteCatalogItemUpload(req);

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
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "EXCEPTION deleteCatalogItemUpload " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));

                response.ResponseMessage = ex.Message;

            }
            return Ok(response);
        }

        [HttpPost]
        [Route("getAllCatalogItemUpload")]
        public async Task<IActionResult> getAllCatalogItemUpload(GetAllCatalogItemUploadRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Item Not Deleted", Response = null };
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

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " deleteCatalogItemUpload " + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                var userName = User.Identity?.Name;
                var spResObj = await _WhatsappServices.getAllCatalogItemUpload(req);

                if (spResObj.Count() > 0)
                {

                    var spResObj1 = spResObj.ToList();

                    response.ResponseCode = "00";

                    response.ResponseMessage = "Success";
                    var options = new JsonSerializerOptions
                    {
                        WriteIndented = true // Keeps the JSON output readable
                    };

                    response.Response = JsonConvert.DeserializeObject<dynamic>( System.Text.Json.JsonSerializer.Serialize(spResObj1, options));

                }
                return Ok(response);
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "EXCEPTION deleteCatalogItemUpload " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));

                response.ResponseMessage = ex.Message;

            }
            return Ok(response);
        }


        [HttpPost]
        [Route("getCatalogItems")]
        public async Task<IActionResult> getCatalogItems(GetCatalogItemsRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Items Not Found", Response = null };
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

                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var userName = User.Identity?.Name;


                var spResObj = await _WhatsappServices.getWhatsappCredentials(req.userid, req.secret);

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.First();

                    if (spResObj1.Id == "Y")
                    {
                        var requestUrl = "https://graph.facebook.com/v17.0/" + spResObj1.business_acc_id + "/product_catalogs";
                        var sendGridToken = spResObj1.token;

                        var utilFunction = new WhatsappUtils();
                        var apiResponse = utilFunction.whatsappTemplates(requestUrl, sendGridToken);

                        var catalogResponse = JsonConvert.DeserializeObject<GetCatalogsAPIResponse>(apiResponse);

                        if(catalogResponse.data!= null && catalogResponse.data.Count() > 0)
                        {
                            var catalogId = catalogResponse.data[0].id;

                            var requestUrl2 = "https://graph.facebook.com/v17.0/" + catalogId + "/products";
                            var apiResponse2 = utilFunction.whatsappTemplates(requestUrl, sendGridToken);

                            var catalogItemsResponse = JsonConvert.DeserializeObject<GetCatalogItemsAPIResponse>(apiResponse2);

                            response.Response = new GetCatalogItemsResponse { 
                                catalog = catalogResponse.data[0] ,
                                items = catalogItemsResponse.data
                            };
                            response.ResponseCode = "00";
                            response.ResponseMessage = "Catalog items Fetched Successfully";
                        }
                    }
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
        [Route("getAllWhatsappLogs")]
        public async Task<IActionResult> getAllWhatsappLogs(GetAllWhatsappLogsRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Logs Not Found", Response = null };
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

                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var userName = User.Identity?.Name;


                var spResObj = await _WhatsappServices.getAllWhatsappLogs(req.userid,req.fromDate, req.toDate,req.page,req.offset);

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
                response.ResponseMessage = ex.Message;
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " EXCEPTION GET ALL WHATSAPP LOGS " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok(response);
        }

        [HttpPost]
        [Route("v1.0/getWhatsappLogs")]
        public async Task<IActionResult> getWhatsappLogsV1(GetAllWhatsappLogsV1Request req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Logs Not Found", Response = null };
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

                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var userName = User.Identity?.Name;


                var spResObj = await _WhatsappServices.getAllWhatsappLogsV1(req.userid, req.campaignId,req.status);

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
                response.ResponseMessage = ex.Message;
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " EXCEPTION GET ALL WHATSAPP LOGS " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok(response);
        }


        [HttpPost]
        [Route("generatePaymentLink")]
        public async Task<IActionResult> generatePaymentLink(GetCatalogItemsRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Items Not Found", Response = null };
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

                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var userName = User.Identity?.Name;


                var spResObj = await _WhatsappServices.getWhatsappCredentials(req.userid, req.secret);

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.First();

                    if (spResObj1.Id == "Y")
                    {
                        var requestUrl = "https://graph.facebook.com/v17.0/" + spResObj1.business_acc_id + "/product_catalogs";
                        var sendGridToken = spResObj1.token;

                        var utilFunction = new WhatsappUtils();
                        var apiResponse = utilFunction.whatsappTemplates(requestUrl, sendGridToken);

                        var catalogResponse = JsonConvert.DeserializeObject<GetCatalogsAPIResponse>(apiResponse);

                        if (catalogResponse.data != null && catalogResponse.data.Count() > 0)
                        {
                            var catalogId = catalogResponse.data[0].id;

                            var requestUrl2 = "https://graph.facebook.com/v17.0/" + catalogId + "/products";
                            var apiResponse2 = utilFunction.whatsappTemplates(requestUrl, sendGridToken);

                            var catalogItemsResponse = JsonConvert.DeserializeObject<GetCatalogItemsAPIResponse>(apiResponse2);

                            response.Response = new GetCatalogItemsResponse
                            {
                                catalog = catalogResponse.data[0],
                                items = catalogItemsResponse.data
                            };
                            response.ResponseCode = "00";
                            response.ResponseMessage = "Catalog items Fetched Successfully";
                        }
                    }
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
        [Route("getCatalogues")]
        public async Task<IActionResult> getCatalogues(GetCataloguesRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "User Invitation Failed", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " REQUEST GET CATALOGUES " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));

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

                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var userName = User.Identity?.Name;


                var spResObj = await _WhatsappServices.getWhatsappCredentials(req.userid, req.secret);

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.First();

                    if (spResObj1.Id == "Y")
                    {
                        var requestUrl = "https://graph.facebook.com/v20.0/" + spResObj1.business_acc_id + "/product_catalogs";
                        var sendGridToken = spResObj1.token;

                        var utilFunction = new WhatsappUtils();
                        var apiResponse = utilFunction.whatsappTemplates(requestUrl, sendGridToken);

                        var catalogResponse = JsonConvert.DeserializeObject<GetCatalogsAPIResponse>(apiResponse);

                        if (catalogResponse.data != null && catalogResponse.data.Count() > 0)
                        {
                            response.ResponseCode = "00";
                            response.ResponseMessage = "Catalogues Fetched Successfully";
                            response.Response = catalogResponse.data;
                        }
                    }
                }
                return Ok(response);
            }
            catch (Exception ex)
            {
                response.ResponseMessage = ex.Message;

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " EXCEPTION GET CATALOGUES " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok(response);
        }

        [HttpPost]
        [Route("uploadCatalogue")]
        public async Task<IActionResult> uploadCatalogue(UploadCatalogRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "User Invitation Failed", Response = null };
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

                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var userName = User.Identity?.Name;


                var spResObj = await _WhatsappServices.getWhatsappCredentials(req.userid, req.secret);

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.First();

                    if (spResObj1.Id == "Y")
                    {
                        var utilFunctions = new UtilFunction();

                       var apiResponse =  utilFunctions.PostMethodFormData("https://graph.facebook.com/" + req.catalogueId + "/product_feeds", spResObj1.token, req.catalogueName);

                       CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " RESPONSE uploadCatalogue product_feeds " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(apiResponse));



                        var apiResponseDecoded = JsonConvert.DeserializeObject<UploadCatalogGetProductFeedsResponse>(apiResponse);

                        if(apiResponseDecoded.id!= null && apiResponseDecoded.id.Length > 0)
                        {
                            var apiResponse2 = utilFunctions.PostMethodFormData2("https://graph.facebook.com/" + apiResponseDecoded.id + "/uploads", spResObj1.token, req.catalogueUrl);

                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " RESPONSE uploadCatalogue uploads " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(apiResponse2));


                            var apiResponseDecoded2 = JsonConvert.DeserializeObject<UploadCatalogResponse>(apiResponse2);

                            if(apiResponseDecoded2.id != null && apiResponseDecoded2.id.Length > 0)
                            {
                                response.ResponseCode = "00";
                                response.ResponseMessage = "Catalogue Updated Successfully";
                            }

                          
                        }
                    }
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
        [Route("sendReceipt")]
        public async Task<IActionResult> sendReceipt(SendReceiptRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Receipt Not Sent", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {
                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " SEND RECEIPT REQUEST " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                var userName = User.Identity?.Name;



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


                var spResObj = await _WhatsappServices.getWhatsappCredentials(req.userid, req.secret);

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.First();

                    if (spResObj1.Id == "Y")
                    {

                        UtilFunction utilFunction = new UtilFunction();

                        var apiRequest = new UploadReceiptRequest
                        {
                            image_data = req.image_data, order_id = req.order_id, type = req.type, userid = req.userid
                        };

                        var apiPayload = JsonConvert.SerializeObject(apiRequest);

                        var apiResponse = utilFunction.PostMethod("https://bumppy.in/anlook/api/v1/uploadOrderReceipt.php", "", apiPayload);

                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " SEND RECEIPT RECEIPT UPLOAD RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse);


                        var apiResponseDecoded = JsonConvert.DeserializeObject<UploadOrderReceiptResponse>(apiResponse);

                        if (apiResponseDecoded.status == "0")
                        {
                            var spOrderObj = await _WhatsappServices.setReceiptDetailsV1(req.order_id);

                            if(spOrderObj.Count() > 0)
                            {
                                var spOrderObj1 = spOrderObj.First();

                                string mobile = spOrderObj1.customer_mobile;
                                string delivery_mobile = spOrderObj1.delivery_contact_number;


                                // RECEIPT ON CUSTOMER

                                SendImageMetaRequest sendImageMetaRequest = new SendImageMetaRequest
                                {
                                    image = new SendImageMetaImage{
                                        caption = "Order Receipt",
                                        link = apiResponseDecoded.image_url
                                    },
                                    messaging_product = "whatsapp",
                                    recipient_type = "individual",
                                    to = mobile,
                                    type = "image"
                                };

                                var sendImageMetaRequestPayload = JsonConvert.SerializeObject(sendImageMetaRequest);
                                
                                var utilFunction2 = new WhatsappUtils();
                                var requestUrl = "https://graph.facebook.com/v17.0/" + spResObj1.phone_no_id + "/messages";
                                var sendGridToken = spResObj1.token;
                                var apiResponse2 = utilFunction2.sendMessage(requestUrl, sendGridToken, sendImageMetaRequestPayload);

                                // RECEIPT ON DELIVERY PERSON

                                SendImageMetaRequest sendImageMetaRequest2 = new SendImageMetaRequest
                                {
                                    image = new SendImageMetaImage
                                    {
                                        caption = "Order Receipt",
                                        link = apiResponseDecoded.image_url
                                    },
                                    messaging_product = "whatsapp",
                                    recipient_type = "individual",
                                    to = delivery_mobile,
                                    type = "image"
                                };


                                var sendImageMetaRequestPayload2 = JsonConvert.SerializeObject(sendImageMetaRequest2);
                                var apiResponse3 = utilFunction2.sendMessage(requestUrl, sendGridToken, sendImageMetaRequestPayload2);
                                await _WhatsappServices.orderMessagesCountV1(spResObj1.phone_no_id, spOrderObj1.customer_mobile);
                                try
                                {
                                    var saveConversationDbResponse = await _WhatsappServices.insertWhatsappConversationV3(spResObj1.phone_no_id, mobile, apiResponseDecoded.image_url, "" /* responseObj.messages[0].id */, "1", "image", "");

                                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " SAVE CONVERSATION SEND MEDIA " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(saveConversationDbResponse));
                                }
                                catch (Exception ex2)
                                {
                                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " EXCEPTION SEND MEDIA " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex2.ToString()));
                                }

                                // DELIVERY TRACKING
                                /*
                                var apiRequest2 = new RequestAddressMetaRequest
                                {
                                    messaging_product = "whatsapp",
                                    recipient_type = "individual",
                                    interactive = new RequestAddressMetaInteractive
                                    {
                                        type = "button",
                                        body = new RequestAddressMetaBody
                                        {
                                            text = "Order Status "
                                        },
                                        action = new RequestAddressMetaAction
                                        {
                                            buttons = new List<RequestAddressButton>
                                        {
                                                 new RequestAddressButton
                                            {
                                                type = "reply",
                                                reply = new RequestAddressButtonReply{
                                                    id = "delivery-picked-button",
                                                    title = "Picked"
                                                }
                                            },
                                            new RequestAddressButton
                                            {
                                                type = "reply",
                                                reply = new RequestAddressButtonReply{
                                                    id = "delivery-delivered-button",
                                                    title = "Delivered"
                                                }
                                            },
                                            new RequestAddressButton
                                            {
                                                type = "reply",
                                                reply = new RequestAddressButtonReply{
                                                    id = "delivery-not-delivered-button",
                                                    title = "Not Delivered"
                                                }
                                            }
                                        }
                                        }
                                    },
                                    to = delivery_mobile,
                                    type = "interactive"
                                };

                                var payload2 = JsonConvert.SerializeObject(apiRequest2);
                                var apiResponse4 = utilFunction2.sendMessage(requestUrl, sendGridToken, payload2);

                                var responseObj = JsonConvert.DeserializeObject<ExecuteTemplateApiResponse>(apiResponse4);

                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "SEND RECEIPT  DELIVERY TRACKNG RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(responseObj));

                                if (responseObj.messages != null && responseObj.messages.Count() > 0)
                                {
                                    var saveMessage = await _WhatsappServices.updateOrderTrackId(req.order_id,  responseObj.messages[0].id,"");

                                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " SEND RECEIPT  DELIVERY TRACKNG DB SAVE RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(saveMessage));

                                }


                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " SEND RECEIPT RECEIPT SEND RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse2);
                                */
                                response.ResponseCode = "00";
                                response.ResponseMessage = "Receipt Sent Successfully";
                                response.Response = apiResponse;
                            }
                        }

                        return Ok(response);
                    }
                    return Ok(response);
                }
                return Ok(response);
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Auth oAuth 5 " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok();
        }

        [HttpPost]
        [Route("v1.0/sendReceipt")]
        public async Task<IActionResult> sendReceiptV1(SendReceiptRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Receipt Not Sent", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {
                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " SEND RECEIPT REQUEST " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                var userName = User.Identity?.Name;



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


                var spResObj = await _WhatsappServices.getWhatsappCredentials(req.userid, req.secret);

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.First();

                    if (spResObj1.Id == "Y")
                    {

                        UtilFunction utilFunction = new UtilFunction();

                        var apiRequest = new UploadReceiptRequest
                        {
                            image_data = req.image_data,
                            order_id = req.order_id,
                            type = req.type,
                            userid = req.userid
                        };

                        var apiPayload = JsonConvert.SerializeObject(apiRequest);

                        var apiResponse = utilFunction.PostMethod("https://bumppy.in/anlook/api/v1/uploadOrderReceipt.php", "", apiPayload);

                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " SEND RECEIPT RECEIPT UPLOAD RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse);


                        var apiResponseDecoded = JsonConvert.DeserializeObject<UploadOrderReceiptResponse>(apiResponse);

                        if (apiResponseDecoded.status == "0")
                        {
                            var spOrderObj = await _WhatsappServices.setReceiptDetailsV1(req.order_id);

                            if (spOrderObj.Count() > 0)
                            {
                                var spOrderObj1 = spOrderObj.First();

                                string mobile = spOrderObj1.customer_mobile;
                                string delivery_mobile = spOrderObj1.delivery_contact_number;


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

                                var sendImageMetaRequestPayload = JsonConvert.SerializeObject(sendImageMetaRequest);

                                var utilFunction2 = new WhatsappUtils();
                                var requestUrl = "https://graph.facebook.com/v17.0/" + spResObj1.phone_no_id + "/messages";
                                var sendGridToken = spResObj1.token;
                                var apiResponse2 = utilFunction2.sendMessage(requestUrl, sendGridToken, sendImageMetaRequestPayload);

                                // RECEIPT ON DELIVERY PERSON

                                SendImageMetaRequest sendImageMetaRequest2 = new SendImageMetaRequest
                                {
                                    image = new SendImageMetaImage
                                    {
                                        caption = "Order Receipt",
                                        link = apiResponseDecoded.image_url
                                    },
                                    messaging_product = "whatsapp",
                                    recipient_type = "individual",
                                    to = delivery_mobile,
                                    type = "image"
                                };


                                var sendImageMetaRequestPayload2 = JsonConvert.SerializeObject(sendImageMetaRequest2);
                                var apiResponse3 = utilFunction2.sendMessage(requestUrl, sendGridToken, sendImageMetaRequestPayload2);
                                await _WhatsappServices.orderMessagesCountV1(spResObj1.phone_no_id, spOrderObj1.customer_mobile);
                                try
                                {
                                    var saveConversationDbResponse = await _WhatsappServices.insertWhatsappConversationV3(spResObj1.phone_no_id, mobile, apiResponseDecoded.image_url, "" /* responseObj.messages[0].id */, "1", "image", "");

                                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " SAVE CONVERSATION SEND MEDIA " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(saveConversationDbResponse));
                                }
                                catch (Exception ex2)
                                {
                                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " EXCEPTION SEND MEDIA " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex2.ToString()));
                                }

                                // DELIVERY TRACKING
                                /*
                                var apiRequest2 = new RequestAddressMetaRequest
                                {
                                    messaging_product = "whatsapp",
                                    recipient_type = "individual",
                                    interactive = new RequestAddressMetaInteractive
                                    {
                                        type = "button",
                                        body = new RequestAddressMetaBody
                                        {
                                            text = "Order Status "
                                        },
                                        action = new RequestAddressMetaAction
                                        {
                                            buttons = new List<RequestAddressButton>
                                        {
                                                 new RequestAddressButton
                                            {
                                                type = "reply",
                                                reply = new RequestAddressButtonReply{
                                                    id = "delivery-picked-button",
                                                    title = "Picked"
                                                }
                                            },
                                            new RequestAddressButton
                                            {
                                                type = "reply",
                                                reply = new RequestAddressButtonReply{
                                                    id = "delivery-delivered-button",
                                                    title = "Delivered"
                                                }
                                            },
                                            new RequestAddressButton
                                            {
                                                type = "reply",
                                                reply = new RequestAddressButtonReply{
                                                    id = "delivery-not-delivered-button",
                                                    title = "Not Delivered"
                                                }
                                            }
                                        }
                                        }
                                    },
                                    to = delivery_mobile,
                                    type = "interactive"
                                };

                                var payload2 = JsonConvert.SerializeObject(apiRequest2);
                                var apiResponse4 = utilFunction2.sendMessage(requestUrl, sendGridToken, payload2);

                                var responseObj = JsonConvert.DeserializeObject<ExecuteTemplateApiResponse>(apiResponse4);

                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "SEND RECEIPT  DELIVERY TRACKNG RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(responseObj));

                                if (responseObj.messages != null && responseObj.messages.Count() > 0)
                                {
                                    var saveMessage = await _WhatsappServices.updateOrderTrackId(req.order_id,  responseObj.messages[0].id,"");

                                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " SEND RECEIPT  DELIVERY TRACKNG DB SAVE RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(saveMessage));

                                }


                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " SEND RECEIPT RECEIPT SEND RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse2);
                                */
                                response.ResponseCode = "00";
                                response.ResponseMessage = "Receipt Sent Successfully";
                                response.Response = apiResponse;
                            }
                        }

                        return Ok(response);
                    }
                    return Ok(response);
                }
                return Ok(response);
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Auth oAuth 5 " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok();
        }

        [HttpPost]
        [Route("getLibraryTemplates")]
        public async Task<IActionResult> getLibraryTemplates(GetLibraryTemplatesRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Data not found", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {
                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Auth oAuth 1 " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                var userName = User.Identity?.Name;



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


                var spResObj = await _WhatsappServices.getLibraryTemplates(req.userid);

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
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Auth oAuth 5 " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok(response);
        }

        [HttpPost]
        [Route("getWhastappMessageAnalytics")]
        public async Task<IActionResult> getWhastappMessageAnalytics(GetLibraryTemplatesRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Data not found", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {
                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Auth oAuth 1 " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                var userName = User.Identity?.Name;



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


                var spResObj = await _WhatsappServices.getWhastappMessageAnalytics(req.userid);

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
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Auth oAuth 5 " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok(response);
        }

        [HttpPost]
        [Route("getCatalogueStatus")]
        public async Task<IActionResult> getCatalogueStatus(GetLibraryTemplatesRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Message Not Sent", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {
                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Auth oAuth 1 " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                var userName = User.Identity?.Name;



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


                var spResObj = await _WhatsappServices.getCatelogueStatus(req.userid);

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.First();

                    if (spResObj1.Id == "Y")
                    {
                        response.ResponseCode = "00";
                        response.ResponseMessage = "Catelogue Status Fetched Successfully";
                        response.Response = new  CatelogueStatusChangeResponse{
                          catalogueStatus = spResObj1.Extra  
                        };

                        return Ok(response);
                    }
                }

            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Auth oAuth 5 " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok();
        }


        [HttpPost]
        [Route("changeCatalogueStatusV1")]
        public async Task<IActionResult> changeCatalogueStatusV1(ChangeCatalogueStatusRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Message Not Sent", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {
                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Auth oAuth 1 " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                var userName = User.Identity?.Name;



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


                var spResObj = await _WhatsappServices.getWhatsappCredentials(req.userid, req.secret);

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.First();

                    if (spResObj1.Id == "Y")
                    {
                        var catelogueStatus = "true";
                        if (req.status == "hide")
                        {
                            catelogueStatus = "false";
                        }
                        //  https://graph.facebook.com/v17.0/114303904624110/messages
                        var requestUrl = "https://graph.facebook.com/v20.0/" + spResObj1.phone_no_id + "/whatsapp_commerce_settings?is_catalog_visible="+ catelogueStatus;
                        var sendGridToken = spResObj1.token;

                        var utilFunction = new WhatsappUtils();
                        var apiResponse = utilFunction.sendMessage(requestUrl, sendGridToken,"");
                        var apiResponseDecoded = JsonConvert.DeserializeObject<CatelogueStatusChangeAPIResponse>(apiResponse);
                        if (apiResponseDecoded.success == "true")
                        {
                            await _WhatsappServices.updateCatelogueStatus(req.userid, catelogueStatus== "true"?"show":"hide");
                        }

                        response.ResponseCode = "00";
                        response.ResponseMessage = "Catelogue Status Updated Successfully";
                        response.Response = requestUrl;

                        return Ok(response);
                    }
                }

            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Auth oAuth 5 " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok();
        }

        [HttpPost]
        [Route("changeCatalogueStatus")]
        public async Task<IActionResult> changeCatalogueStatus(ChangeCatalogueStatusRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Message Not Sent", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {
                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Auth oAuth 1 " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                var userName = User.Identity?.Name;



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


                var catelogueStatus = "true";
                if (req.status == "hide")
                {
                    catelogueStatus = "false";
                }

                await _WhatsappServices.updateCatelogueStatus(req.userid, catelogueStatus == "true" ? "show" : "hide");

                response.ResponseCode = "00";
                response.ResponseMessage = "Catelogue Status Updated Successfully";
                response.Response = "";

                return Ok(response);

            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " Auth oAuth 5 " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok();
        }

        [HttpPost]
        [Route("getDashboardAnalytics")]
        public async Task<IActionResult> getDashboardAnalytics(GetDashboardAnalyticsRequest req)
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

                var spResObj = await _WhatsappServices.getDashboardAnalytics(req.userid, req.interval);

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.ToList();

                    long totalSent = 0, totalDelivered = 0, totalRead = 0, totalReplied = 0, totalFailed = 0, sentOnNetwork = 0, interested=0, notInterested=0;
                    double totalAmoutSpent = 0, costPerDelivered = 0, costPerButtonClicked = 0;

                    foreach (var datapoint in spResObj1)
                    {
                        if (datapoint.status == "read")
                        {
                            sentOnNetwork += Convert.ToInt64(datapoint.total);
                            totalRead += Convert.ToInt64(datapoint.total);
                        }
                        else if (datapoint.status == "delivered")
                        {
                            sentOnNetwork += Convert.ToInt64(datapoint.total);
                            totalDelivered += Convert.ToInt64(datapoint.total);
                        }
                        else if (datapoint.status == "sent")
                        {
                            sentOnNetwork += Convert.ToInt64(datapoint.total);
                            totalSent += Convert.ToInt64(datapoint.total);
                        }
                        else if (datapoint.status == "responded")
                        {
                            sentOnNetwork += Convert.ToInt64(datapoint.total);
                            interested += Convert.ToInt64(datapoint.total);
                            totalReplied += Convert.ToInt64(datapoint.total);
                        }
                    }
                    response.ResponseCode = "00";
                    response.ResponseMessage = "Data Fetched Successfully";

                    response.Data = new GetDashboardAnalytics1Response
                    {
                        interested = interested,
                        notInterested = sentOnNetwork - interested,
                        sentOnNetwork = sentOnNetwork,
                        totalAmoutSpent = totalAmoutSpent,
                        totalDelivered = totalDelivered,
                        totalFailed = totalFailed,
                        totalRead = totalRead,
                        totalReplied = totalReplied,
                        totalSent = totalSent,
                        totalQuote = Convert.ToInt64(spResObj1.First().totalMessageQuate)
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

        [HttpGet]
        [Route("whatsappMessageCron")]
        public async Task<IActionResult> whatsappMessageCron()
        {
            Response response = new Response { ResponseCode = "00", ResponseMessage = "Success" };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();


            try
            {

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();

                var spResObj = await _WhatsappServices.getQueuedWhatsappMessages();

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.ToList();

                    foreach (var datapoint in spResObj1)
                    {
                        //  https://graph.facebook.com/v17.0/114303904624110/messages
                        var requestUrl2 = "https://graph.facebook.com/v17.0/" + datapoint.phone_no_id + "/messages";
                        var sendGridToken2 = datapoint.token;

                        var apiRequest22 = new SendInstantMessageAPIRequest
                        {
                            messaging_product = "whatsapp",
                            recipient_type = "individual",
                            text = new SendInstantMessageAPIRequest.SendInstantMessageAPIText
                            {
                                body = datapoint.message,
                                preview_url = true,
                            },
                            to = datapoint.mobile,
                            type = "text"
                        };

                        var payload2 = JsonConvert.SerializeObject(apiRequest22);
                        var utilFunction2 = new WhatsappUtils();
                        var apiResponse2 = utilFunction2.sendMessage(requestUrl2, sendGridToken2, payload2);

                        try
                        {
                            var messageSaveResponse = await _WhatsappServices.insertWhatsappConversationV3(datapoint.phone_no_id, datapoint.mobile, datapoint.message, "", "1", "text", "");
                        }
                        catch(Exception error)
                        {
                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WHATASAPP MESSAGE CRON " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + error.Message);

                        }

                        var spUpdateResObj = await _WhatsappServices.updateQueuedWhatsappMessages(datapoint.id,"Y");

                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " WHATASAPP MESSAGE CRON " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse2);

                    }
                    response.ResponseCode = "00";
                    response.ResponseMessage = "Message Send Successfully";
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
        [Route("v1/getLibraryTemplates")]
        public async Task<IActionResult> getLibraryTemplatesV1(GetLibraryTemplatesRequest req)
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

                var spResObj = await _WhatsappServices.getLibraryTemplatesV1(req.userid);

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.ToList();

                    response.ResponseCode = "00";
                    response.ResponseMessage = "SUCCESS";

                    response.Data = spResObj1;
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
        [Route("v1/assignLabelToChat")]
        public async Task<IActionResult> assignLabelToChat(AssignLabelToChatRequest req)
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
                if (req.label != null)
                {
                    req.label.icon = "https://bumppy.in/anlook/api/v1/uploads/svg/tag.svg";
                }
                else
                {
                    req.label = new ChatLabelEntity
                    {
                        icon = "https://bumppy.in/anlook/api/v1/uploads/svg/tag.svg"
                    };
                }
                
                var spResObj = await _WhatsappServices.assignLabelToChat(req.userid,req.contactId,req.contactNumber,JsonConvert.SerializeObject(req.label));

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.First();

                    if(spResObj1.Id == "Y")
                    {
                        response.ResponseCode = "00";
                        response.ResponseMessage = "SUCCESS";
                    }

                    response.Data = spResObj1;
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
        [Route("v1/getChatLabels")]
        public async Task<IActionResult> getChatLabelsV1(GetChatLabelsRequest req)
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

                var spResObj = await _WhatsappServices.getChatLabelsV1(req.userid);

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.ToList();
                    var labels = spResObj1.Select(label => label.toChatLabelEntity());
                    response.ResponseCode = "00";
                    response.ResponseMessage = "SUCCESS";

                    response.Data = labels;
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
        [Route("v1/assignTeamMemberToChat")]
        public async Task<IActionResult> assignTeamMemberToChat(AssignUserToChatRequest req)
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

                var spResObj = await _WhatsappServices.assignTeamMemberToChat(req.userid, req.contactId, req.teamMemberId);

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.First();

                    if (spResObj1.Id == "Y")
                    {
                        response.ResponseCode = "00";
                        response.ResponseMessage = "SUCCESS";
                    }

                    response.Data = spResObj1;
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
        [Route("uploadMedia")]
        public async Task<IActionResult> uploadMedia(UploadMediaRequest req)
        {
            Response response = new Response { ResponseCode = "01", ResponseMessage = "Failed" };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();


            try
            {

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " SEND MEDIA UPLOAD RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));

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

                UtilFunction utilFunction = new UtilFunction();

                var apiRequest = new UploadMediaToStorageRequest
                {
                    media_data = req.mediaData,
                    type = req.mediaType,
                    // type = req.type,
                    userid = req.userid
                };

                var apiPayload = JsonConvert.SerializeObject(apiRequest);

                var apiResponse = utilFunction.PostMethod("https://bumppy.in/anlook/api/v1/uploadMedia.php", "", apiPayload);

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " SEND MEDIA UPLOAD RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse);



                var apiResponseDecoded = JsonConvert.DeserializeObject<MediaUploadToStorageResponse>(apiResponse);


                if (apiResponseDecoded.responseCode == "00")
                {
                    var spInsertObj = await _WhatsappServices.insertMedia(req.userid, apiResponseDecoded.mediaUrl, apiResponseDecoded.mediaName, req.mediaType, "", "1");

                    if (spInsertObj.Count() > 0)
                    {
                        var spInsertObj1 = spInsertObj.First();
                        if (req.mediaType == "video")

                        {
                            var spResObj = await _WhatsappServices.getWhatsappCredentials(req.userid, "");

                            if (spResObj.Count() > 0)
                            {
                                var spResObj1 = spResObj.First();

                                if (spResObj1.Id == "Y")
                                {
                                    var utilFunction2 = new WhatsappUtils();
                                    //  https://graph.facebook.com/v17.0/114303904624110/messages
                                    var requestUrl = "https://graph.facebook.com/v20.0/" + spResObj1.phone_no_id + "/media";
                                    var sendGridToken = spResObj1.token;

                                    if (req.mediaType == "video")
                                    {
                                        var apiResponse2 = await utilFunction2.uploadMediaAsync(requestUrl, sendGridToken, apiResponseDecoded.mediaUrl);

                                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " SEND MEDIA UPLOAD RESPONSE NEW " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(apiResponse2));


                                        if (apiResponse2.id != null)
                                        {
                                            response.ResponseCode = "00";
                                            response.ResponseMessage = "SUCCESS";
                                            response.Data = new
                                            {
                                                mediaUrl = apiResponseDecoded.mediaUrl,
                                                mediaId = apiResponse2.id,
                                            };

                                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " SEND MEDIA UPLOAD RESPONSE NEW NEW " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(response.Data));

                                            // return Ok(response);
                                            await _WhatsappServices.insertMedia(req.userid, apiResponseDecoded.mediaUrl, spInsertObj1.Extra, req.mediaType, apiResponse2.id, "2");
                                            return Ok(response);
                                        }
                                    }
                                }
                            }
                        }
                        else if (req.mediaType == "pdf")
                        {
                            var spResObj = await _WhatsappServices.getWhatsappCredentials(req.userid, "");

                            if (spResObj.Count() > 0)
                            {
                                var spResObj1 = spResObj.First();

                                if (spResObj1.Id == "Y")
                                {
                                    var utilFunction2 = new WhatsappUtils();
                                    //  https://graph.facebook.com/v17.0/114303904624110/messages
                                    var requestUrl = "https://graph.facebook.com/v20.0/" + spResObj1.phone_no_id + "/media";
                                    var sendGridToken = spResObj1.token;

                                    if (req.mediaType == "video" || req.mediaType == "pdf")
                                    {
                                        string mediaType = "";
                                        if (req.mediaType == "Video")
                                        {
                                            mediaType = "video";
                                        }
                                        else
                                        {
                                            mediaType = "document";
                                        }
                                        var apiResponse2 = await utilFunction2.uploadMediaAsync(requestUrl, sendGridToken, apiResponseDecoded.mediaUrl, mediaType);

                                        if (apiResponse2.id != null)
                                        {
                                            response.ResponseCode = "00";
                                            response.ResponseMessage = "SUCCESS";
                                            response.Data = new
                                            {
                                                mediaUrl = apiResponseDecoded.mediaUrl,
                                                mediaId = apiResponse2.id,
                                            };

                                            await _WhatsappServices.insertMedia(req.userid, apiResponseDecoded.mediaUrl, spInsertObj1.Extra, req.mediaType, apiResponse2.id, "2");
                                        }
                                    }
                                }
                            }
                        }
                        else
                        {
                            response.ResponseCode = "00";
                            response.ResponseMessage = "SUCCESS";
                            response.Data = new
                            {
                                mediaUrl = apiResponseDecoded.mediaUrl,
                                mediaId ="",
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
        /*
        [HttpPost]
        [Route("sendVideo")]
        public async Task<IActionResult> sendVideo(SendVideoRequest req)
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

                UtilFunction utilFunction = new UtilFunction();

                var apiRequest = new UploadMediaToStorageRequest
                {
                    media_data = req.mediaData,
                    type = "video",
                    // type = req.type,
                    userid = req.userid
                };

                var apiPayload = JsonConvert.SerializeObject(apiRequest);

                var apiResponse = utilFunction.PostMethod("https://bumppy.in/anlook/api/v1/uploadMedia.php", "", apiPayload);

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " SEND RECEIPT RECEIPT UPLOAD RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse);


                var apiResponseDecoded = JsonConvert.DeserializeObject<MediaUploadToStorageResponse>(apiResponse);


                if (apiResponseDecoded.responseCode == "00")
                {
                    var spResObj = await _WhatsappServices.getWhatsappCredentials(req.userid, "");

                    if (spResObj.Count() > 0)
                    {
                        var spResObj1 = spResObj.First();

                        if (spResObj1.Id == "Y")
                        {

                            //  https://graph.facebook.com/v17.0/114303904624110/messages
                            var requestUrl = "https://graph.facebook.com/v20.0/" + spResObj1.phone_no_id + "/media";
                            var sendGridToken = spResObj1.token;

                            var utilFunction2 = new WhatsappUtils();
                            var apiResponse2 = await utilFunction2.uploadMediaAsync(requestUrl, sendGridToken, apiResponseDecoded.mediaUrl);

                            if (apiResponse2.id != null)
                            {
                                var requestUrlMeta = "https://graph.facebook.com/v20.0/" + spResObj1.phone_no_id + "/message";
                                // var sendGridToken = spResObj1.token;

                                var metaRequest = new SendMediaMetaRequest
                                { 
                                    messaging_product = "whatsapp",
                                    recipient_type = "individual",
                                    to = req.mobile,
                                    type = "video",
                                    video = new SendVideoMeta
                                    {
                                        caption = req.caption,
                                        id = apiResponse2.id
                                    }
                                };
                                string payload = JsonConvert.SerializeObject(metaRequest);
                                var apiResponseMeta = utilFunction2.sendMessage(requestUrlMeta, sendGridToken, payload);
                                response.ResponseCode = "00";
                                response.ResponseMessage = "Video Sent Successfully";
                                response.Data = apiResponseMeta;
                            }
                            return Ok(response);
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
        */
        [HttpPost]
        [Route("sendMedia")]
        public async Task<IActionResult> sendMedia(SendMediaRequest req)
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

                UtilFunction utilFunction = new UtilFunction();

                var apiRequest = new UploadMediaToStorageRequest
                {
                    media_data = req.mediaData,
                    type = req.mediaType,
                    // type = req.type,
                    userid = req.userid
                };

                var apiPayload = JsonConvert.SerializeObject(apiRequest);

                var apiResponse = utilFunction.PostMethod("https://bumppy.in/anlook/api/v1/uploadMedia.php", "", apiPayload);

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " SEND MEDIA UPLOAD RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse);



                var apiResponseDecoded = JsonConvert.DeserializeObject<MediaUploadToStorageResponse>(apiResponse);


                if (apiResponseDecoded.responseCode == "00")
                {
                    var spInsertObj = await _WhatsappServices.insertMedia(req.userid, apiResponseDecoded.mediaUrl, apiResponseDecoded.mediaName,req.mediaType,"","1");

                    if (spInsertObj.Count() > 0)
                    {
                        var spInsertObj1 = spInsertObj.First();
                        var spResObj = await _WhatsappServices.getWhatsappCredentials(req.userid, "");

                        if (spResObj.Count() > 0)
                        {
                            var spResObj1 = spResObj.First();

                            if (spResObj1.Id == "Y")
                            {
                                var utilFunction2 = new WhatsappUtils();
                                //  https://graph.facebook.com/v17.0/114303904624110/messages
                                var requestUrl = "https://graph.facebook.com/v20.0/" + spResObj1.phone_no_id + "/media";
                                var sendGridToken = spResObj1.token;

                                if (req.mediaType == "video")
                                {
                                    var apiResponse2 = await utilFunction2.uploadMediaAsync(requestUrl, sendGridToken, apiResponseDecoded.mediaUrl);

                                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " SEND MEDIA UPLOAD META RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(apiResponse2));

                                    if (apiResponse2.id != null)
                                    {
                                        var requestUrlMeta = "https://graph.facebook.com/v20.0/" + spResObj1.phone_no_id + "/messages";

                                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " SEND MEDIA UPLOAD META RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + requestUrlMeta);

                                        var metaRequest = new SendMediaMetaRequest
                                        {
                                            messaging_product = "whatsapp",
                                            recipient_type = "individual",
                                            to = req.mobile,
                                            type = "video",
                                            video = new SendVideoMeta
                                            {
                                                caption = req.message,
                                                id = apiResponse2.id
                                            }
                                        };

                                        string payload = JsonConvert.SerializeObject(metaRequest);
                                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " SEND RECEIPT RECEIPT UPLOAD RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + payload);

                                        var apiResponseMeta = utilFunction2.sendMessage(requestUrlMeta, sendGridToken, payload);

                                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " SEND MEDIA RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponseMeta);


                                        response.ResponseCode = "00";
                                        response.ResponseMessage = "Video Sent Successfully";
                                        response.Data = apiResponseMeta;

                                        await _WhatsappServices.insertMedia(req.userid, apiResponseDecoded.mediaUrl, spInsertObj1.Extra, req.mediaType, apiResponse2.id, "2");

                                        try
                                        {
                                            var saveConversationDbResponse = await _WhatsappServices.insertWhatsappConversationV3(spResObj1.phone_no_id, req.mobile, apiResponseDecoded.mediaUrl, "" /* responseObj.messages[0].id */, "1", "video", "");

                                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " SAVE CONVERSATION SEND MEDIA " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(saveConversationDbResponse));
                                        }
                                        catch (Exception ex2)
                                        {
                                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " EXCEPTION SEND MEDIA " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex2.ToString()));
                                        }
                                    }
                                }
                                else if (req.mediaType == "pdf")
                                {
                                    var requestUrlMeta = "https://graph.facebook.com/v20.0/" + spResObj1.phone_no_id + "/messages";

                                    var metaRequest = new SendMediaMetaRequest
                                    {
                                        messaging_product = "whatsapp",
                                        recipient_type = "individual",
                                        to = req.mobile,
                                        type = "document",
                                        document = new SendDocumentMeta
                                        {
                                            filename = req.message,
                                            link = apiResponseDecoded.mediaUrl
                                        }
                                    };
                                    string payload = JsonConvert.SerializeObject(metaRequest);
                                    var apiResponseMeta = utilFunction2.sendMessage(requestUrlMeta, sendGridToken, payload);
                                    response.ResponseCode = "00";
                                    response.ResponseMessage = "Document Sent Successfully";
                                    response.Data = apiResponse;

                                    try
                                    {
                                        var saveConversationDbResponse = await _WhatsappServices.insertWhatsappConversationV3(spResObj1.phone_no_id, req.mobile, apiResponseDecoded.mediaUrl, "" /* responseObj.messages[0].id */, "1", "document", "");

                                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " SAVE CONVERSATION SEND MEDIA " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(saveConversationDbResponse));
                                    }
                                    catch (Exception ex2)
                                    {
                                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " EXCEPTION SEND MEDIA " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex2.ToString()));
                                    }
                                }
                                else if (req.mediaType == "img")
                                {
                                    var requestUrlMeta = "https://graph.facebook.com/v20.0/" + spResObj1.phone_no_id + "/messages";

                                    var metaRequest = new SendMediaMetaRequest
                                    {
                                        messaging_product = "whatsapp",
                                        recipient_type = "individual",
                                        to = req.mobile,
                                        type = "image",
                                        image = new SendImageMeta
                                        {
                                            link = apiResponseDecoded.mediaUrl,
                                            caption = req.message
                                        }
                                    };
                                    string payload = JsonConvert.SerializeObject(metaRequest);
                                    var apiResponseMeta = utilFunction2.sendMessage(requestUrlMeta, sendGridToken, payload);
                                    response.ResponseCode = "00";
                                    response.ResponseMessage = "Document Sent Successfully";
                                    response.Data = apiResponse;

                                    try
                                    {
                                        var saveConversationDbResponse = await _WhatsappServices.insertWhatsappConversationV3(spResObj1.phone_no_id, req.mobile, apiResponseDecoded.mediaUrl,"" /* responseObj.messages[0].id */, "1", "image", "");

                                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " SAVE CONVERSATION SEND MEDIA " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(saveConversationDbResponse));
                                    }
                                    catch (Exception ex2)
                                    {
                                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " EXCEPTION SEND MEDIA " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex2.ToString()));
                                    }
                                }

                                return Ok(response);
                            }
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
        [Route("sendMediaFromLibrary")]
        public async Task<IActionResult> sendMediaFromLibrary(SendMediaFromLibraryRequest req)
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

                UtilFunction utilFunction = new UtilFunction();

                var spMediaObj = await _WhatsappServices.getUploadedMediaById(req.userid, req.mediaId);


                if (spMediaObj.Count()>0)
                {
                    var spMediaObj1 = spMediaObj.First();

                    var spResObj = await _WhatsappServices.getWhatsappCredentials(req.userid, "");

                    if (spResObj.Count() > 0)
                    {
                        var spResObj1 = spResObj.First();

                        if (spResObj1.Id == "Y")
                        {
                            var utilFunction2 = new WhatsappUtils();
                            var sendGridToken = spResObj1.token;

                            if (spMediaObj1.media_url.EndsWith(".mp4"))
                            {
                                var requestUrlMeta = "https://graph.facebook.com/v20.0/" + spResObj1.phone_no_id + "/messages";

                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " SEND MEDIA UPLOAD META RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + requestUrlMeta);

                                var metaRequest = new SendMediaMetaRequest
                                {
                                    messaging_product = "whatsapp",
                                    recipient_type = "individual",
                                    to = req.mobile,
                                    type = "video",
                                    video = new SendVideoMeta
                                    {
                                        caption = req.message,
                                        id = spMediaObj1.meta_id
                                    }
                                };

                                string payload = JsonConvert.SerializeObject(metaRequest);
                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " SEND RECEIPT RECEIPT UPLOAD RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + payload);

                                var apiResponseMeta = utilFunction2.sendMessage(requestUrlMeta, sendGridToken, payload);

                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " SEND MEDIA RESPONSE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponseMeta);


                                response.ResponseCode = "00";
                                response.ResponseMessage = "Video Sent Successfully";
                                response.Data = apiResponseMeta;

                                try
                                {
                                    var saveConversationDbResponse = await _WhatsappServices.insertWhatsappConversationV3(spResObj1.phone_no_id, req.mobile, spMediaObj1.media_url, "" /* responseObj.messages[0].id */, "1", "video", "");

                                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " SAVE CONVERSATION SEND MEDIA " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(saveConversationDbResponse));
                                }
                                catch (Exception ex2)
                                {
                                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " EXCEPTION SEND MEDIA " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex2.ToString()));
                                }
                            }
                            else if (spMediaObj1.media_url.EndsWith(".pdf"))
                            {
                                var requestUrlMeta = "https://graph.facebook.com/v20.0/" + spResObj1.phone_no_id + "/messages";

                                var metaRequest = new SendMediaMetaRequest
                                {
                                    messaging_product = "whatsapp",
                                    recipient_type = "individual",
                                    to = req.mobile,
                                    type = "document",
                                    document = new SendDocumentMeta
                                    {
                                        filename = req.message,
                                        link = spMediaObj1.media_url
                                    }
                                };
                                string payload = JsonConvert.SerializeObject(metaRequest);
                                var apiResponseMeta = utilFunction2.sendMessage(requestUrlMeta, sendGridToken, payload);
                                response.ResponseCode = "00";
                                response.ResponseMessage = "Document Sent Successfully";
                                response.Data = apiResponseMeta;

                                try
                                {
                                    var saveConversationDbResponse = await _WhatsappServices.insertWhatsappConversationV3(spResObj1.phone_no_id, req.mobile, spMediaObj1.media_url, "" /* responseObj.messages[0].id */, "1", "document", "");

                                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " SAVE CONVERSATION SEND MEDIA " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(saveConversationDbResponse));
                                }
                                catch (Exception ex2)
                                {
                                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " EXCEPTION SEND MEDIA " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex2.ToString()));
                                }
                            }
                            else if (spMediaObj1.media_url.EndsWith(".png"))
                            {
                                var requestUrlMeta = "https://graph.facebook.com/v20.0/" + spResObj1.phone_no_id + "/messages";

                                var metaRequest = new SendMediaMetaRequest
                                {
                                    messaging_product = "whatsapp",
                                    recipient_type = "individual",
                                    to = req.mobile,
                                    type = "image",
                                    image = new SendImageMeta
                                    {
                                        link = spMediaObj1.media_url,
                                        caption = req.message
                                    }
                                };
                                string payload = JsonConvert.SerializeObject(metaRequest);
                                var apiResponseMeta = utilFunction2.sendMessage(requestUrlMeta, sendGridToken, payload);
                                response.ResponseCode = "00";
                                response.ResponseMessage = "Document Sent Successfully";
                                response.Data = apiResponseMeta;

                                try
                                {
                                    var saveConversationDbResponse = await _WhatsappServices.insertWhatsappConversationV3(spResObj1.phone_no_id, req.mobile, spMediaObj1.media_url, "" /* responseObj.messages[0].id */, "1", "image", "");

                                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " SAVE CONVERSATION SEND MEDIA " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(saveConversationDbResponse));
                                }
                                catch (Exception ex2)
                                {
                                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " EXCEPTION SEND MEDIA " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex2.ToString()));
                                }
                            }

                            return Ok(response);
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
        [Route("getUploadedMedia")]
        public async Task<IActionResult> getUploadedMedia(GetUploadedMediaRequest req)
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

                var spInsertObj = await _WhatsappServices.getUploadedMedia(req.userid, req.page, req.offset);

                if (spInsertObj.Count() > 0)
                {
                    var spInsertObj1 = spInsertObj.ToList();
                    response.ResponseCode = "00";
                    response.ResponseMessage = "SUCCESS";
                    response.Data = spInsertObj1;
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
        [Route("getUploadedMediaDetails")]
        public async Task<IActionResult> getUploadedMediaDetails(GetUploadedMediaDetailsRequest req)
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

                var spInsertObj = await _WhatsappServices.getUploadedMediaById(req.userid, req.mediaId);

                if (spInsertObj.Count() > 0)
                {
                    var spInsertObj1 = spInsertObj.First();
                    response.ResponseCode = "00";
                    response.ResponseMessage = "SUCCESS";
                    response.Data = spInsertObj1;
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
        [Route("whatsappInsights")]
        public async Task<IActionResult> whatsappInsights(WhatsappInsightsRequest req)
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

                UtilFunction utilFunction = new UtilFunction();

                var insights = new WhatsappInsightsResponse
                {
                   amountSpent = "1023.54" ,
                   costPerMessageDelivered = "0.84" ,
                   messagesSent = "2350" ,
                   messagesDelivered = "1960" ,
                   messagesRead = "1248" ,
                   replies = "102" ,
                   chartData = new List<WhatsappInsightsChatDataResponse>()
                   {
                       new WhatsappInsightsChatDataResponse
                       {
                           date = "9th Feb",
                           messagesSent = "0" ,
                           messagesDelivered = "0" ,
                           messagesRead = "0" ,
                           replies = "0" , 
                       },
                       new WhatsappInsightsChatDataResponse
                       {
                           date = "10th Feb",
                           messagesSent = "0" ,
                           messagesDelivered = "0" ,
                           messagesRead = "0" ,
                           replies = "0" ,
                       },
                       new WhatsappInsightsChatDataResponse
                       {
                           date = "11th Feb",
                           messagesSent = "0" ,
                           messagesDelivered = "0" ,
                           messagesRead = "0" ,
                           replies = "0" ,
                       },
                       new WhatsappInsightsChatDataResponse
                       {
                           date = "12th Feb",
                           messagesSent = "50" ,
                           messagesDelivered = "16" ,
                           messagesRead = "12" ,
                           replies = "0" ,
                       },
                       new WhatsappInsightsChatDataResponse
                       {
                           date = "13th Feb",
                           messagesSent = "250" ,
                           messagesDelivered = "160" ,
                           messagesRead = "18" ,
                           replies = "1" ,
                       },
                       new WhatsappInsightsChatDataResponse
                       {
                           date = "14th Feb",
                           messagesSent = "350" ,
                           messagesDelivered = "60" ,
                           messagesRead = "48" ,
                           replies = "2" ,
                       }
                   }
                };

                response.ResponseCode = "00";
                response.ResponseMessage = "Media Uploaded Successfully";
                response.Data = insights;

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
        [Route("getBillingData")]
        public async Task<IActionResult> getBillingData(GetBillingDataRequest req)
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
                        var utilFunction2 = new WhatsappUtils();
                        var sendGridToken = spResObj1.token;

                        DateTime dateTime = DateTime.UtcNow; // Use UTC time
                        long unixTimestamp = ((DateTimeOffset)dateTime).ToUnixTimeSeconds();

                        var requestUrl = "https://graph.facebook.com/v18.0/" + spResObj1.business_acc_id + "/conversation_analytics?metric=conversation_cost_by_category&start=1709534103&end=" + unixTimestamp + "&access_token=" + sendGridToken + "&granularity=DAILY";

                        var analytics = utilFunction2.whatsappTemplates(requestUrl, sendGridToken);

                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " getBillingData " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + analytics);


                        var analyticsData = JsonConvert.DeserializeObject<WhatsappAnalyticsMetaResponse>(analytics);
                        double cost = 0;
                        if (analyticsData.data != null && analyticsData.data.Count() > 0 && analyticsData.data[0].data_points.Count() > 0)
                        {
                            foreach (var d in analyticsData.data[0].data_points)
                            {
                                cost += (d.cost);
                            }
                        }

                        cost = (cost * 1.2);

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

                            double successRate = ((totalMessagesShoot - failed) / totalMessagesShoot) * 100;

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
                                double successRate1 = ((totalMessagesShoot1 - failed1) / totalMessagesShoot1) * 100;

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
                                });
                            }

                            var averageCost = cost / totalMessagesShoot;


                            var insights = new GetBillingDataResponse
                            {
                                totalCost = Convert.ToString(cost),
                                totalMessages = Convert.ToString(totalMessagesShoot),
                                activeCampaigns = Convert.ToString(groupedList.Count()),
                                averageCost = Convert.ToString(averageCost) ,
                                successRate = successRateString,
                                campaignWise = campaignWise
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
        [Route("v1/getBillingData")]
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

                        var requestUrl = "https://graph.facebook.com/v18.0/" + spResObj1.business_acc_id + "/conversation_analytics?metric=conversation_cost_by_category&start=1709534103&end=" + unixTimestamp + "&access_token="+ sendGridToken + "&granularity=DAILY";

                       var analytics = utilFunction2.whatsappTemplates(requestUrl, sendGridToken);

                       // CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Exception getCampaigns " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));


                        var analyticsData = JsonConvert.DeserializeObject<WhatsappAnalyticsMetaResponse>(analytics);
                        double cost = 0;
                        if(analyticsData.data!= null && analyticsData.data.Count() > 0 && analyticsData.data[0].data_points.Count() > 0)
                        {
                            var dataPoints = analyticsData.data[0].data_points.Select(e =>
                            {
                                return new WhatsappAnalyticsMetaDataPoint2
                                {
                                    end = utilFunction.unixToTimeStamp(e.end),
                                    start = utilFunction.unixToTimeStamp(e.start),
                                    conversation = e.conversation,
                                    cost = cost
                                };
                            });
                            
                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " DATA POINTS " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(dataPoints));

                            foreach (var d in analyticsData.data[0].data_points)
                            {
                                cost += (d.cost);
                            }
                        }

                        cost = (cost * 1.2);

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

                            double successRate = ((totalMessagesShoot - failed) / totalMessagesShoot) * 100;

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
                                });
                            }

                            var averageCost = cost / totalMessagesShoot;

                            var insights = new GetBillingDataResponse
                            {
                                totalCost = Convert.ToString(cost),
                                totalMessages = Convert.ToString(totalMessagesShoot),
                                activeCampaigns = Convert.ToString(groupedList.Count()),
                                averageCost = Convert.ToString(averageCost),
                                successRate = successRateString,
                                campaignWise = campaignWise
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
        [Route("v1.0/getParentWallet")]
        public async Task<IActionResult> getParentWallet(GetParentWalletRequest req)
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

                var spResObj = await _WhatsappServices.getParentWallet(req.userid);

                if (spResObj.Count() > 0)
                {

                    var spResObj1 = spResObj.First();
                    response.ResponseCode = "00";
                    response.ResponseMessage = "SUCCESS";
                    response.Data = spResObj1;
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
        [Route("getBillingLedger")]
        public async Task<IActionResult> getBillingLedger(GetBillingLedgerDataRequest req)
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

                var spLedgerObj = await _WhatsappServices.getBillingLedgerV1(req.userid,req.fromDate,req.toDate);

                if (spLedgerObj.Count() > 0)
                {
                    var ledger = spLedgerObj.ToList();
                    response.ResponseCode = "00";
                    response.ResponseMessage = "Ledger Fetched Successfully";
                    response.Data = ledger;
                }

                return Ok(response);
            }
            catch (Exception ex)
            {
                response.ResponseCode = "02";
                response.ResponseMessage = ex.Message;
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Exception GET BILLING LEDGER DATA " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok(response);
        }

        [HttpPost]
        [Route("v1.0/getLanguages")]
        public async Task<IActionResult> getLanguagesV1(GetLanguagesRequest req)
        {
            Response response = new Response { ResponseCode = "01", ResponseMessage = "FAILED" };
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

                var spInsertObj = await _WhatsappServices.getLanguagesV1(req.userid, req.secret);

                if (spInsertObj.Count() > 0)
                {
                    var languages = spInsertObj.ToList();
                    response.ResponseCode = "00";
                    response.ResponseMessage = "SUCCESS";
                    response.Data = languages;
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

    }
}







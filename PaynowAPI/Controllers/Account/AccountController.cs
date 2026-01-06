using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using PaynowAPI.BusinessService.Common;
using PaynowAPI.BusinessService.Interfaces;
using PaynowAPI.Objects.Model;
using System;
using System.Linq;
using System.Threading.Tasks;
using Response = PaynowAPI.Objects.Response.Whatsapp.Response;

using PaynowAPI.Objects.Request.Account;
using PaynowAPI.Objects.Response.Account;

namespace PaynowAPI.Controllers.Email
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        public readonly IAccount _EntitlementServices;
        string controllerName = string.Empty;
        string IpAddress = string.Empty;
        private IHttpContextAccessor _accessor;
        private readonly IOptions<ConfigKeys> _configKeys;

        private string applicationBaseUrl = "https://uat.anlook.com";
        // private string applicationBaseUrl = "https://payin.shreedevs.com";
        // private string applicationBaseUrl = "https://api.prmoto.com";

        public UtilFunction utilFunction = new UtilFunction();
        public AccountController(IAccount NotificationServices, IHttpContextAccessor accessor, IOptions<ConfigKeys> configKeys)
        {
            this._EntitlementServices = NotificationServices;
            this._accessor = accessor;
            this._configKeys = configKeys;
        }


        [HttpPost]
        [Route("v1/facebookSignupOnboardingWebhook")]
        public async Task<IActionResult> facebookOnboardingWebhookV1(FacebookSignupOnboardingWebhookRequest req)
        {
            Response response = new Response { ResponseCode = "01", ResponseMessage = "No Data Found" };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " facebook Signup Onboarding Webhook " + " User ID: " + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + req);



            try
            {

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();

                if (req.userid != null)
                {

                    string ClientId = Request.Headers["Client-Id"];
                    string appId = "801281555533147";

                    if (ClientId == "isancharr")
                    {
                        appId = "1539723816913662";
                    }
                    if (req.data != null)
                    {
                        var authObj = await _EntitlementServices.updateWhatsappCredentials(req.userid, appId, req?.data?.waba_id, "", req?.data?.phone_number_id, "", "1");
                    }
                    else if (req.authResponse != null)
                    {

                        var requestUrl = "https://graph.facebook.com/v21.0/oauth/access_token?client_id=801281555533147&client_secret=fac25814d45933a2bca9b4e939b85c7a&code=" + req.authResponse.code;

                        if (ClientId == "isancharr")
                        {
                            requestUrl = "https://graph.facebook.com/v21.0/oauth/access_token?client_id=1539723816913662&client_secret=74e3f1640a922097f7ba3e6c756ab526&code=" + req.authResponse.code;
                        }

                        WhatsappUtils whatsappUtils = new WhatsappUtils();

                        var apiRes = whatsappUtils.whatsappTemplates(requestUrl, "");

                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " GENERATE ACCESS TOKEN API RESPONSE " + " User ID: " + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiRes);

                        var BusinessInfo = JsonConvert.DeserializeObject<GenerateTokenTechProviderAPIResponse>(apiRes);

                        if (BusinessInfo != null && BusinessInfo.access_token != null && BusinessInfo.access_token.Length > 0)
                        {

                            var authObj = await _EntitlementServices.updateWhatsappCredentials(req.userid, "", "", BusinessInfo?.access_token, "", "", "2");

                            response.Data = BusinessInfo;
                            response.ResponseCode = "00";
                            response.ResponseMessage = "SUCCESS";
                        }

                        var registerUrl = applicationBaseUrl + "/api/Account/v1/facebookRegisterMobileNumber";

                        var registerPayload = JsonConvert.SerializeObject(new FacebookRegisterMobileNumberRequest
                        {
                            userid = req.userid
                        });

                        var registerApiResponse = utilFunction.PostMethod4(requestUrl, "YW5sb29rQGdtYWlsLmNvbTpBbmxvb2tAMTIzNDU=", registerPayload);

                        var spResObj = await _EntitlementServices.getWhatsappCredentials(req.userid, "");

                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " CREDENTIALS LOG " + " User ID: " + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(spResObj));
                    }
                }

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " FETCH SUBSCRIPTION DETAILS " + " User ID: "+ " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));

                return Ok(response);
            }
            catch (Exception ex)
            {
                response.ResponseCode = "02";
                response.ResponseMessage = ex.Message;
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Exception FETCH SUBSCRIPTION DETAILS " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok(response);
        }

        [HttpPost]
        [Route("v2.0/facebookSignupOnboardingWebhook")]
        public async Task<IActionResult> facebookOnboardingWebhookV2(FacebookSignupOnboardingWebhookRequest req)
        {
            Response response = new Response { ResponseCode = "01", ResponseMessage = "No Data Found" };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " facebook Signup Onboarding Webhook " + " User ID: " + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + req);

            try
            {

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();

                if (req.userid != null)
                {

                    string ClientId = Request.Headers["Client-Id"];
                    string appId = "801281555533147";

                    if (ClientId == "isancharr")
                    {
                        appId = "1539723816913662";
                    }
                    if (req.data != null)
                    {
                        var authObj = await _EntitlementServices.updateWhatsappCredentials(req.userid, appId, req?.data?.waba_id, "", req?.data?.phone_number_id, "", "1");
                    }
                    else if (req.authResponse != null)
                    {

                        var requestUrl = "https://graph.facebook.com/v21.0/oauth/access_token?client_id=801281555533147&client_secret=fac25814d45933a2bca9b4e939b85c7a&code=" + req.authResponse.code;

                        if (ClientId == "isancharr")
                        {
                            requestUrl = "https://graph.facebook.com/v21.0/oauth/access_token?client_id=1539723816913662&client_secret=74e3f1640a922097f7ba3e6c756ab526&code=" + req.authResponse.code;
                        }

                        WhatsappUtils whatsappUtils = new WhatsappUtils();

                        var apiRes = whatsappUtils.whatsappTemplates(requestUrl, "");

                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " GENERATE ACCESS TOKEN API RESPONSE " + " User ID: " + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiRes);

                        var BusinessInfo = JsonConvert.DeserializeObject<GenerateTokenTechProviderAPIResponse>(apiRes);

                        if (BusinessInfo != null && BusinessInfo.access_token != null && BusinessInfo.access_token.Length > 0)
                        {

                            var authObj = await _EntitlementServices.updateWhatsappCredentials(req.userid, "", "", BusinessInfo?.access_token, "", "", "2");

                            response.Data = BusinessInfo;
                            response.ResponseCode = "00";
                            response.ResponseMessage = "SUCCESS";
                        }

                        var registerUrl = applicationBaseUrl + "/api/Account/v1/facebookRegisterMobileNumber";

                        var registerPayload = JsonConvert.SerializeObject(new FacebookRegisterMobileNumberRequest
                        {
                            userid = req.userid
                        });

                        var registerApiResponse = utilFunction.PostMethod4(requestUrl, "YW5sb29rQGdtYWlsLmNvbTpBbmxvb2tAMTIzNDU=", registerPayload);

                        var spResObj = await _EntitlementServices.getWhatsappCredentials(req.userid, "");

                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " CREDENTIALS LOG " + " User ID: " + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(spResObj));
                    }
                }

                return Ok(response);
            }
            catch (Exception ex)
            {
                response.ResponseCode = "02";
                response.ResponseMessage = ex.Message;
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Exception FETCH SUBSCRIPTION DETAILS " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok(response);
        }

        [HttpPost]
        [Route("v1/facebookAccountInformation")]
        public async Task<IActionResult> facebookAccountInformationV1(FacebookAccountInformationRequest req)
        {
            Response response = new Response { ResponseCode = "01", ResponseMessage = "Failed" };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();


            try
            {

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                
                var authObj = await _EntitlementServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }
                var clientId = authObj.First().Id.Split("|")[2];



                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " FETCH SUBSCRIPTION DETAILS " + " User ID: " + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));


                var requestUrl = "https://graph.facebook.com/v21.0/506648495869200?fields=id,name,currency,owner_business_info&access_token=" + req.token;

                WhatsappUtils whatsappUtils = new WhatsappUtils();

                var apiRes = whatsappUtils.whatsappTemplates(requestUrl, "");

                var BusinessInfo = JsonConvert.DeserializeObject<FacebookAccountInformationResponse>(apiRes);

                if(BusinessInfo!= null && BusinessInfo.id != null && BusinessInfo.id.Length > 0)
                {
                    response.Data = BusinessInfo;
                    response.ResponseCode = "00";
                    response.ResponseMessage = "SUCCESS";
                }
                else
                {

                }
                
                response.Data = BusinessInfo;
                return Ok(response);
            }
            catch (Exception ex)
            {
                response.ResponseCode = "02";
                response.ResponseMessage = ex.Message;
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Exception FETCH SUBSCRIPTION DETAILS " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok(response);
        }

        [HttpPost]
        [Route("v1/facebookRegisterMobileNumber")]
        public async Task<IActionResult> facebookRegisterMobileNumberV1(FacebookRegisterMobileNumberRequest req)
        {
            Response response = new Response { ResponseCode = "01", ResponseMessage = "Failed" };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();


            try
            {

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();

                var authObj = await _EntitlementServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }
                var clientId = authObj.First().Id.Split("|")[2];

                var spResObj = await _EntitlementServices.getWhatsappCredentials(req.userid, "");

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " FETCH SUBSCRIPTION DETAILS " + " User ID: " + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));

                if(spResObj.Count()>0)
                {
                    var spResObj1 = spResObj.First();

                    var pin = spResObj1.phone_no_id;
                    var TOKEN = spResObj1.token;

                    var requestUrl = "https://graph.facebook.com/v21.0/" + spResObj1.phone_no_id + "/register";

                    UtilFunction utilFunction = new UtilFunction();
                    Random random = new Random();
                    int randomNumber = random.Next(100000, 999999);
                    string otp = randomNumber.ToString();
                    otp = "229815";
                    var payload = JsonConvert.SerializeObject(new FacebookRegisterMobileNumberAPIRequest {
                        pin = otp,
                        messaging_product = "whatsapp",
                       // tier = "prod"
                    });

                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " REQUEST REGISTER MOBILE NUMBER " + " User ID: " + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + payload);


                    var apiRes = utilFunction.PostMethod4(requestUrl, TOKEN, payload);

                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " RESPONSE REGISTER MOBILE NUMBER " + " User ID: " + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiRes);

                    var BusinessInfo = JsonConvert.DeserializeObject<FacebookRegisterMobileNumberAPIResponse>(apiRes);

                    if (BusinessInfo != null && BusinessInfo.success != null && BusinessInfo.success)
                    {
                        response.Data = BusinessInfo;
                        response.ResponseCode = "00";
                        response.ResponseMessage = "Mobile Number Register Successfully";
                    }
                    else
                    {

                    }

                }
                return Ok(response);
            }
            catch (Exception ex)
            {
                response.ResponseCode = "02";
                response.ResponseMessage = ex.Message;
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Exception FETCH SUBSCRIPTION DETAILS " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok(response);
        }

        [HttpPost]
        [Route("v1/facebookSubscribe")]
        public async Task<IActionResult> facebookSubscribeV1(FacebookRegisterMobileNumberRequest req)
        {
            Response response = new Response { ResponseCode = "01", ResponseMessage = "Failed to Subscribe" };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();


            try
            {

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();

                var authObj = await _EntitlementServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }
                var clientId = authObj.First().Id.Split("|")[2];

                var spResObj = await _EntitlementServices.getWhatsappCredentials(req.userid, "");

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " FETCH SUBSCRIPTION DETAILS " + " User ID: " + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.First();

                    var pin = spResObj1.phone_no_id;
                    var TOKEN = spResObj1.token;
                    // https://graph.facebook.com/v22.0/760278420324085/subscribed_apps
                    var requestUrl = "https://graph.facebook.com/v21.0/" + spResObj1.business_acc_id + "/subscribed_apps";

                    UtilFunction utilFunction = new UtilFunction();

                    var apiRes = utilFunction.PostMethod4(requestUrl, TOKEN, "");

                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " RESPONSE REGISTER MOBILE NUMBER " + " User ID: " + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiRes);

                    var BusinessInfo = JsonConvert.DeserializeObject<FacebookRegisterMobileNumberAPIResponse>(apiRes);

                    if (BusinessInfo != null && BusinessInfo.success != null && BusinessInfo.success)
                    {
                        response.Data = BusinessInfo;
                        response.ResponseCode = "00";
                        response.ResponseMessage = "Subscribed Successfully";
                    }
                    else
                    {

                    }

                }
                return Ok(response);
            }
            catch (Exception ex)
            {
                response.ResponseCode = "02";
                response.ResponseMessage = ex.Message;
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Exception FETCH SUBSCRIPTION DETAILS " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok(response);
        }

        [HttpPost]
        [Route("v2.0/facebookRegisterMobileNumber")]
        public async Task<IActionResult> facebookRegisterMobileNumberV2(FacebookRegisterMobileNumberRequestV2 req)
        {
            Response response = new Response { ResponseCode = "01", ResponseMessage = "Failed" };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();


            try
            {

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();

                var authObj = await _EntitlementServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }
                var clientId = authObj.First().Id.Split("|")[2];

                var spResObj = await _EntitlementServices.getWhatsappCredentials(req.userid, "");

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " FETCH SUBSCRIPTION DETAILS " + " User ID: " + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.First();

                    var pin = spResObj1.phone_no_id;
                    var TOKEN = spResObj1.token;

                    var requestUrl = "https://graph.facebook.com/v21.0/" + spResObj1.phone_no_id + "/register";

                    UtilFunction utilFunction = new UtilFunction();

                    var payload = JsonConvert.SerializeObject(new FacebookRegisterMobileNumberAPIRequest
                    {
                        pin = req.pin,
                        messaging_product = "whatsapp",
                        // tier = "prod"
                    });

                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " REQUEST REGISTER MOBILE NUMBER " + " User ID: " + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + payload);


                    var apiRes = utilFunction.PostMethod4(requestUrl, TOKEN, payload);

                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " RESPONSE REGISTER MOBILE NUMBER " + " User ID: " + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiRes);

                    var BusinessInfo = JsonConvert.DeserializeObject<FacebookRegisterMobileNumberAPIResponse>(apiRes);

                    if (BusinessInfo != null && BusinessInfo.success != null && BusinessInfo.success)
                    {
                        response.Data = BusinessInfo;
                        response.ResponseCode = "00";
                        response.ResponseMessage = "Mobile Number Register Successfully";
                    }
                    else
                    {

                    }

                }
                return Ok(response);
            }
            catch (Exception ex)
            {
                response.ResponseCode = "02";
                response.ResponseMessage = ex.Message;
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Exception FETCH SUBSCRIPTION DETAILS " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok(response);
        }

        [HttpPost]
        [Route("v1/facebookDeregisterMobileNumber")]
        public async Task<IActionResult> facebookDeregisterMobileNumberV1(FacebookRegisterMobileNumberRequest req)
        {
            Response response = new Response { ResponseCode = "01", ResponseMessage = "Failed" };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();


            try
            {

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();

                var authObj = await _EntitlementServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }
                var clientId = authObj.First().Id.Split("|")[2];

                var spResObj = await _EntitlementServices.getWhatsappCredentials(req.userid, "");

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " FETCH SUBSCRIPTION DETAILS " + " User ID: " + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.First();

                    var pin = spResObj1.phone_no_id;
                    var TOKEN = spResObj1.token;

                    var requestUrl = "https://graph.facebook.com/v21.0/" + spResObj1.phone_no_id + "/deregister";

                    UtilFunction utilFunction = new UtilFunction();

                    var payload = JsonConvert.SerializeObject(new FacebookRegisterMobileNumberAPIRequest
                    {
                        pin = pin.Substring(0, 10)
                    });

                    var apiRes = utilFunction.PostMethod4(requestUrl, TOKEN, payload);

                    var BusinessInfo = JsonConvert.DeserializeObject<FacebookRegisterMobileNumberAPIResponse>(apiRes);

                    if (BusinessInfo != null && BusinessInfo.success)
                    {
                        response.Data = BusinessInfo;
                        response.ResponseCode = "00";
                        response.ResponseMessage = "Mobile Number Register Successfully";
                    }
                    else
                    {

                    }

                }
                return Ok(response);
            }
            catch (Exception ex)
            {
                response.ResponseCode = "02";
                response.ResponseMessage = ex.Message;
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Exception FETCH SUBSCRIPTION DETAILS " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok(response);
        }


    }
}







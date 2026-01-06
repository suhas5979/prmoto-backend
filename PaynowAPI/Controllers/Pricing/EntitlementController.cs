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
using Response = PaynowAPI.Objects.Response.Whatsapp.Response;
using PaynowAPI.Objects.Response.Campaign;
using PaynowAPI.Objects.Request.Campaign;
using PaynowAPI.Objects.Request.LeadManagement;
using PaynowAPI.Objects.Response.LeadManagement;
using PaynowAPI.Objects.Request.Entitlement;
using PaynowAPI.Objects.Response.Entitlement;
using PaynowAPI.Objects.Request.Razorpay;
using PaynowAPI.Objects.Response.Razorpay;
using PaynowAPI.Objects.Request.Transactions;
using PaynowAPI.Objects.Response.Transactions;

namespace PaynowAPI.Controllers.Email
{
    [Route("api/[controller]")]
    [ApiController]
    public class EntitlementController : ControllerBase
    {
        public readonly IEntitlement _EntitlementServices;
        string controllerName = string.Empty;
        string IpAddress = string.Empty;
        private IHttpContextAccessor _accessor;
        private readonly IOptions<ConfigKeys> _configKeys;

        public UtilFunction utilFunction = new UtilFunction();
        public EntitlementController(IEntitlement NotificationServices, IHttpContextAccessor accessor, IOptions<ConfigKeys> configKeys)
        {
            this._EntitlementServices = NotificationServices;
            this._accessor = accessor;
            this._configKeys = configKeys;
        }


        [HttpPost]
        [Route("fetchSubscriptionDetails")]
        public async Task<IActionResult> fetchSubscriptionDetails(FetchSubscriptionDetailsRequest req)
        {
            Response response = new Response { ResponseCode = "01", ResponseMessage = "No Data Found" };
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

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " FETCH SUBSCRIPTION DETAILS " + " User ID: " + clientId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));

                var spResObj = await _EntitlementServices.checkSubscription(req.userid);

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.First();

                    if (spResObj1.Id == "Y")
                    {
                        var spSubscriptionObj = await _EntitlementServices.getSubscriptionDetails(req.userid);

                        if (spSubscriptionObj.Count() > 0)
                        {
                            var spSubscriptionObj1 = spSubscriptionObj.First();
                            response.ResponseCode = "00";
                            response.ResponseMessage = spResObj1.Message;
                            response.Data = spSubscriptionObj1;
                        }
                        else
                        {
                            response.ResponseCode = "01";
                            response.ResponseMessage = "Details Not Found";
                        }
                    }else if(spResObj1.Id == "E")
                    {
                        response.Data = new FetchSubscriptionDetailsSPResponse
                        {
                            remaining_days = "0",
                        };
                    }
                    else
                    {
                        response.ResponseCode = "03";
                        response.ResponseMessage = spResObj1.Message;

                    }

                }
                else
                {
                    response.ResponseCode = "04";
                    response.ResponseMessage = "No Plan";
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
        [Route("fetchEntitlementDetails")]
        public async Task<IActionResult> fetchEntitlementDetails(FetchEntitlementDetailsRequest req)
        {
            Response response = new Response { ResponseCode = "01", ResponseMessage = "No Data Found" };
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

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " FETCH SUBSCRIPTION DETAILS " + " User ID: " + clientId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));

                var spResObj = await _EntitlementServices.getEntitlementDetails(req.userid,"");

                if (spResObj.Count() > 0)
                {
                    var spResObjList = spResObj.ToList();

                    // var services = new List<GetPricingPlansItem2>();
                    var groupedList = spResObjList.GroupBy(m => m.module_id)
                    .Select(g => new FetchEntitlementDetailsModulesResponse
                    {
                        id = g.First().id,
                        module_desc = g.First().module_desc,
                        module_id = g.First().module_id,
                        module_name = g.First().module_name,
                        services = g.Select(m => new FetchEntitlementDetailsServicesResponse
                        {
                            service_code = m.service_code,
                            service_desc = m.service_desc,
                            service_icon = m.service_icon,
                            service_id = m.service_id,
                            service_name = m.service_name,
                            id = m.id,
                            url = m.url

                        }).ToList()
                    }).ToList();

                    response.ResponseCode = "00";
                    response.ResponseMessage = "Entitlement Fetched Successfully";
                    response.Data = groupedList;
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
        [Route("fetchEntitlementModuleDetails")]
        public async Task<IActionResult> fetchEntitlementModuleDetails(FetchEntitlementDetailsRequest req)
        {
            Response response = new Response { ResponseCode = "01", ResponseMessage = "No Data Found" };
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

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " FETCH SUBSCRIPTION DETAILS " + " User ID: " + clientId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));




                var spEntitlementResObj = await _EntitlementServices.getEntitlementDetails(req.userid,"");


                var modules = new List<FetchEntitlementDetailsGetAllModulesResponse>();
                if (true)
                {
                    var spEntitlementResObjList = spEntitlementResObj.ToList();

                    var spModulesResObj = await _EntitlementServices.getAllModules(req.userid);
                    if (spModulesResObj.Count() > 0)
                    {
                        var spModulesResObjList = spModulesResObj.ToList();

                     

                        foreach(var module in spModulesResObjList)
                        {
                            bool flag = false;
                            foreach(var moduleEntitlement in spEntitlementResObjList)
                            {
                                if (moduleEntitlement.module_id == module.id)
                                {
                                    flag = true;
                                }
                            }
                            if (flag)
                            {
                                modules.Add(new FetchEntitlementDetailsGetAllModulesResponse
                                {
                                    id = module.id,
                                    module_active_icon = module.module_active_icon,
                                    module_desc = module.module_desc,
                                    module_inactive_icon = module.module_inactive_icon,
                                    module_name = module.module_name,
                                    module_selected_icon = module.module_selected_icon,
                                    module_url = module.module_url,
                                    status = "Y"
                                });
                            }
                            else
                            {
                                modules.Add(new FetchEntitlementDetailsGetAllModulesResponse
                                {
                                    id = module.id,
                                    module_active_icon = module.module_active_icon,
                                    module_desc = module.module_desc,
                                    module_inactive_icon = module.module_inactive_icon,
                                    module_name = module.module_name,
                                    module_selected_icon = module.module_selected_icon,
                                    module_url = module.module_url,
                                    status = "N"
                                });
                            }
                          
                        }
                    }

                  



                    response.ResponseCode = "00";
                    response.ResponseMessage = "Entitlement Fetched Successfully";
                    response.Data = modules;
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
        [Route("v1.0/fetchEntitlementModuleDetails")]
        public async Task<IActionResult> fetchEntitlementModuleDetailsV1(FetchEntitlementDetailsRequest req)
        {
            Response response = new Response { ResponseCode = "01", ResponseMessage = "No Data Found" };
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

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " FETCH SUBSCRIPTION DETAILS " + " User ID: " + clientId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));

                var spEntitlementResObj = await _EntitlementServices.getEntitlementDetailsV2(req.userid);


                var modules = new List<FetchEntitlementDetailsGetAllModulesResponseNew>();
                if (spEntitlementResObj.Count()>0)
                {
                    var spEntitlementResObjList = spEntitlementResObj.ToList();

                    FetchEntitlementDetailsV2SPResponse util = new FetchEntitlementDetailsV2SPResponse();

                    var list = util.toEntitleMentResponse(spEntitlementResObjList);


                    response.ResponseCode = "00";
                    response.ResponseMessage = "Entitlement Fetched Successfully";
                    response.Data = list;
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
        [Route("fetchEntitlementServiceDetails")]
        public async Task<IActionResult> fetchEntitlementServiceDetails(FetchEntitlementDetailsRequest2 req)
        {
            Response response = new Response { ResponseCode = "01", ResponseMessage = "No Data Found" };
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

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " FETCH SUBSCRIPTION DETAILS " + " User ID: " + clientId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));




                var spEntitlementResObj = await _EntitlementServices.getEntitlementDetails(req.userid,req.moduleId);


                var modules = new List<FetchEntitlementDetailsGetAllServicesResponse>();
                if (true)
                {
                    var spEntitlementResObjList = spEntitlementResObj.ToList();

                    var spModulesResObj = await _EntitlementServices.getAllServices(req.userid);
                    if (spModulesResObj.Count() > 0)
                    {
                        var spModulesResObjList = spModulesResObj.ToList();

                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Exception FETCH SUBSCRIPTION DETAILS " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(spModulesResObjList));
                        
                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Exception FETCH SUBSCRIPTION DETAILS " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(spEntitlementResObj));

                        foreach (var module in spModulesResObjList)
                        {
                            bool flag = false;
                            bool flag2 = false;
                            foreach (var moduleEntitlement in spEntitlementResObjList)
                            {
                                if (moduleEntitlement.service_id == module.id)
                                {
                                    flag = true;
                                }
                                if (moduleEntitlement.service_id == module.id && moduleEntitlement.module_id == req.moduleId)
                                {
                                    flag2 = true;
                                }
                            }
                            if (flag2)
                            {
                                if (flag)
                                {
                                    modules.Add(new FetchEntitlementDetailsGetAllServicesResponse
                                    {
                                        id = module.id,
                                        service_active_icon = module.service_active_icon,
                                        service_code = module.service_code,
                                        service_desc = module.service_desc,
                                        service_inactive_icon = module.service_inactive_icon,
                                        service_name = module.service_name,
                                        service_selected_icon = module.service_selected_icon,
                                        service_url = module.service_url,
                                        status = "Y"
                                    });
                                }
                                else
                                {
                                    modules.Add(new FetchEntitlementDetailsGetAllServicesResponse
                                    {
                                        id = module.id,
                                        service_active_icon = module.service_active_icon,
                                        service_code = module.service_code,
                                        service_desc = module.service_desc,
                                        service_inactive_icon = module.service_inactive_icon,
                                        service_name = module.service_name,
                                        service_selected_icon = module.service_selected_icon,
                                        service_url = module.service_url,
                                        status = "N"
                                    });
                                }
                            }
                            

                        }


                        /*

                        foreach (var module in spModulesResObjList)
                            {

                            foreach (var moduleEntitlement in spEntitlementResObjList)
                            {
                                if (moduleEntitlement.module_id == req.moduleId) { 

                                    if (moduleEntitlement.service_id == module.id)
                                    {
                                        modules.Add(new FetchEntitlementDetailsGetAllServicesResponse
                                        {
                                            id = module.id,
                                            service_active_icon = module.service_active_icon,
                                            service_code = module.service_code,
                                            service_desc = module.service_desc,
                                            service_inactive_icon = module.service_inactive_icon,
                                            service_name = module.service_name,
                                            service_selected_icon = module.service_selected_icon,
                                            service_url = module.service_url,
                                            status = "Y"
                                        });
                                    }
                                    else
                                    {
                                        modules.Add(new FetchEntitlementDetailsGetAllServicesResponse
                                        {
                                            id = module.id,
                                            service_active_icon = module.service_active_icon,
                                            service_code = module.service_code,
                                            service_desc = module.service_desc,
                                            service_inactive_icon = module.service_inactive_icon,
                                            service_name = module.service_name,
                                            service_selected_icon = module.service_selected_icon,
                                            service_url = module.service_url,
                                            status = "N"
                                        });
                                    }
                                  }
                            }
                        }

                        */
                    }

                    response.ResponseCode = "00";
                    response.ResponseMessage = "Entitlement Fetched Successfully";
                    response.Data = modules;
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
        [Route("buySubscriptionPlan")]
        public async Task<IActionResult> buySubscriptionPlan(BuySubscriptionPlanRequest req)
        {
            Response response = new Response { ResponseCode = "01", ResponseMessage = "No Data Found" };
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

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " BUY Subscription Plan " + " User ID: " + clientId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));

                var spBuySubscriptionResObj = await _EntitlementServices.buySubscriptionPlan(req.userid, req.planid);


                var modules = new List<FetchEntitlementDetailsGetAllServicesResponse>();
                if (spBuySubscriptionResObj.Count() > 0)
                {
                    var spEntitlementResObjList = spBuySubscriptionResObj.First();

                    var paramArr = spEntitlementResObjList.Extra.Split("|");
                    var orderAmount = paramArr[0];
                    var orderId = paramArr[1];
                    var gatewayID = paramArr[2];
                    var gatewayAuth = paramArr[3];
                    var gatewayClientId = paramArr[4];
                    var getLagoPlanId = paramArr[5];
                    var custId = paramArr[6];
                    var subId = paramArr[7];
                    var subName = paramArr[7];

                   

                    if (gatewayID == "RAZORPAY")
                    {

                        var spGeneratePayinLinkResObj = await _EntitlementServices.generatePayinLink(req.userid, orderId, orderAmount , "subscription");

                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "BUY Subscription PlanS " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(spGeneratePayinLinkResObj));


                        if (spGeneratePayinLinkResObj.Count() > 0)
                        {
                            var spGeneratePayinLinkResObj1 = spGeneratePayinLinkResObj.First();

                            if(spGeneratePayinLinkResObj1.Id == "Y")
                            {
                                var paramArr2 = spGeneratePayinLinkResObj1.Extra.Split("|");
                                var refId = paramArr2[0];
                                var provider = paramArr2[1];
                                // var gatewayID = paramArr2[2];

                                if(provider == "RAZORPAY")
                                {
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


                                    response.ResponseCode = "00";
                                    response.ResponseMessage = "PAYMENT LINK GENERATED SUCCESSFULLY";
                                    response.Data = new BuySubscriptionPlanResponse
                                    {
                                        paymentLink = apiResponseDecoded.upiIntent
                                    };
                                }
                                else if(provider == "PHONEPE")
                                {
                                    var requestUrl = "https://bumppy.in/payment_gateway/phonepe_pg/v1/request.php";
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


                                    response.ResponseCode = "00";
                                    response.ResponseMessage = "PAYMENT LINK GENERATED SUCCESSFULLY";
                                    response.Data = new BuySubscriptionPlanResponse
                                    {
                                        paymentLink = apiResponseDecoded.upiIntent
                                    };
                                }
                                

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
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Exception FETCH SUBSCRIPTION DETAILS " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok(response);
        }

        [HttpPost]
        [Route("startTrialPlan")]
        public async Task<IActionResult> startTrialPlan(StartTrialPlanRequest req)
        {
            Response response = new Response { ResponseCode = "01", ResponseMessage = "No Data Found" };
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

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " START TRIAL PLAN " + " User ID: " + clientId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));

                var spBuySubscriptionResObj = await _EntitlementServices.startTrialPlan(req.userid);


                var modules = new List<FetchEntitlementDetailsGetAllServicesResponse>();
                if (spBuySubscriptionResObj.Count() > 0)
                {
                    var spEntitlementResObj1 = spBuySubscriptionResObj.First();

                    if (spEntitlementResObj1.Id == "Y")
                    {
                        response.ResponseCode = "00";

                        if (spEntitlementResObj1.Extra.Contains("|"))
                        {
                            var resParams = spEntitlementResObj1.Extra.Split("|");
                            var purpose = resParams[0];
                            var getLagoPlanId = resParams[1];
                            var subscriptionId = resParams[2];
                            var subscriptionName = resParams[3];
                            var custId = resParams[4];
                            if (purpose == "trial")
                            { 
                                new GetLagoUtility().assignPlanToCustomer(custId, getLagoPlanId, subscriptionId, subscriptionName, "anniversary");
                            }
                        }
                    }
                    response.ResponseMessage = spEntitlementResObj1.Message;
                    response.Data = spEntitlementResObj1;
                }

                return Ok(response);
            }
            catch (Exception ex)
            {
                response.ResponseCode = "02";
                response.ResponseMessage = ex.Message;
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Exception START TRIAL PLAN " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok(response);
        }

        [HttpPost]
        [Route("cancelSubscriptionPlan")]
        public async Task<IActionResult> cancelSubscriptionPlan(CancelSubscriptionPlanRequest req)
        {
            Response response = new Response { ResponseCode = "01", ResponseMessage = "No Data Found" };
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

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " CANCEL SUBSCRIPTION PLAN " + " User ID: " + clientId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));

                var spBuySubscriptionResObj = await _EntitlementServices.cancelSubscriptionPlan(req.userid,req.reason);


                var modules = new List<FetchEntitlementDetailsGetAllServicesResponse>();
                if (spBuySubscriptionResObj.Count() > 0)
                {
                    var spEntitlementResObj1 = spBuySubscriptionResObj.First();

                    if (spEntitlementResObj1.Id == "Y")
                    {
                        response.ResponseCode = "00";
                    }
                    response.ResponseMessage = spEntitlementResObj1.Message;
                    response.Data = spEntitlementResObj1;
                }

                return Ok(response);
            }
            catch (Exception ex)
            {
                response.ResponseCode = "02";
                response.ResponseMessage = ex.Message;
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Exception CANCEL SUBSCRIPTION PLAN " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok(response);
        }

        [HttpPost]
        [Route("upgradeSubscriptionPlan")]
        public async Task<IActionResult> upgradeSubscriptionPlan(UpgradeSubscriptionPlanRequest req)
        {
            Response response = new Response { ResponseCode = "01", ResponseMessage = "No Data Found" };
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

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " BUY Subscription Plan " + " User ID: " + clientId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));

                var spBuySubscriptionResObj = await _EntitlementServices.buySubscriptionPlan(req.userid, req.planId);


                var modules = new List<FetchEntitlementDetailsGetAllServicesResponse>();
                if (spBuySubscriptionResObj.Count() > 0)
                {
                    var spEntitlementResObjList = spBuySubscriptionResObj.First();

                    var paramArr = spEntitlementResObjList.Extra.Split("|");
                    var orderAmount = paramArr[0];
                    var orderId = paramArr[1];
                    var gatewayID = paramArr[2];
                    var gatewayAuth = paramArr[3];
                    var gatewayClientId = paramArr[4];

                    if (gatewayID == "RAZORPAY")
                    {

                        var spGeneratePayinLinkResObj = await _EntitlementServices.generatePayinLink(req.userid, orderId, orderAmount, "subscription");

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


                                response.ResponseCode = "00";
                                response.ResponseMessage = "PAYMENT LINK GENERATED SUCCESSFULLY";
                                response.Data = new BuySubscriptionPlanResponse
                                {
                                    paymentLink = apiResponseDecoded.upiIntent
                                };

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
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Exception FETCH SUBSCRIPTION DETAILS " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok(response);
        }

        [HttpPost]
        [Route("fetchSubscriptionPlans")]
        public async Task<IActionResult> fetchSubscriptionPlans(FetchSubscriptionPlansRequest req)
        {
            Response response = new Response { ResponseCode = "01", ResponseMessage = "No Data Found" };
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

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " CANCEL SUBSCRIPTION PLAN " + " User ID: " + clientId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));

                var spBuySubscriptionPlansResObj = await _EntitlementServices.getPricingPlans(req.userid,req.countryCode);


                var finalPlans = new List<FetchSubscriptionPlansResponse>();
                if (spBuySubscriptionPlansResObj.Count() > 0)
                {

                    var spBuySubscriptionPlansFeaturesResObj = await _EntitlementServices.getPricingPlansFeatures(req.userid,"");
                    var plans = spBuySubscriptionPlansResObj.ToList();
                    var features = spBuySubscriptionPlansFeaturesResObj.ToList();
                    if (spBuySubscriptionPlansFeaturesResObj.Count() > 0)
                    {
                        response.ResponseCode = "00";
                        response.ResponseMessage = "Plans Fetched Successfully";
                    }
                    foreach(var plan in plans)
                    {
                        List<FetchSubscriptionPlansFeatureResponse> planFeatures = new List<FetchSubscriptionPlansFeatureResponse>();
                        foreach (var feature in features)
                        {

                            if (feature.Basic == "Yes" && plan.plan_name == "Basic")
                            {
                                planFeatures.Add(new FetchSubscriptionPlansFeatureResponse { feature_name = feature.key_features, status = "Y" });
                            }else if (feature.Premium == "Yes" && plan.plan_name == "Premium")
                            {
                                planFeatures.Add(new FetchSubscriptionPlansFeatureResponse { feature_name = feature.key_features, status = "Y" });
                            }else if (feature.Standard == "Yes" && plan.plan_name == "Standard")
                            {
                                planFeatures.Add(new FetchSubscriptionPlansFeatureResponse { feature_name = feature.key_features, status = "Y" });
                            }
                            /*
                            else if (feature.Trial == "Yes" && plan.plan_name == "Trial")
                            {
                                planFeatures.Add(new FetchSubscriptionPlansFeatureResponse { feature_name = feature.key_features, status = "Y" });
                            }
                            */
                            else
                            {
                                planFeatures.Add(new FetchSubscriptionPlansFeatureResponse { feature_name = feature.key_features, status = "N" });
                            }

                        }

                        finalPlans.Add(new FetchSubscriptionPlansResponse
                        {
                            features = planFeatures,
                            button_text = plan.button_text,
                            id = plan.id,
                            currency = plan.currency,
                            is_enabled = plan.is_enabled,
                            plan_desc = plan.plan_desc,
                            plan_duration = plan.plan_duration,
                            plan_name = plan.plan_name,
                            plan_price = plan.plan_price,
                            setup_fee = plan.setup_fee,
                            total_price = plan.total_price
                        });
                    }
                }
                response.Data = finalPlans;


                return Ok(response);
            }
            catch (Exception ex)
            {
                response.ResponseCode = "02";
                response.ResponseMessage = ex.Message;
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Exception CANCEL SUBSCRIPTION PLAN " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok(response);
        }

        [HttpPost]
        [Route("fetchAlaCarte")]
        public async Task<IActionResult> fetchAlaCarte(FetchEntitlementDetailsRequest req)
        {
            Response response = new Response { ResponseCode = "01", ResponseMessage = "No Data Found" };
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

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " FETCH SUBSCRIPTION DETAILS " + " User ID: " + clientId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));

                var spResObj = await _EntitlementServices.getAlaCarteServicesItems(req.userid);

                if (spResObj.Count() > 0)
                {
                    var spResObjList = spResObj.ToList();

                    var groupedList = spResObjList.GroupBy(m => m.pk_add_on_module_id)
                    .Select(g => new FetchAlaCarteItemSp2Response
                    {
                        id = g.First().pk_add_on_module_id,
                        add_on_module_name = g.First().add_on_module_name,
                        module_price = g.First().module_price,
                        module_name = g.First().module_name,
                        services = g.Select(m => new FetchAlaCarteItemSp3Response
                        {
                            service_code = m.service_code,
                            service_name = m.service_name,
                            id = m.id,

                        }).ToList()
                    }).ToList();

                    response.ResponseCode = "00";
                    response.ResponseMessage = "A la Carte Fetched Successfully";
                    response.Data = groupedList;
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
        [Route("buyAddOns")]
        public async Task<IActionResult> buyAddOns(BuyAddOnsRequest req)
        {
            Response response = new Response { ResponseCode = "01", ResponseMessage = "No Data Found" };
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

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " BUY Subscription Plan " + " User ID: " + clientId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));

                var spBuySubscriptionResObj = await _EntitlementServices.buyAddOns(req.userid, req.addOns);


                var modules = new List<FetchEntitlementDetailsGetAllServicesResponse>();
                if (spBuySubscriptionResObj.Count() > 0)
                {
                    var spEntitlementResObjList = spBuySubscriptionResObj.First();

                    var paramArr = spEntitlementResObjList.Extra.Split("|");
                    var orderAmount = paramArr[0];
                    var orderId = paramArr[1];
                    var gatewayID = paramArr[2];
                    var gatewayAuth = paramArr[3];
                    var gatewayClientId = paramArr[4];

                    if (gatewayID == "RAZORPAY")
                    {

                        var spGeneratePayinLinkResObj = await _EntitlementServices.generatePayinLink(req.userid, orderId, orderAmount, "add_on_purchase");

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


                                response.ResponseCode = "00";
                                response.ResponseMessage = "PAYMENT LINK GENERATED SUCCESSFULLY";
                                response.Data = new BuySubscriptionPlanResponse
                                {
                                    paymentLink = apiResponseDecoded.upiIntent
                                };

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
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Exception FETCH SUBSCRIPTION DETAILS " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok(response);
        }

        [HttpPost]
        [Route("getAllUserSubscriptions")]
        public async Task<IActionResult> getAllUserSubscriptions(FetchEntitlementDetailsRequest req)
        {
            Response response = new Response { ResponseCode = "01", ResponseMessage = "No Data Found" };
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

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " FETCH SUBSCRIPTION DETAILS " + " User ID: " + clientId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));

                var spResObj = await _EntitlementServices.getAllUserSubscriptions(req.userid);

                if (spResObj.Count() > 0)
                {
                    var spResObjList = spResObj.ToList();

                    response.ResponseCode = "00";
                    response.ResponseMessage = "Subscriptions Fetched Successfully";
                    response.Data = spResObjList;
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







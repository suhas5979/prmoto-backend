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
using PaynowAPI.BusinessService.Interfaces.Order;
using PaynowAPI.Objects.Request.Order;
using PaynowAPI.Objects.Response.Order;
using PaynowAPI.Objects.Request.PayPal;
using PaynowAPI.Objects.Response.PayPal;
using PaynowAPI.Objects.Response.Razorpay;
using PaynowAPI.Objects.Request.Razorpay;
using PaynowAPI.Objects.Request.Transactions;
using PaynowAPI.Objects.Response.Transactions;
using PaynowAPI.Objects.Request.Doordash;
// using PaynowAPI.Objects.Response.Doordash;

namespace PaynowAPI.Controllers.Doordash
{
    [Route("api/[controller]")]
    [ApiController]
    public class DoordashController : ControllerBase
    {
        public readonly IDoordash _DoordashServices;
        string controllerName = string.Empty;
        string IpAddress = string.Empty;
        private IHttpContextAccessor _accessor;
        private readonly IOptions<ConfigKeys> _configKeys;

        public UtilFunction utilFunction = new UtilFunction();
        public DoordashController(IDoordash UserServices, IHttpContextAccessor accessor, IOptions<ConfigKeys> configKeys)
        {
            this._DoordashServices = UserServices;
            this._accessor = accessor;
            this._configKeys = configKeys;
        }


        [HttpPost]
        [Route("createStore")]
        public async Task<IActionResult> createStore(CreateStoreRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Delivery Person Assignment Failed", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
            try
            {

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _DoordashServices.authorization(authHeader, IpAddress);

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " DELIVERY ASSIGNMENT REQUEST " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(authObj));

                /*
                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];

                */

                var spBusinessObj = await _DoordashServices.getBusinessInfo(req.userid);

                if (spBusinessObj.Count() > 0)
                {
                    var spBusinessObj1 = spBusinessObj.First();

                    var apiRequest = new CreateStoreAPIRequest
                    {
                        external_store_id = req.userid,
                        address = req.storeAddress,
                        name = req.storeName,
                        phone_number = req.phoneNumber
                    };

                    var token = new DoordashUtil().generateToken();

                    string requestUrl = "https://openapi.doordash.com/developer/v1/businesses/A1001/stores";
                    // string requestUrl = "https://openapi.doordash.com/drive/v2/quotes/" + "D1007" + "/accept";

                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " EXCEPTION DELIVERY ASSIGNMENT " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(apiRequest));

                    var payload = JsonConvert.SerializeObject(apiRequest);
                    var apiResponse = new DoordashUtil().PostMethod1(requestUrl, token, payload);
                    var apiResponseDecoded = JsonConvert.DeserializeObject<Objects.Response.Doordash.CreateQuoteResponse>(apiResponse);

                    response.Response = apiResponseDecoded;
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
        [Route("fetchStoreDetails")]
        public async Task<IActionResult> fetchStoreDetails(FetchStoreRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Delivery Person Assignment Failed", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
            try
            {

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _DoordashServices.authorization(authHeader, IpAddress);

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " DELIVERY ASSIGNMENT REQUEST " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(authObj));

                /*
                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];

                */

                var token = new DoordashUtil().generateToken();
                string requestUrl = "https://openapi.doordash.com/developer/v1/businesses/A1001/stores/" + req.userid;
                var apiResponse = new DoordashUtil().GetMethod(requestUrl, token);
                var apiResponseDecoded = JsonConvert.DeserializeObject<Objects.Response.Doordash.GetStoreDetailsResponse>(apiResponse);

                response.Response = apiResponseDecoded;
                response.ResponseCode = "00";
                response.ResponseMessage = "SUCCESS";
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
        [Route("fetchStoreList")]
        public async Task<IActionResult> fetchStoreList(FetchStoreListRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Delivery Person Assignment Failed", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
            try
            {

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _DoordashServices.authorization(authHeader, IpAddress);

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " DELIVERY ASSIGNMENT REQUEST " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(authObj));

                /*
                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];

                */
                var businessId = "A1001";
                var token = new DoordashUtil().generateToken();
                string requestUrl = "https://openapi.doordash.com/developer/v1/businesses/"+businessId+"/stores";
                var apiResponse = new DoordashUtil().GetMethod(requestUrl, token);
                var apiResponseDecoded = JsonConvert.DeserializeObject<Objects.Response.Doordash.GetStoreListResponse>(apiResponse);

                response.Response = apiResponseDecoded;
                response.ResponseCode = "00";
                response.ResponseMessage = "SUCCESS";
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
        [Route("fetchQuote")]
        public async Task<IActionResult> fetchQuote(AssignDeliveryPersonRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Delivery Person Assignment Failed", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
            try
            {

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _DoordashServices.authorization(authHeader, IpAddress);

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " DELIVERY ASSIGNMENT REQUEST " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(authObj));

                /*
                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];

                */

                var spOrderObj = await _DoordashServices.getOrderDetails(req.userid);

                if(spOrderObj.Count() >0)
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

                        // var pickup_address = "901 Market Street 6th Floor San Francisco, CA 94103";

                        // var pickup_business_name = "Anlook "; // 

                        // var pickup_phone_number = "+16505555555";

                        // var pickup_external_business_id = "A1001";
                        // var pickup_external_store_id = "ST1001";

                        // var dropoff_address = "901 Market Street 6th Floor San Francisco, CA 94103";


                        var token = new DoordashUtil().generateToken();

                        response.ResponseMessage = token;

                        // return Ok(response);

                        var createQuoteRequest = new CreateQuoteRequest
                        {
                            external_delivery_id = external_delivery_id,
                            locale = "en-US",
                            order_fulfillment_method = "standard",
                            origin_facility_id = "MERCHANTA-CA-1",
                            pickup_address = pickup_address,
                            pickup_business_name = pickup_business_name,
                            pickup_phone_number = pickup_phone_number,
                            pickup_instructions = "Go to the bar for pick up.",
                            pickup_reference_tag = "Order number 61",
                            pickup_external_business_id = pickup_external_business_id,
                            pickup_external_store_id = pickup_external_store_id,
                            pickup_verification_metadata = new PickupVerificationMetadata
                            {
                                verification_type = "SCAN_BARCODE",
                                verification_code = "12345",
                                verification_format = "CODE_39"
                            },
                            dropoff_address = dropoff_address,
                            dropoff_business_name = "The Avery Condominium",
                            dropoff_location = new DropoffLocation
                            {
                                lat = 123.1312343,
                                lng = -37.2144343
                            },
                            dropoff_phone_number = "+16505555555",
                            dropoff_instructions = "Enter gate code 1234 on the callbox.",
                            dropoff_contact_given_name = "John",
                            dropoff_contact_family_name = "Doe",
                            dropoff_contact_send_notifications = true,
                            dropoff_options = new DropoffOptions
                            {
                                signature = "required",
                                id_verification = "required",
                                proof_of_delivery = "photo_required"
                            },
                            dropoff_address_components = new DropoffAddressComponents
                            {
                                street_address = "901 Market Street",
                                sub_premise = "Apt. 121",
                                city = "San Francisco",
                                state = "CA",
                                zip_code = 94103,
                                country = "US"
                            },
                            dropoff_pin_code_verification_metadata = new DropoffPinCodeVerificationMetadata
                            {
                                pin_code_type = "customer_phone_number",
                                pin_code_value = "1234"
                            },
                            shopping_options = new ShoppingOptions
                            {
                                payment_method = "red_card",
                                payment_barcode = "12345",
                                payment_gift_cards = new List<string> { "123443434", "123443435" },
                                ready_for_pickup_by = DateTime.Parse("2024-10-23T14:20:28Z"),
                                dropoff_contact_loyalty_number = "1234-5678-9876-5432-1"
                            },
                            order_value = 1999,
                            items = new List<Item>
                                {
                                    new Item
                                    {
                                        name = "Mega Bean and Cheese Burrito",
                                        description = "Mega Burrito contains the biggest beans of the land with extra cheese.",
                                        quantity = 2,
                                        external_id = "123-123443434b",
                                        external_instance_id = 12,
                                        volume = 5.3,
                                        weight = 2.8,
                                        length = 2.8,
                                        width = 2.8,
                                        height = 2.8,
                                        price = 1000,
                                        barcode = 12342830041,
                                        adjustment_details = new AdjustmentDetails
                                        {
                                            addition_source = "dasher"
                                        }
                                    }
                                },
                            contactless_dropoff = false,
                            action_if_undeliverable = "return_to_pickup",
                            tip = 599,
                            order_contains = new OrderContains
                            {
                                alcohol = false,
                                pharmacy_items = false,
                                age_restricted_pharmacy_items = false,
                                tobacco = false,
                                hemp = false,
                                otc = false
                            },
                            dasher_allowed_vehicles = new List<string> { "car", "bicycle", "walking" },
                            dropoff_requires_signature = false,
                            dropoff_cash_on_delivery = 1999,
                            order_route_items = new List<string> { "check" }
                        };

                        response.ResponseMessage = token;
                        string requestUrl = "https://openapi.doordash.com/drive/v2/quotes";

                        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " EXCEPTION DELIVERY ASSIGNMENT " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(createQuoteRequest));

                        var payload = JsonConvert.SerializeObject(createQuoteRequest);
                        var apiResponse = new DoordashUtil().PostMethod1(requestUrl, token, payload);
                        var apiResponseDecoded = JsonConvert.DeserializeObject<Objects.Response.Doordash.CreateQuoteResponse>(apiResponse);

                        response.Response = apiResponseDecoded;
                        response.ResponseCode = "00";
                        response.ResponseMessage = "SUCCESS";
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
        [Route("acceptQuote")]
        public async Task<IActionResult> acceptQuote(AcceptQouteRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Delivery Person Assignment Failed", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
            try
            {

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _DoordashServices.authorization(authHeader, IpAddress);

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " DELIVERY ASSIGNMENT REQUEST " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(authObj));

                /*
                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];

                */

                var token = new DoordashUtil().generateToken();

                response.ResponseMessage = token;

                // return Ok(response);

                var apiRequest = new AcceptQouteAPIRequest
                { 
                    tip = 99,
                    dropoff_phone_number = "+16505555555"
                };

                response.ResponseMessage = token;
                // string requestUrl = "https://openapi.doordash.com/drive/v2/quotes";
                string requestUrl = "https://openapi.doordash.com/drive/v2/quotes/"+req.orderId+"/accept";

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " EXCEPTION DELIVERY ASSIGNMENT " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(apiRequest));

                var payload = JsonConvert.SerializeObject(apiRequest);
                var apiResponse = new DoordashUtil().PostMethod1(requestUrl, token, payload);
                var apiResponseDecoded = JsonConvert.DeserializeObject<Objects.Response.Doordash.AcceptQuoteResponse>(apiResponse);

                var updateSPResObj = await _DoordashServices.updateOrderStatus("",req.orderId,"driver_assigned","");

                response.Response = apiResponseDecoded;
                response.ResponseCode = "00";
                response.ResponseMessage = "SUCCESS";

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
        [Route("fetchDeliveryDetails")]
        public async Task<IActionResult> fetchDeliveryDetails(FetchDeliveryStatusRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Delivery Person Assignment Failed", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
            try
            {

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _DoordashServices.authorization(authHeader, IpAddress);

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " DELIVERY ASSIGNMENT REQUEST " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(authObj));

                /*
                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];

                */

                var token = new DoordashUtil().generateToken();
                string requestUrl = "https://openapi.doordash.com/drive/v2/deliveries/" + req.orderId;
                var apiResponse = new DoordashUtil().GetMethod(requestUrl, token);
                var apiResponseDecoded = JsonConvert.DeserializeObject<Objects.Response.Doordash.AcceptQuoteResponse>(apiResponse);

                response.Response = apiResponseDecoded;
                response.ResponseCode = "00";
                response.ResponseMessage = "SUCCESS";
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
        [Route("cancelDelivery")]
        public async Task<IActionResult> cancelDelivery(CancelDeliveryRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Delivery Person Assignment Failed", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
            try
            {

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _DoordashServices.authorization(authHeader, IpAddress);

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " DELIVERY ASSIGNMENT REQUEST " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(authObj));

                /*
                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];

                */

                var token = new DoordashUtil().generateToken();

                response.ResponseMessage = token;

                // return Ok(response);

                var apiRequest = new AcceptQouteRequest
                {
                };

                response.ResponseMessage = token;
                string requestUrl = "https://openapi.doordash.com/drive/v2/deliveries/"+req.deliveryId+"/cancel";
                // string requestUrl = "https://openapi.doordash.com/drive/v2/quotes/" + "D1007" + "/accept";

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " EXCEPTION DELIVERY ASSIGNMENT " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(apiRequest));

                var payload = JsonConvert.SerializeObject(apiRequest);
                var apiResponse = new DoordashUtil().PutMethod(requestUrl, token, payload);
                var apiResponseDecoded = JsonConvert.DeserializeObject<Objects.Response.Doordash.CreateQuoteResponse>(apiResponse);

                response.Response = apiResponseDecoded;
                response.ResponseCode = "00";
                response.ResponseMessage = "SUCCESS";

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
        [Route("v1/webhook")]
        public async Task<IActionResult> deliveryWebhook(DoordashDeliveryWebhook req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Delivery Person Assignment Failed", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
            try
            {

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _DoordashServices.authorization(authHeader, IpAddress);

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " DELIVERY ASSIGNMENT REQUEST " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(authObj));

                /*
                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];

                */

                var updateSpObj = await _DoordashServices.updateDeliveryStatus("doordash", req.external_delivery_id,req.event_name);

                response.Response = "";
                response.ResponseCode = "00";
                response.ResponseMessage = "SUCCESS";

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







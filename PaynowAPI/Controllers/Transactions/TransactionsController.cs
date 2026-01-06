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
using PaynowAPI.BusinessService.Interfaces.Order;
using PaynowAPI.Objects.Request.Transactions;
using PaynowAPI.BusinessService.Interfaces.Transactions;
using PaynowAPI.Objects.Response.PaymentRes;
using PaynowAPI.Objects.Request.Admin;
using PaynowAPI.Objects.Request.Order;
using PaynowAPI.Objects.Response.Order;
using PaynowAPI.Objects.Response.Transactions;

namespace PaynowAPI.Controllers.Email
{
    [Route("api/[controller]")]
    [ApiController]
    public class TransactionsController : ControllerBase
    {
        public readonly ITransactions _TransactionsServices;
        string controllerName = string.Empty;
        string IpAddress = string.Empty;
        private IHttpContextAccessor _accessor;
        private readonly IOptions<ConfigKeys> _configKeys;

        public UtilFunction utilFunction = new UtilFunction();
        public TransactionsController(ITransactions UserServices, IHttpContextAccessor accessor, IOptions<ConfigKeys> configKeys)
        {
            this._TransactionsServices = UserServices;
            this._accessor = accessor;
            this._configKeys = configKeys;
        }


        [HttpPost]
        [Route("getTransactionsReport")]
        public async Task<IActionResult> getTransactionsReport(GetTransactionsReportRequest req)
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

                var spResObj = await _TransactionsServices.getTransactionReport(req.userid,req.fromDate,req.toDate);

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.ToList();

                    response.ResponseCode = "00";
                    response.ResponseMessage = "Transactions Fetched Successfully";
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
        [Route("v1.0/getTransactionsReport")]
        public async Task<IActionResult> getTransactionsReportV1(GetTransactionsReportV1Request req)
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

                var spResObj = await _TransactionsServices.getTransactionReportV1(req.userid, req.fromDate, req.toDate,req.paymentMode);

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.ToList();

                    response.ResponseCode = "00";
                    response.ResponseMessage = "Transactions Fetched Successfully";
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
        [Route("v1.0/getTransactionsAnalytics")]
        public async Task<IActionResult> getTransactionsAnalyticsV1(GetTransactionsAnalyticsRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "No Data Found", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {
                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " getTransactionsReport " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                var userName = User.Identity?.Name;

                var spResObj = await _TransactionsServices.getTransactionAnalyticsV1(req.userid, req.fromDate, req.toDate);

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.First();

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
                var authObj = await _TransactionsServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];


                var spResObj = await _TransactionsServices.getProcessedSettlementsV1(req.userid, req.fromDate, req.toDate);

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



        [HttpPost]
        [Route("getWalletDetails")]
        public async Task<IActionResult> getWalletDetails(GetWalletDetailsRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Details Not Found", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {
                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " getWalletDetails " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                var userName = User.Identity?.Name;

                var spResObj = await _TransactionsServices.getWalletDetails(req.userid);

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.First();

                    response.ResponseCode = "00";
                    response.ResponseMessage = "Wallet Details Fetched Successfully";
                    response.Response = spResObj1;

                }
                return Ok(response);
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " getWalletDetails " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                response.ResponseMessage = ex.Message;

            }
            return Ok(response);
        }

        [HttpPost]
        [Route("getSettlementAccountList")]
        public async Task<IActionResult> getSettlementAccountList(GetWalletDetailsRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Details Not Found", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {
                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " getWalletDetails " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                var userName = User.Identity?.Name;

                var spResObj = await _TransactionsServices.getAllSettlementBankAccounts(req.userid);

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.ToList();

                    response.ResponseCode = "00";
                    response.ResponseMessage = "Bank Accounts Fetched Successfully";
                    response.Response = spResObj1;

                }
                return Ok(response);
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " getWalletDetails " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                response.ResponseMessage = ex.Message;

            }
            return Ok(response);
        }

        [HttpPost]
        [Route("addSettlementAccount")]
        public async Task<IActionResult> addSettlementAccount(AddSettlementBankAccountRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Bank add Failed", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {
                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " addSettlementAccount " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                var userName = User.Identity?.Name;

                var spResObj = await _TransactionsServices.addSettlementBankAccount(req.userid,req.account,req.ifsc,req.bankName,req.bankHolderName);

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
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " addSettlementAccount " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                response.ResponseMessage = ex.Message;

            }
            return Ok(response);
        }

        [HttpPost]
        [Route("payinWebhook")]
        public async Task<IActionResult> payinWebhook(PayinWebhookRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "00", ResponseMessage = "Success", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {
                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " addSettlementAccount " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                var userName = User.Identity?.Name;

                var spResObj = await _TransactionsServices.updatePayinLink(req.refId, Convert.ToString(req.txnStatus), req.amount, req.upiTxnId, req.custRef);

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " PAYIN WEBHOOK UPDATE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(spResObj));


                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.First();

                    if (spResObj1.Extra.Contains("|"))
                    {
                        var resParams = spResObj1.Extra.Split("|");
                        var purpose = resParams[0];
                        var getLagoPlanId = resParams[1];
                        var subscriptionId = resParams[2];
                        var subscriptionName = resParams[3];
                        var custId = resParams[4];
                        if (purpose == "subscription")
                        {
                            new GetLagoUtility().assignPlanToCustomer(custId, getLagoPlanId, subscriptionId, subscriptionName, "anniversary");
                        }
                    }
                }

                return Ok(response);
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " addSettlementAccount " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                response.ResponseMessage = ex.Message;

            }
            return Ok(response);
        }

        [HttpPost]
        [Route("v1/paypalWebhook")]
        public async Task<IActionResult> paypalWebhookV1(PaypalWebhookV1Request req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "00", ResponseMessage = "Success", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {
                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " addSettlementAccount " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                var userName = User.Identity?.Name;

                var spResObj = await _TransactionsServices.updatePayinLink("", Convert.ToString(""), "", "", "");

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " PAYIN WEBHOOK UPDATE " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(spResObj));


                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.First();

                    if (spResObj1.Extra.Contains("|"))
                    {
                        var resParams = spResObj1.Extra.Split("|");
                        var purpose = resParams[0];
                        var getLagoPlanId = resParams[1];
                        var subscriptionId = resParams[2];
                        var subscriptionName = resParams[3];
                        var custId = resParams[4];
                        if (purpose == "subscription")
                        {
                            new GetLagoUtility().assignPlanToCustomer(custId, getLagoPlanId, subscriptionId, subscriptionName, "anniversary");
                        }
                    }
                }

                return Ok(response);
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " addSettlementAccount " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                response.ResponseMessage = ex.Message;

            }
            return Ok(response);
        }

        [HttpPost]
        [Route("getAllPayouts")]
        public async Task<IActionResult> getAllPayouts(GetAllPayoutsRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Details Not Found", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {
                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " getWalletDetails " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                var userName = User.Identity?.Name;

                var spResObj = await _TransactionsServices.getAllPayouts(req.userid,req.fromDate,req.toDate);

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.ToList();

                    response.ResponseCode = "00";
                    response.ResponseMessage = "Payouts Fetched Successfully";
                    response.Response = spResObj1;

                }
                return Ok(response);
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " getWalletDetails " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                response.ResponseMessage = ex.Message;

            }
            return Ok(response);
        }

        [HttpPost]
        [Route("v1.0/getUpiReportPaynnow")]
        public async Task<IActionResult> getUpiReportPaynnowV1(GetAllPayoutsRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Details Not Found", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {
                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));

                var userName = User.Identity?.Name;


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
                        fromDate = req.fromDate,
                        toDate = req.toDate,
                        ttype = "8"

                    };

                    string jsonPayloadForVirtual = JsonConvert.SerializeObject(reqBodyVirtual);

                    string jsonResponseForVirtual = utilFunction.PostMethod1(requestUrlVirtual, apiResponse.accessToken, jsonPayloadForVirtual);

                    var apiResponseForVirtual = JsonConvert.DeserializeObject<List<GetUpiReportAPIResponse>>(jsonResponseForVirtual);

                    if (apiResponseForVirtual != null && apiResponseForVirtual.Count()>0 )
                    {
                        // var link = upiintent;
                        response.ResponseCode = "00";
                        response.ResponseMessage = "SUCCESS";
                        response.Response = apiResponseForVirtual;

                    }
                }

                return Ok(response);
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " getWalletDetails " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                response.ResponseMessage = ex.Message;

            }
            return Ok(response);
        }

        [HttpPost]
        [Route("settlementProccess")]
        public async Task<IActionResult> settlementProccess(SettlementProccessRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Details Not Found", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {
                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " SETTLEMENT " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                var userName = User.Identity?.Name;

                var spResObj = await _TransactionsServices.payoutProcess(req.userid,req.amount,req.mode);

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.ToList()[0];
                    if (spResObj1.Id == "Y")
                    {
                        var extra = spResObj1.Extra;
                        string order = extra.Split("|")[0];
                        string acc = extra.Split("|")[1];
                        string ifsc = extra.Split("|")[2];
                        string txnMode = extra.Split("|")[3];
                        string url = extra.Split("|")[4];
                        string bankName = extra.Split("|")[5];
                        string topupVia = extra.Split("|")[6];

                        var BASIC_AUTH = this._configKeys.Value.BUMPPY_BASIC_AUTH;


                        if (topupVia == "001463400006363")
                        {
                            String RequestedVia = "https://apitranxt.paynnow.com/api/Payments/FundInstanttransfer";

                            PGSettlementV1Request2 aa = new PGSettlementV1Request2();
                            aa.refrenceid = order;
                            aa.customername = bankName;
                            aa.customerMob = "9891167366";
                            aa.amount = Convert.ToDouble(req.amount);
                            aa.bankaccount = acc;
                            aa.bankifsccode = ifsc;
                            aa.transactionType = txnMode;
                            aa.emailid = "admin@bumppy.in";
                            string jsondata_new = JsonConvert.SerializeObject(aa);
                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " SETTLEMENT" + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(jsondata_new));

                            string response2 = new UtilFunction().PostMethod2(RequestedVia, BASIC_AUTH, jsondata_new);
                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " SETTLEMENT" + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(response2));

                            PGSettlementV1PaynnowResponse objrrnew = JsonConvert.DeserializeObject<PGSettlementV1PaynnowResponse>(response2);
                            string status = "N", payuid = "", apiRes = JsonConvert.SerializeObject(objrrnew);
                            if (objrrnew.responseCode == "00")
                            {

                                status = "Y";
                                payuid = objrrnew.instructionIdentification;
                                response.ResponseCode = "00";
                                response.ResponseMessage = "Amount Settled Successfully";
                            }

                           //  await _TransactionsServices.adminVendorTopupUpdate(order, status, payuid, apiRes);


                        }
                        else if (topupVia == "001463400003400")
                        {
                            String RequestedVia = "https://apitranxt.paynnow.com/api/Payments/FundInstanttransferold";

                            PGSettlementV1Request2 aa = new PGSettlementV1Request2();
                            aa.refrenceid = order;
                            aa.customername = bankName;
                            aa.customerMob = "9891167366";
                            aa.amount = Convert.ToDouble(req.amount);
                            aa.bankaccount = acc;
                            aa.bankifsccode = ifsc;
                            aa.transactionType = txnMode;
                            aa.emailid = "admin@bumppy.in";
                            string jsondata_new = JsonConvert.SerializeObject(aa);
                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " SETTLEMENT" + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(jsondata_new));

                            string response2 = new UtilFunction().PostMethod2(RequestedVia, BASIC_AUTH, jsondata_new);
                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " SETTLEMENT" + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(response2));

                            PGSettlementV1PaynnowResponse objrrnew = JsonConvert.DeserializeObject<PGSettlementV1PaynnowResponse>(response2);

                            string status = "N", payuid = "", apiRes = JsonConvert.SerializeObject(objrrnew);
                            if (objrrnew.responseCode == "00")
                            {

                                status = "Y";
                                payuid = objrrnew.instructionIdentification;
                                response.ResponseCode = "00";
                                response.ResponseMessage = "Amount Settled Successfully";
                            }

                            // await _AdminServices.adminVendorTopupUpdate(order, status, payuid, apiRes);
                        }
                        else if (topupVia == "435111000023")
                        {
                            String RequestedVia = "https://apitranxt.paynnow.com/api/Payout/CreateFundTransfer";

                            FundTransferPipe3PaynnowRequest aa = new FundTransferPipe3PaynnowRequest();
                            aa.p6_refrence_id = order;
                            aa.p5_customername = bankName;
                            aa.p8_phoneno = "9891167366";
                            aa.p4_amount = req.amount;
                            aa.p1_Account = acc;
                            aa.p2_ifsccode = ifsc;
                            aa.p3_mode = txnMode;
                            // aa.p3_mode = "IMPS";
                            aa.p7_emailid = "admin@bumppy.in";
                            string jsondata_new = JsonConvert.SerializeObject(aa);
                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " SETTLEMENT" + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(jsondata_new));

                            string response2 = new UtilFunction().PostMethod2(RequestedVia, BASIC_AUTH, jsondata_new);
                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " SETTLEMENT" + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(response2));

                            PGSettlementV1PaynnowResponse objrrnew = JsonConvert.DeserializeObject<PGSettlementV1PaynnowResponse>(response2);

                            string status = "N", payuid = "", apiRes = JsonConvert.SerializeObject(objrrnew);
                            if (objrrnew.responseCode == "00")
                            {

                                status = "Y";
                                payuid = objrrnew.instructionIdentification;
                                response.ResponseCode = "00";
                                response.ResponseMessage = "Amount Settled Successfully";
                            }

                            // await _AdminServices.adminVendorTopupUpdate(order, status, payuid, apiRes);
                        }

                    }
                    else{
                        response.ResponseMessage = spResObj1.Message;
                        response.ResponseCode = "02";
                    }

                }
                return Ok(response);
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " SETTLEMENT " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                response.ResponseMessage = ex.Message;

            }
            return Ok(response);
        }

        [HttpPost]
        [Route("v1.0/refundProccess")]
        public async Task<IActionResult> refundProccess(RefundProccessRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Details Not Found", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {
                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " REFUND " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                var userName = User.Identity?.Name;

                var spResObj = await _TransactionsServices.refundProcess(req.userid, req.amount, req.transactionId);

                if (spResObj.Count() > 0)
                {
                    var spResObj1 = spResObj.ToList()[0];
                    if (spResObj1.Id == "Y")
                    {
                        var extra = spResObj1.Extra;
                        string order = extra.Split("|")[0];
                        string acc = extra.Split("|")[1];
                        string ifsc = extra.Split("|")[2];
                        string txnMode = extra.Split("|")[3];
                        string url = extra.Split("|")[4];
                        string bankName = extra.Split("|")[5];
                        string topupVia = extra.Split("|")[6];

                        var BASIC_AUTH = this._configKeys.Value.BUMPPY_BASIC_AUTH;


                        if (topupVia == "001463400006363")
                        {
                            String RequestedVia = "https://apitranxt.paynnow.com/api/Payments/FundInstanttransfer";

                            PGSettlementV1Request2 aa = new PGSettlementV1Request2();
                            aa.refrenceid = order;
                            aa.customername = bankName;
                            aa.customerMob = "9891167366";
                            aa.amount = Convert.ToDouble(req.amount);
                            aa.bankaccount = acc;
                            aa.bankifsccode = ifsc;
                            aa.transactionType = txnMode;
                            aa.emailid = "admin@bumppy.in";
                            string jsondata_new = JsonConvert.SerializeObject(aa);
                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " REFUND" + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(jsondata_new));

                            string response2 = new UtilFunction().PostMethod2(RequestedVia, BASIC_AUTH, jsondata_new);
                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " REFUND" + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(response2));

                            PGSettlementV1PaynnowResponse objrrnew = JsonConvert.DeserializeObject<PGSettlementV1PaynnowResponse>(response2);
                            string status = "N", payuid = "", apiRes = JsonConvert.SerializeObject(objrrnew);
                            if (objrrnew.responseCode == "00")
                            {

                                status = "Y";
                                payuid = objrrnew.instructionIdentification;
                                response.ResponseCode = "00";
                                response.ResponseMessage = "Amount Settled Successfully";
                            }

                            //  await _TransactionsServices.adminVendorTopupUpdate(order, status, payuid, apiRes);


                        }
                        else if (topupVia == "001463400003400")
                        {
                            String RequestedVia = "https://apitranxt.paynnow.com/api/Payments/FundInstanttransferold";

                            PGSettlementV1Request2 aa = new PGSettlementV1Request2();
                            aa.refrenceid = order;
                            aa.customername = bankName;
                            aa.customerMob = "9891167366";
                            aa.amount = Convert.ToDouble(req.amount);
                            aa.bankaccount = acc;
                            aa.bankifsccode = ifsc;
                            aa.transactionType = txnMode;
                            aa.emailid = "admin@bumppy.in";
                            string jsondata_new = JsonConvert.SerializeObject(aa);
                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " REFUND" + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(jsondata_new));

                            string response2 = new UtilFunction().PostMethod2(RequestedVia, BASIC_AUTH, jsondata_new);
                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " REFUND" + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(response2));

                            PGSettlementV1PaynnowResponse objrrnew = JsonConvert.DeserializeObject<PGSettlementV1PaynnowResponse>(response2);

                            string status = "N", payuid = "", apiRes = JsonConvert.SerializeObject(objrrnew);
                            if (objrrnew.responseCode == "00")
                            {

                                status = "Y";
                                payuid = objrrnew.instructionIdentification;
                                response.ResponseCode = "00";
                                response.ResponseMessage = "Amount Settled Successfully";
                            }

                            // await _AdminServices.adminVendorTopupUpdate(order, status, payuid, apiRes);
                        }
                        else if (topupVia == "435111000023")
                        {
                            String RequestedVia = "https://apitranxt.paynnow.com/api/Payout/CreateFundTransfer";

                            FundTransferPipe3PaynnowRequest aa = new FundTransferPipe3PaynnowRequest();
                            aa.p6_refrence_id = order;
                            aa.p5_customername = bankName;
                            aa.p8_phoneno = "9891167366";
                            aa.p4_amount = req.amount;
                            aa.p1_Account = acc;
                            aa.p2_ifsccode = ifsc;
                            aa.p3_mode = txnMode;
                            // aa.p3_mode = "IMPS";
                            aa.p7_emailid = "admin@bumppy.in";
                            string jsondata_new = JsonConvert.SerializeObject(aa);
                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " REFUND" + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(jsondata_new));

                            string response2 = new UtilFunction().PostMethod2(RequestedVia, BASIC_AUTH, jsondata_new);
                            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " REFUND" + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(response2));

                            PGSettlementV1PaynnowResponse objrrnew = JsonConvert.DeserializeObject<PGSettlementV1PaynnowResponse>(response2);

                            string status = "N", payuid = "", apiRes = JsonConvert.SerializeObject(objrrnew);
                            if (objrrnew.responseCode == "00")
                            {

                                status = "Y";
                                payuid = objrrnew.instructionIdentification;
                                response.ResponseCode = "00";
                                response.ResponseMessage = "Amount Settled Successfully";
                            }

                            // await _AdminServices.adminVendorTopupUpdate(order, status, payuid, apiRes);
                        }

                    }
                    else
                    {
                        response.ResponseMessage = spResObj1.Message;
                        response.ResponseCode = "02";
                    }

                }
                return Ok(response);
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " EXCEPTION REFUND " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                response.ResponseMessage = ex.Message;

            }
            return Ok(response);
        }












    }
}







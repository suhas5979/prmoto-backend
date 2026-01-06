using Newtonsoft.Json;
using PaynowAPI.BusinessService.Common;
using PaynowAPI.Objects.Request.DMT;
using PaynowAPI.Objects.Response.DMT;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text;

namespace PaynowAPI.BusinessService.Logic
{
    public class DMTLogic
    {
       


        public string PostMethod2(string url, string BASIC_AUTH, string jsonPayload)
        {
            string responseString;

            CommonFunction.WriteLog("C:\\RajnishTyagi\\Log\\", "PAYNNOW_SERVER", "PostMethod2" + "  <................>\r\n" + JsonConvert.SerializeObject(jsonPayload));

            try
            {
                string data = jsonPayload;
                System.Net.ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
                WebRequest myReq = WebRequest.Create(url);
                myReq.Method = "POST";
                myReq.ContentLength = data.Length;
                myReq.ContentType = "application/json; charset=UTF-8";

                UTF8Encoding enc = new UTF8Encoding();

                myReq.Headers.Add("Authorization", "Basic " + BASIC_AUTH);

                using (Stream ds = myReq.GetRequestStream())
                {
                    ds.Write(enc.GetBytes(data), 0, data.Length);
                }

                WebResponse wr = myReq.GetResponse();
                Stream receiveStream = wr.GetResponseStream();
                StreamReader reader = new StreamReader(receiveStream, Encoding.UTF8);
                string content = reader.ReadToEnd();
                responseString = content;



                CommonFunction.WriteLog("C:\\RajnishTyagi\\Log\\", "PAYNNOW_SERVER", "PostMethod2" + "  <................>\r\n" + JsonConvert.SerializeObject(responseString));

            }
            catch (Exception ex)
            {
                // objLogic.LogWrite("BUMPPY ERROR  : " + ex.ToString(), "_DIRECT_PAYOUT");
                return ex.Message;
            }
            return responseString;
        }

        public PaynnowCustomerInfo.Root fetchCustomerPaynnow(CheckRemitterDmtRequest req, string AgentPaynnowId, string BASIC_AUTH)
        {
            PaynnowCustomerInfo.Root objUva = new PaynnowCustomerInfo.Root();
            try
            {
                var paynnownew = "https://apitranxt.paynnow.com/";
                var RequestedVia = paynnownew + "api/Customer/FetchCustomer";

                String payload = "{\"customerMob\":\"" + req.mobile + "\",\"agentId\":\"" + AgentPaynnowId + "\",\"isOTPValidated\":\"0\"}";

                string response = PostMethod2(RequestedVia, BASIC_AUTH, payload);

                //    LogWrite("UVA getUvaremitterName Response - " + response, "_DMT_REQUEST");
                objUva = JsonConvert.DeserializeObject<PaynnowCustomerInfo.Root>(response);
                return objUva;
            }
            catch (Exception ex)
            {
                objUva.responseCode = "1";

                return objUva;

            }
            return objUva;
        }

        public fullkyccustomeradd.CustomerProductModel createBumppyCustomer(CreateRemitterDmtRequest req, string AgentPaynnowId, string BASIC_AUTH, GetPaynnowBasicAuthSPResponse spRes)
        {
            fullkyccustomeradd.CustomerProductModel objTripApi = new fullkyccustomeradd.CustomerProductModel();
           // LogWrite("Request Method - " + objProp.MobileNumber, "_DMT_BUSINESS_LOGIC");
            try
            {

                    // FullkycDLDMT objDB = new FullkycDLDMT();
                    var paynnownew = "https://apitranxt.paynnow.com/";
                    var RequestedVia = paynnownew + "api/Customer/CustomerRequest";

                    String dtbirst = "26/09/1987";
                    string Otp = "111111";
                   // String payload = "{\"agentCode\":\"" + AgentPaynnowId + "\",\"customerId\":\"" + req.mobile + "\",\"name\":\"" + req.remitterName + "\",\"address\":\"Noida,GB Nagar\",\"dateOfBirth\":\"" + dtbirst + "\",\"otp\":\"" + Otp + "\"}";
                    
                String payload = "{\"agentCode\":\"" + AgentPaynnowId + "\",\"customerId\":\"" + req.mobile + "\",\"name\":\"" + req.remitterName + "\",\"address\":\"" + spRes.address + "\",\"city\":\"" + spRes.city + "\",\"district\":\"" + spRes.dist + "\",\"state\":\"" + spRes.state + "\",\"pincode\":\"" + spRes.pincode + "\",\"dateOfBirth\":\"" + spRes.dob + "\",\"otp\":\"" + Otp + "\"}";

                //String jsondata = "{\"agentCode\":\"108257\",\"customerId\":\"" + objProp.MobileNumber + "\",\"name\":\"" + objProp.Name.Replace(" ", "").Trim() + "\",\"dateOfBirth\":\"" + dtbirst + "\",\"Otp\":\"" + objProp.Otp + "\"}";

                //string response = GetMethod(objProp);
                string response = PostMethod2(RequestedVia, BASIC_AUTH, payload);
                    // LogWrite("Customer create response - " + response, "_DMT_BUSINESS_LOGIC");
                    objTripApi = JsonConvert.DeserializeObject<fullkyccustomeradd.CustomerProductModel>(response);
                    // LogWrite("Customer create response 2 - " + response, "_DMT_BUSINESS_LOGIC");
                    return objTripApi;
            }
            catch (Exception ex)
            {
               // objProp.Result = "2"; objProp.CodeError = ex.ToString();
            //    LogWrite(ex.ToString(), "_DMT_BUSINESS_LOGIC");
            }
            return objTripApi;
        }



        public GetPaynnowBeneBankIT.Root getPaynnowBeneficiaryList(GetBeneficiaryListDmtRequest req, string AgentPaynnowId, string BASIC_AUTH)
        {
            GetPaynnowBeneBankIT.Root objCustomer = new GetPaynnowBeneBankIT.Root();
            try
            {
                var paynnownew = "https://apitranxt.paynnow.com/";

                var RequestedVia = paynnownew + "api/Beneficiary/FetchBeneficiary";

                String payload = "{\"customerMob\":\"" + req.mobile + "\",\"agentId\":\"" + AgentPaynnowId + "\"}";

                //string response = GetMethod(objProp);
                string response = PostMethod2(RequestedVia, BASIC_AUTH, payload);
                // LogWrite("BUMPPY getBeneficiaryList Response - " + response, "_DMT_REQUEST");
                if (response != "N")
                {
                    objCustomer = JsonConvert.DeserializeObject<GetPaynnowBeneBankIT.Root>(response.Replace("%20", " "));
                }
                return objCustomer;
            }
            catch (Exception ex)
            {

                objCustomer.responseCode = "404";
                objCustomer.responseMsg = ex.ToString();
                return objCustomer;
            }
        }

        public OTPGenerateResponse.Root PaynnowOTPBeneficiary(AddBeneficiarySendOTPDmtRequest req, string AgentPaynnowId, string BASIC_AUTH)
        {
            OTPGenerateResponse.Root objUva = new OTPGenerateResponse.Root();
            // LogWrite("Request Method - " + objProp.Function, "_DMT_BUSINESS_LOGIC");
            try
            {
                if (req.remitterNumber != "" && req.bankId != "")
                {
                    // FullkycDLDMT objDL = new FullkycDLDMT();
                    //objProp.Result = objDL.getPayTMIFSC(objProp);
                    if (req.ifscCode != "")
                    {
                        var paynnownew = "https://apitranxt.paynnow.com/";

                        var RequestedVia = paynnownew + "api/Beneficiary/GenerateBenAddOTP";

                        // LogWrite(objProp.RequestedVia.ToString(), "_ADD_BENE");

                        //String jsondata = "{\"agentCode\":\"9891167366\",\"customerId\":\"" + objProp.MobileNumber + "\",\"recipientName\":\"" + Uri.UnescapeDataString(objProp.BeneficiaryName.Replace(" ", "").Replace("&", "")) + "\",\"bankName\":\"" + objProp.BankId + "\",\"ifsc\":\"" + objProp.IfscCode + "\",\"accountNo\":\"" + objProp.BeneAccountNumber + "\",\"mobileNo\":\"" + objProp.MobileNumber.Trim() + "\"}";



                        String payload = "{\"customerMob\":\"" + req.remitterNumber + "\",\"agentId\":\"" + AgentPaynnowId + "\",\"benefAccNo\":\"" + req.accountNumber + "\",\"name\":\"" + Uri.UnescapeDataString(req.beneName) + "\"}";
                       
                        string response = PostMethod2(RequestedVia, BASIC_AUTH, payload);

                        objUva = JsonConvert.DeserializeObject<OTPGenerateResponse.Root>(response);
                        //if (objUva.errorCode == "00")
                        //objDL.paytminsertBeneficiary(objProp, objUva);
                    }
                    return objUva;
                }
                else { 
                }
            }
            catch (Exception ex)
            {
                // objProp.Result = "2"; objProp.CodeError = ex.ToString(); LogWrite(objProp.CodeError, objSv.LogError);
                // objUva.responseCode = "202"; objUva.responseMsg = "failed to Generate OTP";
            }
            return objUva;
        }

        public PaynnowCreateBeneficiary.Root PaynnowaddBeneficiary(AddBeneficiaryDmtRequest req, string AgentPaynnowId, string BASIC_AUTH)
        {
            PaynnowCreateBeneficiary.Root objUva = new PaynnowCreateBeneficiary.Root();
            // LogWrite("Request Method - " + objProp.Function, "_DMT_BUSINESS_LOGIC");
            try
            {
                if (req.remitterNumber != "" && req.bankId != "")
                {
                    // FullkycDLDMT objDL = new FullkycDLDMT();
                    //objProp.Result = objDL.getPayTMIFSC(objProp);
                    if (req.ifscCode != "")
                    {
                        var paynnownew = "https://apitranxt.paynnow.com/";
                        var RequestedVia = paynnownew + "api/Beneficiary/CreateBeneficiary";

                        // LogWrite(objProp.RequestedVia.ToString(), "_ADD_BENE");

                        //String jsondata = "{\"agentCode\":\"9891167366\",\"customerId\":\"" + objProp.MobileNumber + "\",\"recipientName\":\"" + Uri.UnescapeDataString(objProp.BeneficiaryName.Replace(" ", "").Replace("&", "")) + "\",\"bankName\":\"" + objProp.BankId + "\",\"ifsc\":\"" + objProp.IfscCode + "\",\"accountNo\":\"" + objProp.BeneAccountNumber + "\",\"mobileNo\":\"" + objProp.MobileNumber.Trim() + "\"}";

                        //Random _random = new Random();
                        //int numm = _random.Next(100000, 1000000);

                        //String jsondata_paynnow = "{\"txnId\":\"" + numm + "\",\"customerMob\":\"" + objProp.MobileNumber + "\",\"partnerId\":\"1605\",\"agentId\":\"101\",\"channel\":\"1\",\"benefAccNo\":\"" + objProp.BeneAccountNumber + "\",\"name\":\"" + Uri.UnescapeDataString(objProp.BeneficiaryName.Replace(" ", "").Replace("&", "")) + "\",\"title\":\"MR\",\"lname\":\"\",\"mname\":\"\",\"benefMob\":\"" + objProp.BeneMobileNumber + "\",\"benefIfscCode\":\"" + objProp.IfscCode + "\",\"productCode\":\"DMT\",\"address1\":\"Delhi Shahdara\",\"pincode\":\"110032\",\"city\":\"delhi\",\"country\":\"IN\",\"hashKey\":\"\",\"otp\":\"" + objProp.Isverified + "\"}";

                        //String jsondata_paynnow = "{\"customerMob\":\"" + objProp.MobileNumber + "\",\"agentId\":\"" + WEBAGENTID + "\",\"channel\":\"1\",\"benefAccNo\":\"" + objProp.BeneAccountNumber + "\",\"name\":\"" + Uri.UnescapeDataString(objProp.BeneficiaryName) + "\",\"benefMob\":\"" + objProp.BeneMobileNumber + "\",\"benefIfscCode\":\"" + objProp.IfscCode + "\",\"otp\":\"" + objProp.Isverified + "\"}";

                        String payload = "{\"customerMob\":\"" + req.remitterNumber + "\",\"agentId\":\"" + AgentPaynnowId + "\",\"channel\":\"1\",\"benefAccNo\":\"" + req.accountNumber + "\",\"name\":\"" + Uri.UnescapeDataString(req.beneName) + "\",\"benefMob\":\"" + req.beneNumber + "\",\"benefIfscCode\":\"" + req.ifscCode + "\",\"otp\":\"" + req.otp + "\",\"bankid\":\"" + req.bankId + "\",\"bankname\":\"" + req.bankName + "\"}";


                        //string response = GetMethod(objProp);
                        string response = PostMethod2(RequestedVia, BASIC_AUTH, payload);
                        //LogWrite(response.ToString(), "_ADD_BENE");
                        objUva = JsonConvert.DeserializeObject<PaynnowCreateBeneficiary.Root>(response);
                        //if (objUva.errorCode == "00")
                       // objDL.paynnowinsertBeneficiary(objProp, objUva);
                    }


                    return objUva;
                }
            }
            catch (Exception ex)
            {
               // objProp.Result = "2"; objProp.CodeError = ex.ToString(); LogWrite(objProp.CodeError, objSv.LogError);
                // objUva.responseCode = "202"; objUva.responseMsg = "fail to add beneficiary";
            }
            return objUva;
        }

        public PaynnowFundTransaction.Root verifyBeneficiaryMainDmt(VerifyAccountDmtRequest req, string AgentPaynnowId, string BASIC_AUTH)
        {
            PaynnowFundTransaction.Root objUva = new PaynnowFundTransaction.Root();
            try
            {
                string timezone = DateTime.UtcNow.ToString("o");

                var transferamount = Convert.ToDecimal("1");
                transferamount = decimal.Round(transferamount, 1, MidpointRounding.AwayFromZero);

                var paynnownew = "https://apitranxt.paynnow.com/";

                var RequestedVia = paynnownew + "api/Transactions/FundTransfer1";

                var txnType = "IMPS";
                string payload = "{\"customerMob\":\"" + req.remitterNumber.ToString().Trim() + "\",\"agentId\":\"" + AgentPaynnowId + "\",\"paymentMode\":\"" + txnType + "\",\"amount\":\"1.0\",\"beneAccountNo\":\"" + req.accountno + "\",\"beneIfsc\":\"" + req.ifsc + "\",\"beneMobileNo\":\"" + req.beneMobile + "\",\"beneName\":\"" + req.beneName + "\"}";

                string json = PostMethod2(RequestedVia, BASIC_AUTH, payload);


                objUva = JsonConvert.DeserializeObject<PaynnowFundTransaction.Root>(json);

                return objUva;
            }
            catch (Exception ex)
            {
                objUva.responseCode = "05";
                objUva.responseMsg = ex.Message;
            }
            return objUva;
        }

        public string sendMoneyDmt(string RequestedVia, string payload, string BASIC_AUTH)
        {
            string response = "";
            try
            {
                 response = PostMethod2(RequestedVia, BASIC_AUTH, payload);

            }
            catch (Exception ex)
            {
            }
            return response;
        }

        public BeneficiaryActivationPaynnow BeneficiaryActivation(BeneficiaryActivateDmtRequest req, string AgentPaynnowId, string BASIC_AUTH,string status)
        {
            BeneficiaryActivationPaynnow objUva = new BeneficiaryActivationPaynnow();
            // LogWrite("Request Method - " + objProp.Function, "_DMT_BUSINESS_LOGIC");
            try
            {
                var paynnownew = "https://apitranxt.paynnow.com/";

                var RequestedVia = paynnownew + "api/Beneficiary/BeneficiaryActivation";

                String payload = "{\"customerMob\":\"" + req.remitterNumber + "\",\"agentId\":\"" + AgentPaynnowId + "\",\"status\":\"" + status + "\",\"benefAccNo\":\"" + req.accountNumber + "\",\"benefIfscCode\":\"" + req.ifscCode + "\"}";

                string response = PostMethod2(RequestedVia, BASIC_AUTH, payload);

                objUva = JsonConvert.DeserializeObject<BeneficiaryActivationPaynnow>(response);

                return objUva;
            }
            catch (Exception ex)
            {

            }
            return objUva;
        }

    }
}

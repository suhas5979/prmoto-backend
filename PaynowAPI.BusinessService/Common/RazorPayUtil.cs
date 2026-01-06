using Newtonsoft.Json;
using PaynowAPI.Objects.Request.PaymentReq;
using PaynowAPI.Objects.Response.PaymentRes;
using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.BusinessService.Common
{
    public class RazorPayUtil
    {
        public string createCustomer( FundTransferRazorPayItem spResObj1, FundTransferRazorPayRequest req)
        {
            var BASIC_AUTH = "";

            String RequestedVia = "https://bumppy.in/razorpay/v1/createCustomer.php";

            FundTransferRazorPayRequest4 aa = new FundTransferRazorPayRequest4
            {
                accountName = spResObj1.name,
                contactNumber = spResObj1.acc_no,
                emailId = spResObj1.email,
                dealerId = req.refid

            };
            string jsondata_new = JsonConvert.SerializeObject(aa);
            CommonFunction.WriteLog("C:\\RajnishTyagi\\Log\\", "Razorpay", "fundTransfer" + "  <................>\r\n" + JsonConvert.SerializeObject(jsondata_new));
            string response2 = new UtilFunction().PostMethod2(RequestedVia, BASIC_AUTH, jsondata_new);
            CommonFunction.WriteLog("C:\\RajnishTyagi\\Log\\", "Razorpay", "fundTransfer" + "  <................>\r\n" + JsonConvert.SerializeObject(response2));
            return response2;
        }

        public string createCustomerUpi(UpiSettlementItem spResObj1, FundTransferRazorPayRequest req)
        {
            var BASIC_AUTH = "";

            String RequestedVia = "https://bumppy.in/razorpay/v1/createCustomer.php";

            FundTransferRazorPayRequest4 aa = new FundTransferRazorPayRequest4
            {
                accountName = spResObj1.name,
                contactNumber = spResObj1.acc_no,
                emailId = spResObj1.email,
                dealerId = req.refid

            };
            string jsondata_new = JsonConvert.SerializeObject(aa);
            CommonFunction.WriteLog("C:\\RajnishTyagi\\Log\\", "Razorpay", "fundTransfer" + "  <................>\r\n" + JsonConvert.SerializeObject(jsondata_new));
            string response2 = new UtilFunction().PostMethod2(RequestedVia, BASIC_AUTH, jsondata_new);
            CommonFunction.WriteLog("C:\\RajnishTyagi\\Log\\", "Razorpay", "fundTransfer" + "  <................>\r\n" + JsonConvert.SerializeObject(response2));
            return response2;
        }

        public string addBeneficiary(FundTransferRazorPayItem spResObj1, FundTransferRazorPayRequest req)
        {
            var BASIC_AUTH = "";

            String RequestedVia = "https://bumppy.in/razorpay/v1/addBeneficiary.php";

            FundTransferRazorPayRequest3 aa = new FundTransferRazorPayRequest3
            {
                accountName = req.custName,
                accountNumber = req.accNo,
                contactId = spResObj1.contact_id,
                ifscCode = req.ifsc
            };
            string jsondata_new = JsonConvert.SerializeObject(aa);
            CommonFunction.WriteLog("C:\\RajnishTyagi\\Log\\", "Razorpay", "fundTransfer" + "  <................>\r\n" + JsonConvert.SerializeObject(jsondata_new));
            string response2 = new UtilFunction().PostMethod2(RequestedVia, BASIC_AUTH, jsondata_new);
            CommonFunction.WriteLog("C:\\RajnishTyagi\\Log\\", "Razorpay", "fundTransfer" + "  <................>\r\n" + JsonConvert.SerializeObject(response2));

            return response2;
        }

        public string addBeneficiaryUpi(UpiSettlementItem spResObj1, FundTransferRazorPayRequest req)
        {
            var BASIC_AUTH = "";

            String RequestedVia = "https://bumppy.in/razorpay/v1/addUPIAddress.php";

            FundTransferRazorPayRequest5 aa = new FundTransferRazorPayRequest5
            {
                upiid = req.accNo,
                contactId = spResObj1.contact_id
            };
            string jsondata_new = JsonConvert.SerializeObject(aa);
            CommonFunction.WriteLog("C:\\RajnishTyagi\\Log\\", "Razorpay", "fundTransfer" + "  <................>\r\n" + JsonConvert.SerializeObject(jsondata_new));
            string response2 = new UtilFunction().PostMethod2(RequestedVia, BASIC_AUTH, jsondata_new);
            CommonFunction.WriteLog("C:\\RajnishTyagi\\Log\\", "Razorpay", "fundTransfer" + "  <................>\r\n" + JsonConvert.SerializeObject(response2));

            return response2;
        }

        public string fundTransfer(FundTransferRazorPayItem spResObj1, FundTransferRazorPayRequest req)
        {
            var BASIC_AUTH = "";

            String RequestedVia = "https://bumppy.in/razorpay/v1/payout.php";

            FundTransferRazorPayRequest2 aa = new FundTransferRazorPayRequest2
            {
                accountNumber = req.accNo,
                dealerId = spResObj1.refId,
                fundAccountId = spResObj1.fund_account_id,
                transactionAmount = req.transactionAmount,
                txntMode = req.txntMode
            };
            string jsondata_new = JsonConvert.SerializeObject(aa);
            CommonFunction.WriteLog("C:\\RajnishTyagi\\Log\\", "Razorpay", "fundTransfer" + "  <................>\r\n" + JsonConvert.SerializeObject(jsondata_new));
            string response2 = new UtilFunction().PostMethod2(RequestedVia, BASIC_AUTH, jsondata_new);
            CommonFunction.WriteLog("C:\\RajnishTyagi\\Log\\", "Razorpay", "fundTransfer" + "  <................>\r\n" + JsonConvert.SerializeObject(response2));


            return response2;
        }

        public string fundTransferUpi(UpiSettlementItem spResObj1, FundTransferRazorPayRequest req)
        {
            var BASIC_AUTH = "";

            String RequestedVia = "https://bumppy.in/razorpay/v1/payout.php";

            FundTransferRazorPayRequest2 aa = new FundTransferRazorPayRequest2
            {
                accountNumber = req.accNo,
                dealerId = spResObj1.refId,
                fundAccountId = spResObj1.fund_account_id,
                transactionAmount = req.transactionAmount,
                txntMode = req.txntMode
            };
            string jsondata_new = JsonConvert.SerializeObject(aa);
            CommonFunction.WriteLog("C:\\RajnishTyagi\\Log\\", "Razorpay", "fundTransfer" + "  <................>\r\n" + JsonConvert.SerializeObject(jsondata_new));
            string response2 = new UtilFunction().PostMethod2(RequestedVia, BASIC_AUTH, jsondata_new);
            CommonFunction.WriteLog("C:\\RajnishTyagi\\Log\\", "Razorpay", "fundTransfer" + "  <................>\r\n" + JsonConvert.SerializeObject(response2));


            return response2;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Response.PaymentRes
{
    public class YesBankAepsTransactionEncyptedResponse
    {
        public string status { get; set; }
        public string message { get; set; }
    }

    public class YesBankAepsTransactionEncyptedUpdateSpItem
    {
        public string Id { get; set; }
        public string Message { get; set; }
        public string Extra { get; set; }
    }

    public class YesBankAepsCWTransactionResponse
    {
        public string responseCode { get; set; }
        public string responseMsg { get; set; }
        public string txnId { get; set; }
        public Data data { get; set; }
        public List<ErrorResponse> errorResponse { get; set; }
    }

    public class Data
    {
        public string sorTxnId { get; set; }
        public string txnRespCode { get; set; }
        public string referenceNo { get; set; }
        public string transactionStatus { get; set; }
        public string txnErrorMsg { get; set; }
        public string hmac { get; set; }
        public string txnErrorCode { get; set; }
        public string transactionDate { get; set; }
        public string aadharNo { get; set; }
        public string txnAmount { get; set; }
        public string sysTraceNo { get; set; }
    }

    public class ErrorResponse
    {
        public string errorCode { get; set; }
        public string errorMsg { get; set; }
        public List<object> fieldName { get; set; }
    }



}

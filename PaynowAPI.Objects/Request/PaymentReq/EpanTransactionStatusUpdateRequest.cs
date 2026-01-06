using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.PaymentReq
{
    public class EpanTransactionStatusUpdateRequest
    {
        public string statusCode { get; set; }
        public string message { get; set; }
        public EpanTransactionStatusUpdateItem2 transactions { get; set; }
        public string agentID { get; set; }
        public string txnId { get; set; }
    }
    public class EpanTransactionStatusUpdateItem2
    {
        public string number { get; set; }
        public double amount { get; set; }
        public string ackNo { get; set; }
        public string orderID { get; set; }
        public string txnDate { get; set; }
        public string status { get; set; }
        public string Type { get; set; }
    }
}

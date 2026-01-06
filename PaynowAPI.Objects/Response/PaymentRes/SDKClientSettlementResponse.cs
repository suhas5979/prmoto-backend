using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Response.PaymentRes
{

    public class SDKClientSettlementResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public SDKClientSettlementItem data { get; set; }
    }
    public class SDKClientSettlementItem
    {
        public string id { get; set; }
        public string result { get; set; }
        public string tid { get; set; }
        public string returnid { get; set; }
    }

    public class SDKClientSettlementItem2
    {
        public string id { get; set; }
        public string msg { get; set; }
    }

    public class SDKClientSettlementPaynnowResponse
    {
        public string responseCode { get; set; }
        public string responseMsg { get; set; }
        public string status { get; set; }
        public string transaction_refid { get; set; }
        public string instructionIdentification { get; set; }
        public string amounttransfer { get; set; }
        public string endToEndIdentification { get; set; }

    }
}

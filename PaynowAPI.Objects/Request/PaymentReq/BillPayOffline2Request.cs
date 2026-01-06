using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.PaymentReq
{
    public class BillPayOffline2Request
    {
        public string consumer_no { get; set; }
        public string amount { get; set; }
        public string operatorcode { get; set; }
        public string ebill_type { get; set; }
        public string unique_id { get; set; }
        public string mobile_no { get; set; }
        public string retailer_id { get; set; }
        public string providerId { get; set; }
        public string optional { get; set; }
        public string optional1 { get; set; }
        public string optional2 { get; set; }
        public string optional3 { get; set; }
    }

    public class BillPayOfflineProviderRequest
    {
        public string api_token { get; set; }
        public string user_id { get; set; }
        public string key { get; set; }
        public string amount { get; set; }
        public string providerId { get; set; }
        public string billNumber { get; set; }
        public string uniqueRefId { get; set; }
        public string checksum { get; set; }
        public string optional { get; set; }
        public string customerMobileNumber { get; set; }
        public string field_one { get; set; }
        public string field_two { get; set; }
    }

    public class BillPayOffline2CustomerParams
    {
        public string name { get; set; }
        public string value { get; set; }
    }
}

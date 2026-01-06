using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.PaymentReq
{
    public class CheckStatusBbpsOffline2Request
    {
        public string uniqueRefId { get; set; }
        public string txnDate { get; set; }
    }

    public class CheckStatusBbpsOffline2ProviderRequest
    {
        public string api_token { get; set; }
        public string user_id { get; set; }
        public string key { get; set; }
        public string uniqueRefId { get; set; }
        public string txnDate { get; set; }
    }
}

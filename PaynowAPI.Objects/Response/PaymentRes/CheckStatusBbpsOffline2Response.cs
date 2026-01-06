using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Response.PaymentRes
{
    public class CheckStatusBbpsOffline2Response
    {
        public string message { get; set; }
        public string status { get; set; }
        public string number { get; set; }
        public string amount { get; set; }
        public string txnId { get; set; }
        public string statusDescription { get; set; }
        public string refId { get; set; }
        public string txnTime { get; set; }
    }
}

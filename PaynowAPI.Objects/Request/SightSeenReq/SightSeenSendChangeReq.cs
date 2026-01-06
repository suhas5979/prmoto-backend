using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.SightSeenReq
{
   public class SightSeenSendChangeReq
    {
        public string EndUserIp { get; set; }
        public string TokenId { get; set; }
        public string TraceId { get; set; }
        public string BookingId { get; set; }
        public string RequestType { get; set; }
        public string Remarks { get; set; }
    }
}

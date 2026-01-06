using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.SightSeenReq
{
   public class SightSeenGetBookigDetails
    {
        public int BookingId { get; set; }
        public string EndUserIp { get; set; }
        public string TokenId { get; set; }

    }
}

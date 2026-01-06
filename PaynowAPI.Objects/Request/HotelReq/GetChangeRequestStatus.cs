using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.HotelReq
{
   public class GetChangeRequestStatus
    {
        public int ChangeRequestId { get; set; }
        public string EndUserIp { get; set; }
        public string TokenId { get; set; }
    }
}

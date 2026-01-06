using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.HotelReq
{
  public class SendChangeRequest
    {
        public int RequestType { get; set; }
        public string Remarks { get; set; }
        public int BookingId { get; set; }
        public string EndUserIp { get; set; }
        public string TokenId { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.HotelReq
{
 public  class GetBookingDetailRequest
    {
        public string BookingId { get; set; }
        public string EndUserIp { get; set; }
        public string TokenId { get; set; }
    }
}

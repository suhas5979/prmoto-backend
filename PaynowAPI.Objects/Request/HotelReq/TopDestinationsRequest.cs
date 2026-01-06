using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.HotelReq
{
 public   class TopDestinationsRequest
    {
        public string TokenId { get; set; }
        public string ClientId { get; set; }
        public string EndUserIp { get; set; }
    }
}

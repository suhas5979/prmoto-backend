using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.HotelReq
{
   public class GetTransferStaticDataRequest
    {
        public string CityId { get; set; }
        public string ClientId { get; set; }
        public string EndUserIp { get; set; }
        public string TransferCategoryType { get; set; }
        public string TokenId { get; set; }
    }
}

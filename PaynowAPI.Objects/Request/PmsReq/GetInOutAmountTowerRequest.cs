using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.PmsReq
{
    public class GetInOutAmountTowerRequest
    {
        public string propertyId { get; set; }
        public string towerId { get; set; }
        public string fromdate { get; set; }
        public string todate { get; set; }
    }
}

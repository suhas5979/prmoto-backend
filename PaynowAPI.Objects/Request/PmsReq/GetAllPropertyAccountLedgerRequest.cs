using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.PmsReq
{
     public class GetAllPropertyAccountLedgerRequest
    {
        public string propertyId { get; set; }
        public string towerid { get; set; }
        public string fromDate { get; set; }
        public string toDate { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.SalesReq
{
    public class InsertSalesTrackRequest
    {
        public string userid { get; set; }
        public string latitude { get; set; }
        public string longitude { get; set; }
    }
}

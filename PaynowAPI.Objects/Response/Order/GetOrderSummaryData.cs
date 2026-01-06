using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Response.Order
{
    public class GetOrderSummaryData
    {
        public string ResponseCode { get; set; }
        public string ResponseMessage { get; set; }
        public object Response { get; set; }
        public string fromDate { get; set; }
        public string toDate { get; set; }
        public string totalSummaryAmount { get; set; }
        public object Data2 { get; set; }
        public object pos { get; set; }
        public object whatsapp { get; set; }
    }

}

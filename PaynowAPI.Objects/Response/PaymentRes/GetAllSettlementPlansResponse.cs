using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.PaymentRes
{

    public class GetAllSettlementPlansResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public List<GetAllSettlementPlansItem> data { get; set; }
    }
    public class GetAllSettlementPlansItem
    {
        // id  title    description  hold_period  status 
        [Key]
        public string id { get; set; }
        public string title { get; set; }
        public string description { get; set; }
        public string hold_period { get; set; }
        public string status { get; set; }
        public string charge { get; set; }
    }


}

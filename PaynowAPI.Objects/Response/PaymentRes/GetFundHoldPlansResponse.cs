using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.PaymentRes
{
    public class GetFundHoldPlansResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public List<GetFundHoldPlansItem> data { get; set; }
    }
    public class GetFundHoldPlansItem
    {
        //  id  plan_name      plan_description  hold_duration  status  commission   interest  plan_alias  

        [Key]
        public string id { get; set; }
        public string plan_name { get; set; }
        public string plan_description { get; set; }
        public string hold_duration { get; set; }
        public string status { get; set; }
        public string commission { get; set; }
        public string interest { get; set; }
        public string plan_alias { get; set; }
    }
}

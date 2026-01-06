using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.PaymentRes
{
    public class GetAllFundHoldsResponse 
    { 
        public string status { get; set; }
        public string msg { get; set; }
        public List<GetAllFundHoldsItem> data { get; set; }
    }
    public class GetAllFundHoldsItem
    {
        //  id    rch_amount  rch_indate   start_time   duration  holding_status  user_mobile  user_name  user_code  plan_name      plan_description  hold_duration  commission   interest

        [Key]
        public string id { get; set; }
        public string rch_amount { get; set; }
        public string rch_indate { get; set; }
        public string start_time { get; set; }
        public string duration { get; set; }
        public string holding_status { get; set; }
        public string user_mobile { get; set; }
        public string user_name { get; set; }
        public string user_code { get; set; }
        public string plan_name { get; set; }
        public string plan_description { get; set; }
        public string hold_duration { get; set; }
        public string commission { get; set; }
        public string interest { get; set; }
    }
}

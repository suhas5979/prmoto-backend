using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.SalesRes
{

    public class SalesAppEmployeeListResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public List<SalesAppEmployeeListItem> data { get; set; }
    }
    public class SalesAppEmployeeListItem
    {
        // user_code  user_mobile  user_name          user_type  total_onboarding  today_onboarding  todays_business  total_visit  today_visit
        [Key]
        public string user_code { get; set; }
        public string user_mobile { get; set; }
        public string user_name { get; set; }
        public string user_type { get; set; }
        public string total_onboarding { get; set; }
        public string today_onboarding { get; set; }
        public string todays_business { get; set; }
        public string total_visit { get; set; }
        public string today_visit { get; set; }
    }
}

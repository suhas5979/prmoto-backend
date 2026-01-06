using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.PaymentRes
{
    public class TwoFactorReportResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public List<TwoFactorReportItem> data { get; set; }
    }
    public class TwoFactorReportItem
    {
        [Key]
        public string two_factor_id { get; set; }
        public string fk_user_id { get; set; }
        public string status { get; set; }
        public string datetime { get; set; }
        public string us_code { get; set; }
        public string us_name { get; set; }
        public string us_mobile { get; set; }
       
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.PaymentRes
{
    public class SmsShootResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public List<SmsShootItem> data { get; set; }
    }
    public class SmsShootItem
    {
        [Key]
        public string mobile { get; set; }
    }
}

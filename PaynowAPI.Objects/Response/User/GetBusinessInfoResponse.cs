using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.User
{
    public class GetBusinessInfoResponse
    {
        public string address { get; set; }
        public string phone_no { get; set; }
        [Key]
        public string us_code { get; set; }
        public string organization_name { get; set; }
    }
}

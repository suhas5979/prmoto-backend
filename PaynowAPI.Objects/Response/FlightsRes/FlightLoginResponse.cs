using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.FlightsRes
{
    public class FlightLoginResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public FlightLoginItem data { get; set; }
    }

    public class FlightLoginItem
    {
        [Key]
        public string us_loginid { get; set; }
        public string us_password { get; set; }
        public string us_name { get; set; }
        public string us_email { get; set; }
        public string Id { get; set; }
        public string Message { get; set; }
    }
}

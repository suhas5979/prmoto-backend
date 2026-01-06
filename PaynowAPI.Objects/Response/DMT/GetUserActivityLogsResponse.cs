using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.DMT
{
    public class GetUserActivityLogsResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public List<Item> data { get; set; }
        public class Item
        {
            // id  hashkey             request              ipaddress  latitude  longitude  device  date                 activity                    checksum
            // user_code  user_name                 user_mobile  sales_code  sales_name  sales_mobile
            [Key]
            public string id { get; set; }
            public string hashkey { get; set; }
            public string request { get; set; }
            public string ipaddress { get; set; }
            public string latitude { get; set; }
            public string longitude { get; set; }
            public string device { get; set; }
            public string date { get; set; }
            public string activity { get; set; }
            public string user_code { get; set; }
            public string user_name { get; set; }
            public string user_mobile { get; set; }
            public string sales_code { get; set; }
            public string sales_name { get; set; }
            public string sales_mobile { get; set; }
        }
    }

}

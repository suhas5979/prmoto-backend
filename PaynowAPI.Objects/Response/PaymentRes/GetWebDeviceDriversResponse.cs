using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.PaymentRes
{

    public class GetWebDeviceDriversResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public List<GetWebDeviceDriversItem> data { get; set; }
    }
    public class GetWebDeviceDriversItem
    {
        [Key]
        public string pk_drivers_id { get; set; }
        public string driver_name { get; set; }
        public string device { get; set; }
        public string download_url { get; set; }
        public string version { get; set; }
        public string status { get; set; }
        public string last_updated_on { get; set; }
        public string indate { get; set; }
        public string driver_title { get; set; }
        public string driver_description { get; set; }
    }

}

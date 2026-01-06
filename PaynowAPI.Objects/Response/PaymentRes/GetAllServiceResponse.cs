using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.PaymentRes
{

    public class GetAllServiceResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public List<GetAllServiceItem> data { get; set; }
    }
    public class GetAllServiceItem
    {
        [Key]
        public string service_request_id { get; set; }
        public string date { get; set; }
        public string service_name { get; set; }
        public string status { get; set; }
        public string remark { get; set; }
        public string user_code { get; set; }
        public string user_mobile { get; set; }
        public string user_name { get; set; }

    }
}

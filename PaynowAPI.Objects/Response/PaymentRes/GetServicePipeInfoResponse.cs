using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.PaymentRes
{
    public class GetServicePipeInfoItem
    {
        // id  provider_name  service_name 
        [Key]
        public string id { get; set; }
        public string provider_name { get; set; }
        public string service_name { get; set; }
    }
}

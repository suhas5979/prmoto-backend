using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.PaymentRes
{
    public class GetServicesRequestListResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public List<GetServicesRequestListItem> data { get; set; }
    }
    public class GetServicesRequestListItem
    {
        [Key]
        public string service_id { get; set; }
        public string service_name { get; set; }
        public string status { get; set; }
        public string indate { get; set; }
    }
}

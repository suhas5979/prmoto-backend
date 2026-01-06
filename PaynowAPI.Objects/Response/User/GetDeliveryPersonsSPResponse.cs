using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.User
{
    public class GetDeliveryPersonsSPResponse
    {
        [Key]
        public string id { get; set; }
        public string contact_name { get; set; }
        public string contact_number { get; set; }
        public string location { get; set; }
        public string created_on { get; set; }
        public string status { get; set; }
        public string active_order_count { get; set; }
        
    }
}

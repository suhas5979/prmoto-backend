using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.Whatsapp
{
    public class GetWhastappMessageAnalyticsResponse
    {
        //  id  message_count  contact       status 
        [Key]
        public string id { get; set; }
        public string message_count { get; set; }
        public string contact_number { get; set; }
        public string status { get; set; }
        public string contact_name { get; set; }
    }
}

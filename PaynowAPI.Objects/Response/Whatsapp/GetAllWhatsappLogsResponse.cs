using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.Whatsapp
{
    public class GetAllWhatsappLogsResponse
    {
        [Key]
        public string id { get; set; }
        public string contact { get; set; }
        public string message_id { get; set; }
        public string status { get; set; }
        public string indate { get; set; }
        public string product { get; set; }
        public string category { get; set; }
        public string contact_name { get; set; }
        public string response { get; set; }
        public string error { get; set; }
        public string error_code { get; set; }
        public string message_category { get; set; }
    }

    public class GetAllWhatsappLogsV1Response
    {
        [Key]
        public string id { get; set; }
        public string contact { get; set; }
        public string message_id { get; set; }
        public string status { get; set; }
        public string indate { get; set; }
        public string product { get; set; }
        public string category { get; set; }
        public string contact_name { get; set; }
        public string response { get; set; }
        public string error { get; set; }
        public string error_code { get; set; }
        public string message_category { get; set; }
        public string business_acc_id { get; set; }
        public string phone_no_id { get; set; }
    }
}

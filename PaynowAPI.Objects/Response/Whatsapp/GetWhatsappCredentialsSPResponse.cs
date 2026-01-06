using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.Whatsapp
{
    public class GetWhatsappCredentialsSPResponse
    {

        public string Id { get; set; }
        [Key]
        public string credentials_id { get; set; }
        public string Message { get; set; }
        public string app_id { get; set; }
        public string business_acc_id { get; set; }
        public string token { get; set; }
        public string phone_no_id { get; set; }
        public string status { get; set; }
        public string indate { get; set; }
        public string update { get; set; }
        public string verified { get; set; }
        public string userid { get; set; }
        public string phone_no { get; set; }

    }

    public class GetWhatsappCredentialsV1SPResponse
    {

        public string Id { get; set; }
        [Key]
        public string credentials_id { get; set; }
        public string Message { get; set; }
        public string app_id { get; set; }
        public string business_acc_id { get; set; }
        public string token { get; set; }
        public string phone_no_id { get; set; }
        public string phone_no { get; set; }
        public string status { get; set; }
        public string indate { get; set; }
        public string update { get; set; }
        public string verified { get; set; }
        public string userid { get; set; }

    }

    public class GetWhatsappMobileNumbersResponse
    {
        [Key]
        public string phone_no { get; set; }
        public string phone_no_id { get; set; }
        public string status { get; set; }

    }
}

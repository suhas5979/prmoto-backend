using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.Admin
{
    public class ConfigureWhatsappCredentialsRequest
    {
        public string adminId { get; set; }
        public string latitude { get; set; }
        public string longitude { get; set; }
        public string userid { get; set; }
        public string appId { get; set; }
        public string businessAccId { get; set; }
        public string token { get; set; }
        public string phoneNoId { get; set; }
    }
}

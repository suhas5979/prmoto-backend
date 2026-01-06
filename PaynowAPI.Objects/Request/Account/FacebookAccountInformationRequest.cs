using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.Account
{
    public class FacebookAccountInformationRequest
    {
        public string userid { get; set; }
        public string token { get; set; }
    }

    public class FacebookRegisterMobileNumberRequest
    {
        public string userid { get; set; }
    }
    public class FacebookRegisterMobileNumberRequestV2
    {
        public string userid { get; set; }
        public string pin { get; set; }
    }

    public class FacebookRegisterMobileNumberAPIRequest
    {
        public string pin { get; set; }
       // public string tier { get; set; }
        public string messaging_product { get; set; } = "whatsapp";
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Response.Account
{
    public class FacebookAccountInformationResponse
    {
        public string id { get; set; }
        public string name { get; set; }
        public FacebookAccountInformationOwnerBusinessInfo owner_business_info { get; set; }
    }



    public class FacebookAccountInformationOwnerBusinessInfo
    {
        public string name { get; set; }
        public string id { get; set; }
    }

    public class GenerateTokenTechProviderAPIResponse
    {
        public string access_token { get; set; }
        public string token_type { get; set; }
    }

    public class FacebookRegisterMobileNumberAPIResponse
    {
        public bool success { get; set; }
        public FacebookRegisterMobileNumberAPIError error { get; set; }
    }

    public class FacebookRegisterMobileNumberAPIError
    {
        public string message { get; set; }
        public string type { get; set; }
        public int code { get; set; }
        public int error_subcode { get; set; }
        public string fbtrace_id { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.Account
{
    public class FacebookSignupOnboardingWebhookRequest
    {
        public FacebookSignupOnboardingWebhookData data { get; set; }
        public string type { get; set; }
        public string @event { get; set; }
        public string version { get; set; }
        public FacebookSignupOnboardingWebhookAuthResponse authResponse { get; set; }
        public string status { get; set; }
        public string userid { get; set; }
    }

    public class FacebookSignupOnboardingWebhookData
    {
        public string phone_number_id { get; set; }
        public string waba_id { get; set; }
    }

    public class FacebookSignupOnboardingWebhookAuthResponse
    {
        public object userID { get; set; }
        public object expiresIn { get; set; }
        public string code { get; set; }
    }


}

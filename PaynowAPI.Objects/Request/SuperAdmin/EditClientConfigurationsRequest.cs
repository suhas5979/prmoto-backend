using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.SuperAdmin
{
    public class EditClientConfigurationsRequest
    {
        public string userid { get; set; }
        public string clientId { get; set; }
        public string serverCharges { get; set; }
        public string submissionPercentage { get; set; }
        public string monthlyReccuringCharges { get; set; }
        public string otherCharges { get; set; }
        public string chatsCount { get; set; }
        public string liveChatCharges { get; set; }
        public string accountType { get; set; }
        public string receivedAmount { get; set; }
        public string emailAlertLimit { get; set; }
        public string minBalanceLimit { get; set; }
        public string billedOn { get; set; }
        public string gst { get; set; }
        public string customerId { get; set; }
        public string billingType { get; set; }
        public string marketingPin { get; set; }
        public string utilityPin { get; set; }
        public string authenticationPin { get; set; }
        public string servicePin { get; set; }
        public string feedbackPin { get; set; }
        public string responsePin { get; set; }
        public string remarks { get; set; }
        public string whitelistedAt { get; set; }
    }

    public class GetClientConfigurationsSPResponse
    {

    }
}

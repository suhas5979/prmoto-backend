using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Response.SuperAdmin
{
    public class GetClientConfigurationsResponse
    {
    }

    public class EditClientConfigurationsSPResponse
    {
        public string Id { get; set; }
        public string Message { get; set; }
        public string Extra { get; set; }
    }
    public class GetClientConfigurationsSPResponse
    {
        public string id { get; set; }
        public string fk_user_id { get; set; }
        public string server_charges { get; set; }
        public string submissionPercentage { get; set; }
        public string min_whitelisted_count { get; set; }
        public string monthly_reccuring_charges { get; set; }
        public string other_charges { get; set; }
        public string chats_count { get; set; }
        public string live_chat_charges { get; set; }
        public string account_type { get; set; }
        public string received_amount { get; set; }
        public string email_alert_limit { get; set; }
        public string min_balance_limit { get; set; }
        public string billed_on { get; set; }
        public string gst { get; set; }
        public string customer_id { get; set; }
        public string billing_type { get; set; }
        public string marketing_pin { get; set; }
        public string utility_pin { get; set; }
        public string authentication_pin { get; set; }
        public string service_pin { get; set; }
        public string feedback_pin { get; set; }
        public string response_pin { get; set; }
        public string remarks { get; set; }
    }
}

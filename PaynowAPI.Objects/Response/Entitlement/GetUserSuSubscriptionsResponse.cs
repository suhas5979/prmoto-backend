using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.Entitlement
{
    public class GetUserSuSubscriptionsResponse
    {
    }

    public class GetUserSuSubscriptionsSPResponse
    {
        [Key]
        public string id { get; set; }
        public string invoice_id { get; set; }
        public string? start_date { get; set; }
        public string? end_date { get; set; }
        public string? purchased_on { get; set; }
        public string? expired_on { get; set; }
        public string remaining_days { get; set; }
        public string billing_cycle { get; set; }
        public string subscription_type { get; set; }
        public string payment_status { get; set; }
        public string organization_name { get; set; }
        public string organization_gst { get; set; }
        public string organization_pan { get; set; }
        public string organization_address { get; set; }
        public string plan_name { get; set; }
        public string plan_description { get; set; }
        public string plan_price { get; set; }
        public string setup_fee { get; set; }
        public string plan_gst { get; set; }
        public string grand_total { get; set; }
        public string company_gst { get; set; }
        public string transaction_number { get; set; }
        public string user_mobile { get; set; }
        public string user_email { get; set; }
        public string user_name { get; set; }

   
    }

}

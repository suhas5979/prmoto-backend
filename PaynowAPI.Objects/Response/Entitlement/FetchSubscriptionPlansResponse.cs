using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.Entitlement
{
    public class FetchSubscriptionPlansResponse
    {
        [Key]
        public string id { get; set; }
        public string plan_name { get; set; }
        public string plan_desc { get; set; }
        public string plan_price { get; set; }
        public string plan_duration { get; set; }
        public string setup_fee { get; set; }
        public string currency { get; set; }
        public string button_text { get; set; }
        public string is_enabled { get; set; }
        public string is_setup_fee_applicable { get; set; } = "Y";
        public string total_price { get; set; }
        public List<FetchSubscriptionPlansFeatureResponse> features { get; set; }

    }

    public class FetchSubscriptionPlansFeatureResponse
    {
        [Key]
        public string feature_name { get; set; }
        public string status { get; set; }

    }

    public class FetchSubscriptionPlansSPResponse
    {
        [Key]
        public string id { get; set; }
        public string plan_name { get; set; }
        public string plan_desc { get; set; }
        public string plan_price { get; set; }
        public string plan_duration { get; set; }
        public string setup_fee { get; set; }
        public string currency { get; set; }
        public string button_text { get; set; }
        public string is_enabled { get; set; }
        public string total_price { get; set; }
    }
    public class FetchSubscriptionPlansFeaturesSPResponse
    {
        [Key]
        public string key_features { get; set; }
        // public string Trial { get; set; }
        public string Basic { get; set; }
        public string Standard { get; set; }
        public string Premium { get; set; }
    }
}

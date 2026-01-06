using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Response.Whatsapp
{
    class GetPricingPlansResponse
    {
    }

    public class GetPricingPlansItem
    {
        public string id { get; set; }
        public string feature_name { get; set; }
        public string plan_type { get; set; }
        public string duration { get; set; }
        public string feature_status { get; set; }
        public string remark { get; set; }
        public string description { get; set; }
        public string available { get; set; }
        public string trial_available { get; set; }
        public string indate { get; set; }
        public string status { get; set; }
    }
    public class GetPricingPlansItem2
    {
        public string id { get; set; }
        public string plan_type { get; set; }
        public string duration { get; set; }
        public string trial_available { get; set; }
        public string indate { get; set; }
        public string status { get; set; }
        public List<GetPricingPlansFeature> features { get; set; }
    }
    public class GetPricingPlansFeature
    {
        public string id { get; set; }
        public string feature_name { get; set; }
        public string duration { get; set; }
        public string feature_status { get; set; }
        public string remark { get; set; }
        public string description { get; set; }
        public string available { get; set; }
        public string trial_available { get; set; }
        public string indate { get; set; }
        public string status { get; set; }
    }

}

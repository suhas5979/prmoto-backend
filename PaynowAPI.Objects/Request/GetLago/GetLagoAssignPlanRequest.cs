using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.GetLago
{
    public class GetLagoAssignPlanRequest
    {
        public GetLagoSubscription subscription { get; set; }
    }

    public class GetLagoSubscription
    {
        public string external_customer_id { get; set; }
        public string plan_code { get; set; }
        public string external_id { get; set; }
        public string name { get; set; }
        public DateTime subscription_at { get; set; }
        public string billing_time { get; set; }
    }
}

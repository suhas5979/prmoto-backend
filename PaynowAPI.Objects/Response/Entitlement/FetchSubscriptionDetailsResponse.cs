using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.Entitlement
{
    public class FetchSubscriptionDetailsResponse
    {
        [Key]
        public string Id { get; set; }
        public string Message { get; set; }
        public string Extra { get; set; }
    }

    public class FetchSubscriptionDetailsSPResponse
    {
        //  id  start_date           end_date             fk_plan_id  fk_add_on_id  is_active  purchased_on
        //  expired_on           billing_cycle  remaining_days 
        [Key]
        public string id { get; set; }
        public string start_date { get; set; }
        public string end_date { get; set; }
        public string fk_plan_id { get; set; }
        public string fk_add_on_id { get; set; }
        public string is_active { get; set; }
        public string purchased_on { get; set; }
        public string expired_on { get; set; }
        public string billing_cycle { get; set; }
        public string remaining_days { get; set; }
    }
}

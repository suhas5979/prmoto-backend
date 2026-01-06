using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.Entitlement
{

    public class AssignSubscriptionPlanRequest
    {
        // string custId, string planCode, string subId, string subName ,string billingTime
        public string customerId { get; set; }
        public string planCode { get; set; }
        public string subscriptionId { get; set; }
        public string subscriptionName { get; set; }
        public string billingTime { get; set; }
    }
}

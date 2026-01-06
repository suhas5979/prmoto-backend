using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.Entitlement
{
    public class CancelSubscriptionPlanRequest
    {
        public string userid { get; set; }
        public string reason { get; set; }
    }
}

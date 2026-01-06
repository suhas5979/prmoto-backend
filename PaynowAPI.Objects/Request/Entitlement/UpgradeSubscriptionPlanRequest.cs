using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.Entitlement
{
    public class UpgradeSubscriptionPlanRequest
    {
        public string userid { get; set; }
        public string planId { get; set; }
    }
}

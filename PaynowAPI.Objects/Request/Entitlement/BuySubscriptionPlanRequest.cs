using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.Entitlement
{
    public class BuySubscriptionPlanRequest
    {
        public string userid { get; set; }
        public string planid { get; set; }
        public string latitude { get; set; }
        public string longitude { get; set; }
    }
}

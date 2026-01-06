using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.Entitlement
{
    public class StartTrialPlanRequest
    {
        public string userid { get; set; }
        public string latitude { get; set; }
        public string longitude { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.Entitlement
{
    public class FetchEntitlementDetailsRequest
    {
        public string userid { get; set; }
    }
    public class FetchEntitlementDetailsRequest2
    {
        public string userid { get; set; }
        public string moduleId { get; set; }
    }   
}

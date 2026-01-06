using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.Entitlement
{
    public class FetchSubscriptionPlansRequest
    {
        public string userid { get; set; }
        public string countryCode { get; set; } = "IN";
    }
}

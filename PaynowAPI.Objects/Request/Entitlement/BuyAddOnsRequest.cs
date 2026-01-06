using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.Entitlement
{
    public class BuyAddOnsRequest
    {
        public string userid { get; set; }
        public string addOns { get; set; }
    }
}

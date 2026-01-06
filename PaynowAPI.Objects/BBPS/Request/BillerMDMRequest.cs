using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.BBPS.Request
{
    public class BillerMDMRequest
    {
        public string chId { get; set; }
        public Custdetails custDetails { get; set; }
        public Agentdetails agentDetails { get; set; }
        public Billdetails billDetails { get; set; }
    }

    public class CustomerTag : BaseTag
    {
    }

    public class Devicetag : BaseTag
    {
    }

    public class BaseTag
    {
        public string name { get; set; }
        public string value { get; set; }
    }
}

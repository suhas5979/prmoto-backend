using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.BBPS.Request
{
    public class Agentdetails
    {
        public string agentId { get; set; }
        public string partnerId { get; set; }
        public Devicetag[] deviceTags { get; set; }
    }
}

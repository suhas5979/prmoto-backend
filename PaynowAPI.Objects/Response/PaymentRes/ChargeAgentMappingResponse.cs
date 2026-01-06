using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Response.PaymentRes
{
    public class ChargeAgentMappingResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public ChargeAgentMappingItem data { get; set; }
    }
    public class ChargeAgentMappingItem
    {
        public string Id { get; set; }
        public string Message { get; set; }
        public string Extra { get; set; }
    }
}

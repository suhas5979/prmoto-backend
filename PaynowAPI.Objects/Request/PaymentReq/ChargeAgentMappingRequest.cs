using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.PaymentReq
{
    public class ChargeAgentMappingRequest
    {
        public string adminId { get; set; }
        public string userId { get; set; }
        public string parentId { get; set; }
        public string remarks { get; set; }
    }
}

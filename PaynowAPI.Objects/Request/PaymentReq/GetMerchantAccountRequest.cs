using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.PaymentReq
{
    public class GetMerchantAccountRequest
    {
        // _userid VARCHAR(20),_mobile VARCHAR(20), _ipaddress VARCHAR(20)
        public string userid { get; set; }
        public string mobile { get; set; }
    }
}

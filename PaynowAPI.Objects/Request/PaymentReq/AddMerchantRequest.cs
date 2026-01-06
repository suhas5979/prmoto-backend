using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.PaymentReq
{
    public class AddMerchantRequest
    {

        // _userid VARCHAR(20),_mobile VARCHAR(20), _merchantName VARCHAR(20), _ipaddress VARCHAR(20) , _device VARCHAR(20)
        public string userid { get; set; }
        public string mobile { get; set; }
        public string merchantName { get; set; }
        public string device { get; set; }
    }
}

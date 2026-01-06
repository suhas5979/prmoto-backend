using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.PaymentReq
{
    public class MerchantPaymentPayRequest
    {
        //  CALL bankit_api_dmt_express('BR1004','',100000,'DMT',1,'9168805979','35.244.11.112','Y','DMT','220716','AES_56743326','1939104000032300');

        public string userid { get; set; }
        public string amount { get; set; }
        public string mobile { get; set; }
        public string tpin { get; set; }
        public string bankid { get; set; }
        public string device { get; set; }
    }
}

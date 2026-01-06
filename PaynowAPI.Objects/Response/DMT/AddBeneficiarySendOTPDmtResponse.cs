using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Response.DMT
{
    public class AddBeneficiarySendOTPDmtResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public AddBeneficiary.RootObject data { get; set; }
    }

    public class RechargeResponse
    {
        public string Id { get; set; }
        public string Result { get; set; }

        public string Api1 { get; set; }
        public string Api2 { get; set; }
        public string Api3 { get; set; }
        public string TransactionId { get; set; }
    }

    public class OTPGenerateResponse
    {
        public class Root
        {
            public string responseCode { get; set; }
            public string responseMsg { get; set; }
            public string txnId { get; set; }
            public object data { get; set; }
            public List<object> errorResponse { get; set; }
        }
    }

    public class AddBeneficiary
    {
        public class Data
        {
            public string recipient_id_type { get; set; }
            public int recipient_id { get; set; }
            public string recipient_mobile { get; set; }
            public string customer_id { get; set; }
            public string is_self_account { get; set; }
        }

        public class RootObject
        {
            public string message { get; set; }
            public int response_type_id { get; set; }
            public int response_status_id { get; set; }
            public int status { get; set; }
            public Data data { get; set; }
        }
    }


}

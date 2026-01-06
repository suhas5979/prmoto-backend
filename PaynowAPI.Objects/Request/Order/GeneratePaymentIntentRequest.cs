using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.Order
{
    public class GeneratePaymentIntentRequest
    {
        public string userid { get; set; }
        public string orderId { get; set; }
        public string custName { get; set; }
        public string custMobile { get; set; }
    }

    public class PaynnowLoginRequest
    {
        public string email { get; set; }
        public string password { get; set; }
    }



    public class GetWalletRechargeVirtualAPIRequest
    {
        public string mobileNo { get; set; }
        public string panNo { get; set; }
        public string aadharNo { get; set; }
        public string beneficiaryName { get; set; }
        public string accountNo { get; set; }
        public string ifscCode { get; set; }
        public string modeallowed { get; set; }
    }

    // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
    public class GetWalletRechargeVirtualAPIRequest2
    {
        public string mobileNo { get; set; }
        public string panNo { get; set; }
        public string aadharNo { get; set; }
        public string beneficiaryName { get; set; }
    }


}

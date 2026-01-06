using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.PayPal
{
    public class PaypalOrderGenerateRequest
    {
        public string intent { get; set; }
        public List<PaypalOrderGeneratePurchaseUnit> purchase_units { get; set; }
    }
    public class PaypalOrderGenerateAmount
    {
        public string currency_code { get; set; }
        public string value { get; set; }
    }

    public class PaypalOrderGeneratePurchaseUnit
    {
        public PaypalOrderGenerateAmount amount { get; set; }
    }

    public class PaypalOrderGenerateTokenResponse
    {
        public string scope { get; set; }
        public string access_token { get; set; }
        public string token_type { get; set; }
        public string app_id { get; set; }
        public string expires_in { get; set; }
        public string nonce { get; set; }
    }

}

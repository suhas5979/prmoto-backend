using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Response.PayPal
{
    public class PaypalOrderGenerateResponse
    {
        public string id { get; set; }
        public string status { get; set; }
        public List<PaypalOrderGenerateLink> links { get; set; }
    }

    public class PaypalOrderGenerateLink
    {
        public string href { get; set; }
        public string rel { get; set; }
        public string method { get; set; }
    }

  
}

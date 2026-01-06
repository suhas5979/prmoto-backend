using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Response.PaymentRes
{
    public class GenerateUpiIntentResponse
    {
        public string transID { get; set; }
        public string order_status { get; set; }
        public string status { get; set; }
        public string bill_amt { get; set; }
        public string descriptor { get; set; }
        public string tdate { get; set; }
        public string bill_currency { get; set; }
        public string response { get; set; }
        public string reference { get; set; }
        public object rrn { get; set; }
        public string authstatus { get; set; }
        public string authurl { get; set; }
        public Authdata authdata { get; set; }
        public string webhook { get; set; }
        public Info info { get; set; }
    }

    public class Authdata
    {
        public string payaddress { get; set; }
        public string processed { get; set; }
        public string paytitle { get; set; }
        public string currname { get; set; }
        public string payamt { get; set; }
        public string auto_expired { get; set; }
        public string appName { get; set; }
        public string bill_currency { get; set; }
        public string bill_amt { get; set; }
        public string product_name { get; set; }
        public string os { get; set; }
        public string mop { get; set; }
    }

    public class Info
    {
        public string bill_currency { get; set; }
        public string mop { get; set; }
        public object bill_amt { get; set; }
        public string product_name { get; set; }
        public string fullname { get; set; }
        public string bill_email { get; set; }
        public string bill_phone { get; set; }
        public string reference { get; set; }
        public string os { get; set; }
        public string webhook_url { get; set; }
        public string public_key { get; set; }
        public string terNO { get; set; }
        public string bill_ip { get; set; }
        public string unique_reference { get; set; }
        public string remotE_ADDR { get; set; }
    }


}

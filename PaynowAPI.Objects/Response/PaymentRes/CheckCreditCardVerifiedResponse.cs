using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.PaymentRes
{
    public class CheckCreditCardVerifiedResponse 
    { 
    public string status { get; set; }
    public string step { get; set; }
    public string msg { get; set; }
    public CheckCreditCardVerifiedItem data { get; set; }

}
    public class CheckCreditCardVerifiedItem
    {
        // id  credit_card_digit  customer_name      aadhaar_no    aadhaar_details  verified  indate 

        [Key]
        public string id { get; set; }
        public string credit_card_digit { get; set; }
        public string customer_name { get; set; }
        public string customer_mobile { get; set; }
        public string customer_email { get; set; }
        public string aadhaar_no { get; set; }
        public string aadhaar_details { get; set; }
        public string verified { get; set; }
        public string indate { get; set; }
        public string step { get; set; }
        public string extra { get; set; }


    }

}

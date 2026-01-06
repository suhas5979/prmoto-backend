using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.PaymentRes
{
    public class GetAllCreditCardKycReportResponse
    { 
        public string status { get; set; }
    public string msg { get; set; }
    public List<GetAllCreditCardKycReportItem> data { get; set; }
}

    public class GetAllCreditCardKycReportItem
    {
    //  id    rch_amount  rch_indate           rch_insert_date      status  duration  rch_transaction_id  user_code  user_name                 user_mobile

    [Key]
        public string id { get; set; }
        public string credit_card_digit { get; set; }
        public string customer_name { get; set; }
        public string aadhaar_no { get; set; }
        public string aadhaar_details { get; set; }
        public string verified { get; set; }
        public string initiatedOn { get; set; }
        public string updatedOn { get; set; }
        public string approvedOn { get; set; }
        public string customer_mobile { get; set; }
        public string customer_email { get; set; }
        public string customer_pan { get; set; }
        public string status { get; set; }
        public string document { get; set; }
        public string user_code { get; set; }
        public string user_mobile { get; set; }
        public string user_name { get; set; }
        public string sales_user_code { get; set; }
        public string sales_user_mobile { get; set; }
        public string sales_user_name { get; set; }
        public string Extra { get; set; }


    }
}

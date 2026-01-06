using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.PaymentRes
{
    public class CreditRequestSubmitResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public CreditRequestSubmitItem data { get; set; }
    }
    public class CreditRequestSubmitItem
    {
        [Key]
        public string Id { get; set; }
        public string Message { get; set; }
        public string Extra { get; set; }
        public string ref_no { get; set; }
        public string amount { get; set; }
        public string user_code { get; set; }
    }

    public class SPAdminNotifyItem
    {
        [Key]
        public string contact_number { get; set; }
        public string active { get; set; }
        public string role { get; set; }
        public string contact_name { get; set; }
    }
}

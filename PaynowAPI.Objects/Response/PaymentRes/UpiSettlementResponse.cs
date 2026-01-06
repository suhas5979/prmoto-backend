using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.PaymentRes
{
    public class UpiSettlementResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public string refrence { get; set; }
    }
    public class UpiSettlementItem
    {
        [Key]
        public string fund_account_id { get; set; }
        public string contact_id { get; set; }
        public string acc_no { get; set; }
        public string type { get; set; }
        public string email { get; set; }
        public string name { get; set; }
        public string refId { get; set; }
        public string Id { get; set; }
        public string Message { get; set; }
        public string Extra { get; set; }
    }
}

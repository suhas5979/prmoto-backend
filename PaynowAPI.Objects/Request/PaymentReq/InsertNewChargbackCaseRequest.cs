using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Request.PaymentReq
{
    public class InsertNewChargbackCaseRequest
    {
        [Key]
        public string userid { get; set; }
        public string txn_id { get; set; }
        public string cust_name { get; set; }
        public string cust_mobile { get; set; }
        public string txn_amount { get; set; }
        public string service { get; set; }
        public string provider { get; set; }
        public string bank_ref { get; set; }
        public string chargeback_ref { get; set; }
        public string chargeback_date { get; set; }
        public string txn_date { get; set; }
    }

}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.SuperAdmin
{
    public class CreditTopupResponse
    {
    }

    public class CreditTopupReportV1SPResponse
    {
        //  id      amount  transaction_id   reference_id  created_on           updated_on           remarks            topup_by
        [Key]
        public string id { get; set; }
        public string amount { get; set; }
        public string transaction_id { get; set; }
        public string reference_id { get; set; }
        public string created_on { get; set; }
        public string updated_on { get; set; }
        public string remarks { get; set; }
        public string topup_by { get; set; }
    }
}

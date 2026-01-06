using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.Transactions
{
    public class GetAllSettlementBankAccountsResponse
    {
    }

    public class GetAllSettlementBankAccountsSPResponse
    {
        // id  us_account        ifsc_code    bank_name  status  created_on           updated_on
        [Key]
        public string id { get; set; }
        public string us_account { get; set; }
        public string ifsc_code { get; set; }
        public string bank_name { get; set; }
        public string status { get; set; }
        public string created_on { get; set; }
        public string updated_on { get; set; }
    }
}

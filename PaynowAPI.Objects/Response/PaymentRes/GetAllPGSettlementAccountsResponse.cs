using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.PaymentRes
{
    public class GetAllPGSettlementAccountsResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public List<GetAllPGSettlementAccountsItem> data { get; set; }
    }
    public class GetAllPGSettlementAccountsItem
    {
     
        public string ifsc_code { get; set; }
        [Key]
        public string recipient_id { get; set; }
        public string user_code { get; set; }
        public string user_name { get; set; }
        public string user_account { get; set; }
        public string ifsc { get; set; }
        public string bank_name { get; set; }
        public string is_verified { get; set; }
        public string is_kyc_done { get; set; }
    }
}

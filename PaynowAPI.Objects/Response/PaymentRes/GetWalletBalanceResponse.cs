using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.PaymentRes
{
    public class GetWalletBalanceResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public GetWalletBalanceItem data { get; set; }
    }
    public class GetWalletBalanceItem
    {
        // id wallet_bal      aeps_bal pms_wallet  pg_settlement_bal remaining_credit  loan_amount user_name  user_mobile user_code
        [Key]
        public string id { get; set; }
        public string wallet_bal { get; set; }
        public string aeps_settlement_bal { get; set; }
        public string pg_settlement_bal { get; set; }
        public string remaining_credit { get; set; }
        public string loan_amount { get; set; }
        public string user_name { get; set; }
        public string user_mobile { get; set; }
        public string user_code { get; set; }

    }
}

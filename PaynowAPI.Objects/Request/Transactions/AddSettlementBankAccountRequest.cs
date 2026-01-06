using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.Transactions
{
    public class AddSettlementBankAccountRequest
    {
        public string userid { get; set; }
        public string account { get; set; }
        public string ifsc { get; set; }
        public string bankName { get; set; }
        public string bankHolderName { get; set; }
    }
}

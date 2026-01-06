using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.Transactions
{
    public class GetWalletDetailsResponse
    {
    }

    public class GetWalletDetailsSPResponse
    {
        // walletId  walletBalance  lastUpdatedOn
        [Key]
        public string walletId { get; set; }
        public string walletBalance { get; set; }
        public string lastUpdatedOn { get; set; }
        public string unsettledAmount { get; set; }
        
    }
}

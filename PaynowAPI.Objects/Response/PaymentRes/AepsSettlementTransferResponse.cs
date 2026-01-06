using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Response.PaymentRes
{
    public class AepsSettlementTransferResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public AepsSettlementTransferItem data  { get; set; }
    }

    public class AepsSettlementTransferItem
    {
        public string txnId { get; set; }
        public string amount { get; set; }
        public string transactionMode { get; set; }
        public string account_no { get; set; }
        public string bank_name { get; set; }
        public string datetime { get; set; }
        public string userid { get; set; }
    }

    public class AepsSettlementTransferSPModal
    {
        public string Id { get; set; }
        public string Message { get; set; }
        public string tid { get; set; }
        public string returnid { get; set; }
        public string pipe { get; set; }
    }
}

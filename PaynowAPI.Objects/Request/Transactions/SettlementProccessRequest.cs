using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.Transactions
{
    public class SettlementProccessRequest
    {
        public string userid { get; set; }
        public string amount { get; set; }
        public string mode { get; set; }
    }

    public class RefundProccessRequest
    {
        public string userid { get; set; }
        public string amount { get; set; }
        public string transactionId { get; set; }
    }
    public class PGSettlementV1Request2
    {
        public string refrenceid { get; set; }
        public string customername { get; set; }
        public string customerMob { get; set; }
        public Double amount { get; set; }
        public string bankaccount { get; set; }
        public string bankifsccode { get; set; }
        public string transactionType { get; set; }
        public string emailid { get; set; }
    }

    public class FundTransferPipe3PaynnowRequest
    {
        public string p1_Account { get; set; }
        public string p2_ifsccode { get; set; }
        public string p3_mode { get; set; }
        public string p4_amount { get; set; }
        public string p5_customername { get; set; }
        public string p6_refrence_id { get; set; }
        public string p7_emailid { get; set; }
        public string p8_phoneno { get; set; }
    }
}

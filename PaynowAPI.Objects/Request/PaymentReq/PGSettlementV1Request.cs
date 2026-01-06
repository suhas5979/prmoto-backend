using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Request.PaymentReq
{
    public class PGSettlementV1Request
    {
        /*
         * objProp.LoginID = objProp.SplitValueEncode[1].Split('=')[1].ToString().Trim();
            objProp.Settlementamount = objProp.SplitValueEncode[2].Split('=')[1].ToString().Trim();
            objProp.aepstpin = objProp.SplitValueEncode[3].Split('=')[1].ToString().Trim();
            objProp.ServiceType = objProp.SplitValueEncode[4].Split('=')[1].ToString().Trim();
            objProp.BankAccountNo = objProp.SplitValueEncode[5].Split('=')[1].ToString().Trim();
            objProp.BankIFSC = objProp.SplitValueEncode[6].Split('=')[1].ToString().Trim();
            objProp.BankName = objProp.SplitValueEncode[7].Split('=')[1].ToString().Trim();

        */
        [Required]
        public string userid { get; set; }
        [Required]
        public string amount { get; set; }
        [Required]
        public string tpin { get; set; }
        public string serviceType { get; set; }
        [Required]
        public string accNo { get; set; }
        [Required]
        public string ifsc { get; set; }
        public string bankName { get; set; }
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

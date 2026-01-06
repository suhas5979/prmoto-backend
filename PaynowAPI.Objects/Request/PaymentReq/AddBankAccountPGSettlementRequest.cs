using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Request.PaymentReq
{
    public class AddBankAccountPGSettlementRequest
    {
        /*
         * 
         *   objProp.Loginid = objProp.SplitValueEncode[1].Split('=')[1].ToString().Trim();
            objProp.BankAccountNo = objProp.SplitValueEncode[2].Split('=')[1].ToString().Trim();
            objProp.BankIFSC = objProp.SplitValueEncode[3].Split('=')[1].ToString().Trim();
            objProp.BankName = objProp.SplitValueEncode[4].Split('=')[1].ToString().Trim();
            objProp.CustomerName = objProp.SplitValueEncode[5].Split('=')[1].ToString().Trim();
        */

        [Required]
        public string userid { get; set; }

        public string customerName { get; set; }
        [Required]
        public string accNo { get; set; }
        [Required]
        public string ifsc { get; set; }
        public string bankName { get; set; }
    }
}

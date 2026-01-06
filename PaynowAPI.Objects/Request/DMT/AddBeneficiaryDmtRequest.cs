using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.DMT
{
    public class AddBeneficiaryDmtRequest
    {
        public string ifsctype { get; set; } = "IMPS";
        public string remitterNumber { get; set; }
        public string beneName { get; set; }
        public string beneNumber { get; set; }
        public string ifscCode { get; set; }
        public string accountNumber { get; set; }
        public string bankId { get; set; }
        public string userid { get; set; }
        public string otp { get; set; } = "0";
        public string bankName { get; set; }
        public string device { get; set; }
        public string latitude { get; set; }
        public string longitude { get; set; }
    }

    public class AddBeneficiaryDmtSPRequest
    {
        /* _pkid VARCHAR(20),
           _userid VARCHAR(80),
           _remitter_no VARCHAR(20),
           _bn_name VARCHAR(120),
           _bn_mobile VARCHAR(20),
           _bn_ifsc VARCHAR(20),
           _bn_accno VARCHAR(80),
           _bank_id VARCHAR(500),
           _unique_id VARCHAR(200),
           _ifsc_type VARCHAR(120),
           _ip VARCHAR(300))
           */

        public string userid { get; set; }
        public string remitterNo { get; set; }
        public string bnName { get; set; }
        public string bnMobile { get; set; }
        public string bnIfsc { get; set; }
        public string bnAccNo { get; set; }
        public string bnBankid { get; set; }
        public string unidueId { get; set; }
        public string ifscType { get; set; }
        public string bankName { get; set; }
        public string BeneficiaryId { get; set; }

    }
}

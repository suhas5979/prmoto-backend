using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.PaymentReq
{
    public class CreditCardDetailsSaveRequest
    {
        // _userid VARCHAR(50),_creditcard VARCHAR(100),_custName VARCHAR(100),_aadhaarNo VARCHAR(100), _aadhaarDetails TEXT, _isVerified
        public string userid { get; set; }
        public string creditCard { get; set; }
        public string custMobile { get; set; }
        public string custEmail { get; set; }
        public string custPan { get; set; }
        public string custName { get; set; }
        public string aadhaarNo { get; set; }
        public string aadhaarDetails { get; set; }
        public string isVerified { get; set; }
        public string formData { get; set; }
    }
}

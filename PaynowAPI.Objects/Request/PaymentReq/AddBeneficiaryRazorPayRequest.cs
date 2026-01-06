using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.PaymentReq
{
    public class AddBeneficiaryRazorPayRequest
    {
        public string userid { get; set; }
        public string contactno { get; set; }
        public string beneMobile { get; set; }
        public string accNo { get; set; }
        public string ifsc { get; set; }
        public string contactId { get; set; }
        public string bankName { get; set; }
        public string response { get; set; }
        public string custName { get; set; }
        public string beneName { get; set; }
        public string custEmail { get; set; }
        public string step { get; set; }
        public string fundAccountId { get; set; }
    }
}

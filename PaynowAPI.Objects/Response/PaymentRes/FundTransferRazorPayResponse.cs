using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.PaymentRes
{
    public class FundTransferRazorPayResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public string refrence { get; set; }
    }

    public class UpiVerifyResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public string refrence { get; set; }
        public AddUPIBeneficiaryRazorPayItem vpa { get; set; }
    }

    public class FundTransferRazorPayItem
    {
        [Key]
        public string fund_account_id { get; set; }
        public string contact_id { get; set; }
        public string acc_no { get; set; }
        public string type { get; set; }
        public string email { get; set; }
        public string name { get; set; }
        public string refId { get; set; }
    }
}

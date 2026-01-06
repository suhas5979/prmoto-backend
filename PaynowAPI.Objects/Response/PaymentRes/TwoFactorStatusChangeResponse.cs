using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.PaymentRes
{ 
    public class TwoFactorStatusChangeResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public TwoFactorStatusChangeItem data { get; set; }
    }
    public class TwoFactorStatusChangeItem
    {
        [Key]
        public string Id { get; set; }
        public string Message { get; set; }

    }
}

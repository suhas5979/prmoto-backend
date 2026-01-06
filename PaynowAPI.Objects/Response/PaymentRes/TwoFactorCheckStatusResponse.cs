using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Response.PaymentRes
{
    public class TwoFactorCheckStatusResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public TwoFactorCheckStatusItem data { get; set; }
    }

    public class TwoFactorCheckStatusItem
    {
        public string Id { get; set; }
        public string Desc { get; set; }
        public string extra { get; set; }
        public string ap_status { get; set; }
        public string cw_status { get; set; }

    }
}

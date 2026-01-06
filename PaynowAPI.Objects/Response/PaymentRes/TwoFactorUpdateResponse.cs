using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Response.PaymentRes
{

    public class TwoFactorUpdateResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public TwoFactorUpdateItem data { get; set; }
    }

    public class TwoFactorUpdateItem
    {
        public string Id { get; set; }
        public string Desc { get; set; }

    }


}

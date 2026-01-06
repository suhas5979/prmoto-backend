using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.Whatsapp
{
    public class GetBillingDataRequest
    {
        public string userid { get; set; }
        public string interval { get; set; }
        public string secret { get; set; }
    }

    public class GetBillingLedgerDataRequest
    {
        public string userid { get; set; }
        public string fromDate { get; set; }
        public string toDate { get; set; }
    }

    public class GetLanguagesRequest
    {
        public string userid { get; set; }
        public string secret { get; set; }
    }

    public class GetBillingDataRequest2
    {
        public string userid { get; set; }
        public string templateId { get; set; }
        public string secret { get; set; }
    }
    public class GetParentWalletRequest
    {
        public string userid { get; set; }
        public string secret { get; set; }
    }
}

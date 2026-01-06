using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.DMT
{
    public class SendMoneyDmtRequest
    {
        public string beneMobile { get; set; }
        public string amount { get; set; }
        public string txnType { get; set; }
        public string userid { get; set; }
        public string ifsc { get; set; }
        public string tpin { get; set; }
        public string accountno { get; set; }
        public string paytmlimit { get; set; }
        public string bankitlimit { get; set; }
        public string beneName { get; set; }
        public string remitterNumber { get; set; }
        public string device { get; set; }
        public string latitude { get; set; }
        public string longitude { get; set; }
    }
}

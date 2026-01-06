using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.BBPS.Request
{
    public class ComplainTransactionRegistrationModel
    {
        public class ComplainRequestModel
        {
            public Complainreq complainReq { get; set; }
            public string msgType { get; set; }
            public string xchangeId { get; set; }
        }
        public class Complainreq
        {
            public string agentId { get; set; }
            public string billerId { get; set; }
            public string category { get; set; }
            public string complaintType { get; set; }
            public string description { get; set; }
            public string disposition { get; set; }
            public string mobile { get; set; }
            public string participationType { get; set; }
            public string servReason { get; set; }
            public string txnReferenceId { get; set; }
            public string fromDate { get; set; }
            public string toDate { get; set; }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.BBPS.Request
{
    public class ComplainTransactionStatusModel
    {
        public ComplainTransactionStatus complainReq { get; set; }
        public string msgType { get; set; }
        public string xchangeId { get; set; }
        
    }
    public class ComplainTransactionStatus
    {
        public string txnReferenceId { get; set; }
        public string complaintType { get; set; }

    }
}

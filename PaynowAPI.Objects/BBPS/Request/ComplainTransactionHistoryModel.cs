using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.BBPS.Request
{
    public  class ComplainTransactionHistoryModel
    {
        public ComplainTransactionHistory complainReq { get; set; }
        public string msgType { get; set; }
        public string xchangeId { get; set; }
        
    }
    public class ComplainTransactionHistory
    {
        public string mobile { get; set; }
        public string complaintType { get; set; }

        public string fromDate { get; set; }
        public string toDate { get; set; }

    }
}

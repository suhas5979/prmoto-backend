using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.BBPS.Response
{
    public  class ComplainResponse
    {
        public class ResponseObject
        {
            public string respCode { get; set; }
            public string status { get; set; }
            public Response response { get; set; }
        }

        public class Response
        {
            public Head head { get; set; }
            public Txnstatuscomplainresp txnStatusComplainResp { get; set; }
        }

        public class Head
        {
            public string referenceId { get; set; }
        }

        public class Txnstatuscomplainresp
        {
            public string msgId { get; set; }
            public string complaintId { get; set; }
            public string openComplaint { get; set; }
            public string complaintStatus { get; set; }
            public string assigned { get; set; }
            public string responseCode { get; set; }
            public string responseReason { get; set; }
            public object[] txnList { get; set; }
            public CustdetailsRes custDetails { get; set; }
        }

        public class CustdetailsRes
        {
            public string mobile { get; set; }
        }
    }
}

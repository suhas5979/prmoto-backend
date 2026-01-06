using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Response.SightSeenRes
{
 // public  class SightSeenChangeRes
  //  {
        public class Error6
        {
            public int ErrorCode { get; set; }
            public string ErrorMessage { get; set; }
        }

        public class Response6
        {
            public int ResponseStatus { get; set; }
            public Error6 Error { get; set; }
            public string TraceId { get; set; }
            public int ChangeRequestId { get; set; }
            public int ChangeRequestStatus { get; set; }
            public int Status { get; set; }
            public int RefundedAmount { get; set; }
            public int CancellationCharge { get; set; }
        }

        public class SightSeenChangeRes
        {
            public Response6 Response { get; set; }
        }
    }





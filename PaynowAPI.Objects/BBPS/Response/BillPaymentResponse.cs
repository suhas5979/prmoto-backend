using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.BBPS.Response
{
    public class BillPaymentResponse
    {
        public class BillPayment
        {
            public string respCode { get; set; }
            public string status { get; set; }
            public Response response { get; set; }
        }

        public class Response
        {
            public int chId { get; set; }
            public string refId { get; set; }
            public string responseCode { get; set; }
            public string approvalRefNum { get; set; }
            public string responseReason { get; set; }
            public string complianceReason { get; set; }
            public string complianceRespCd { get; set; }
            public DateTime txnDateTime { get; set; }
            public string txnReferenceId { get; set; }
        }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.PaymentRes
{

    public class BillPayOfflineResponsev1
    {
        public int chId { get; set; }
        public string refId { get; set; }
        public string responseCode { get; set; }
        public string approvalRefNum { get; set; }
        public string responseReason { get; set; }
        public object complianceReason { get; set; }
        public object complianceRespCd { get; set; }
        public string txnDateTime { get; set; }
        public string txnReferenceId { get; set; }
    }

    public class BillPayOfflineResponseProvider
    {
        public string respCode { get; set; }
        public string status { get; set; }
        public BillPayOfflineResponsev1 response { get; set; }
        public object errorList { get; set; }
    }

    public class BillPayOfflineResponse
    {
        public string biller_id { get; set; }
        public string consumer_no { get; set; }
        public string amount { get; set; }
        public string operatorcode { get; set; }
        public string ebill_type { get; set; }
        public string unique_id { get; set; }
        public string mobile_no { get; set; }
        public object retailer_id { get; set; }
        public string status { get; set; }
        public string operRefID { get; set; }
        public string refId { get; set; }
        public string responseMdg { get; set; }
        public BillPayOfflineResponseProvider response_provider { get; set; }
    }

    public class BillPayOfflineSaveItemV1
    {

        [Key]
        public string id { get; set; }
        public string result { get; set; }
    }


}

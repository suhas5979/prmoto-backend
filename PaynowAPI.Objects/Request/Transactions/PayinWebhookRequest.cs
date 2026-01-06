using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.Transactions
{

    public class PayinLinkGenerateRequest
    {
        public string amount { get; set; }
        public string merchantId { get; set; }
        public string merchantSecret { get; set; }
        public string customerMobile { get; set; }
        public string referenceId { get; set; }
        public string customerName { get; set; }
        public string return_link { get; set; }
    }


    public class PayinWebhookRequest
    {
        public string txnId { get; set; }
        public string upiTxnId { get; set; }
        public string custRef { get; set; }
        public string amount { get; set; }
        public string txnStatus { get; set; }
        public string payerVpa { get; set; }
        public string payerVerifiedName { get; set; }
        public string payerMobile { get; set; }
        public string payeeVpa { get; set; }
        public string payeeVerifiedName { get; set; }
        public object payeeMobile { get; set; }
        public object mrchId { get; set; }
        public object aggrId { get; set; }
        public string txnDateTime { get; set; }
        public string refId { get; set; }
        public object refUrl { get; set; }
        public string sendNotification { get; set; }
        public string riskDescription { get; set; }
        public string riskStatus { get; set; }
        public object settlement_status { get; set; }
        public object settlement_date { get; set; }
        public object settlement_amount { get; set; }
        public string remarks { get; set; }
        public object settlement_account_no { get; set; }
        public object piMid { get; set; }
        public object pgMid { get; set; }
        public object virtualVpa { get; set; }
        public object payerAccountType { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.BBPS.Request
{
    public class BillPaymentRequest
    {
        public class BillPayment
        {
            public Agentdetails agentDetails { get; set; }
            public Amountdetails amountDetails { get; set; }
            public string bbpsPGName { get; set; }
            public Bbpspgresponse bbpsPGResponse { get; set; }
            public Billdetails billDetails { get; set; }
            public int chId { get; set; }
            public Custdetails custDetails { get; set; }
            public Paycustomerdetails paycustomerDetails { get; set; }
            public Paymentdetails paymentDetails { get; set; }
            public string refId { get; set; }
            public string clientRequestId { get; set; }
        }

        public class Devicetag
        {
            public string name { get; set; }
            public string value { get; set; }
        }

        public class Amountdetails
        {
            public string amount { get; set; }
            public string currency { get; set; }
            public string custConvFee { get; set; }
            public string couCustConvFee { get; set; }
        }

        public class Bbpspgresponse
        {
            public float amount { get; set; }
            public string authIdCode { get; set; }
            public string cardHolderName { get; set; }
            public string cardType { get; set; }
            public string currency { get; set; }
            public string encryptedCardNumber { get; set; }
            public string expiryMonth { get; set; }
            public string expiryYear { get; set; }
            public string firstName { get; set; }
            public string issuerRefNo { get; set; }
            public string lastName { get; set; }
            public string maskedCardNumber { get; set; }
            public string paymentMode { get; set; }
            public string pgRespCode { get; set; }
            public string pgTxnNo { get; set; }
            public string signature { get; set; }
            public string transactionId { get; set; }
            public string txGateway { get; set; }
            public string txId { get; set; }
            public string txMsg { get; set; }
            public string txRefNo { get; set; }
            public string txStatus { get; set; }
            public string txnDateTime { get; set; }
            public string txnType { get; set; }
        }

        //public class Custdetails
        //{
        //    public Customertag[] customerTags { get; set; }
        //    public string mobileNo { get; set; }
        //}

        public class Customertag
        {
            public string name { get; set; }
            public string value { get; set; }
        }

        public class Paycustomerdetails
        {
            public string emailId { get; set; }
            public string mobileNo { get; set; }
            public Paydetails payDetails { get; set; }
        }

        public class Paydetails
        {
            public string accountNo { get; set; }
            public string accountType { get; set; }
            public string batchCode { get; set; }
            public string branchCode { get; set; }
            public string scrollNo { get; set; }
            public string setNo { get; set; }
        }

        public class Paymentdetails
        {
            public Paymentinfo[] paymentInfo { get; set; }
            public string paymentMode { get; set; }
            public string quickPay { get; set; }
            public string splitPay { get; set; }
            public string offusPay { get; set; }
        }

        public class Paymentinfo
        {
            public string name { get; set; }
            public string value { get; set; }
        }

    }
}

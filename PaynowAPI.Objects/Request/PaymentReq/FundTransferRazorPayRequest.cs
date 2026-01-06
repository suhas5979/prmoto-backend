using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.PaymentReq
{
    public class FundTransferRazorPayRequest
    {
        public string userid { get; set; }
        public string accNo { get; set; }
        public string ifsc { get; set; }
        public string transactionAmount { get; set; }
        public string refid { get; set; }
        public string custName { get; set; }
        public string custMobile{ get; set; }
        public string custEmail { get; set; }
        public string txntMode { get; set; }
    }

    public class FundTransferRazorPayRequest2
    {

        /*
        {
          "fundAccountId": "fa_N6CdYnarbejCRH",
          "transactionAmount": "11000",
          "accountNumber": "919891167366",
          "dealerId": "1",
          "txntMode": "IMPS"
        }
         * */
        public string fundAccountId { get; set; }
        public string transactionAmount { get; set; }
        public string accountNumber { get; set; }
        public string dealerId { get; set; }
        public string txntMode { get; set; }
    }
    public class FundTransferRazorPayRequest3
    {

        /*
       {
            "contactId":"cont_N6CaXMBB3PJpi9",
            "accountNumber":"919891167366",
            "accountName":"Suhas Suryavanshi",
            "ifscCode":"PYTM0123456"
        }
         * */
        public string contactId { get; set; }
        public string accountNumber { get; set; }
        public string accountName { get; set; }
        public string ifscCode { get; set; }
    }

    public class FundTransferRazorPayRequest5
    {

        /*
       {
            "contactId":"cont_N6CaXMBB3PJpi9",
            "accountNumber":"919891167366",
            "accountName":"Suhas Suryavanshi",
            "ifscCode":"PYTM0123456"
        }
         * */
        public string contactId { get; set; }
        public string upiid { get; set; }
    }

    public class FundTransferRazorPayRequest4
    {

        /*
        {
            "emailId":"suhas.suryavanshi@bummpy.com",
            "contactNumber":"9168805979",
            "accountName":"Suhas Suryavanshi",
            "dealerId":"1"
        }
         * */
        public string emailId { get; set; }
        public string contactNumber { get; set; }
        public string accountName { get; set; }
        public string dealerId { get; set; }
    }
}

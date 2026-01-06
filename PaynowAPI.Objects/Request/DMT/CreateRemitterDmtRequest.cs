using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.DMT
{
    public class CreateRemitterDmtRequest
    {
        public string userid { get; set; }
        public string remitterName { get; set; }
        public string mobile { get; set; }
        public string device { get; set; }
        public string latitude { get; set; }
        public string longitude { get; set; }
    }
    public class fullkyccustomeradd
    {

        public class CustomerProductModel
        {
            public string responseCode { get; set; }
            public string responseMsg { get; set; }
            public string txnId { get; set; }
            public CustomerProduct data { get; set; }
            public List<ErrorResponse> errorResponse { get; set; }
        }


        public class CustomerProduct
        {
            public List<Balance> balance { get; set; }
            public string masterCustomerId { get; set; }
            public string partnerId { get; set; }
            public string agentId { get; set; }
            public string mobileNo { get; set; }
            public string name { get; set; }
            public string custMiddleName { get; set; }
            public string custLastName { get; set; }
            public string address { get; set; }
            public string dateofbirth { get; set; }
            public string kycStatus { get; set; }
            public string isActiveStatus { get; set; }
            public string pancardStatus { get; set; }
            public string cardStatus { get; set; }
            public string createdDate { get; set; }
            public string email { get; set; }
            public string udf1 { get; set; }
            public string udf2 { get; set; }
            public string udf3 { get; set; }
            public string udf4 { get; set; }
            public string udf5 { get; set; }
            public int amlStatus { get; set; }
        }

        public class ErrorResponse
        {
            public string errorCode { get; set; }
            public string errorMsg { get; set; }
            //public List<object> fieldName { get; set; }
        }

        public class Balance
        {
            public string dailyAvailLimit { get; set; }
            public string monthlyAvailLimit { get; set; }
            public string dailyAvailTxnCount { get; set; }
            public string monthlyAvailTxnCount { get; set; }
            public string productCode { get; set; }
            public string isActiveStatus { get; set; }
        }


    }
}

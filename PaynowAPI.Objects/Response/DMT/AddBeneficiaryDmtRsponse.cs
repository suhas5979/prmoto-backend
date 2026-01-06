using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Response.DMT
{
    public class AddBeneficiaryDmtRsponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public AddBeneficiary.RootObject data { get; set; }
    }

    public class PaynnowCreateBeneficiary
    {

        public class Balance
        {
            public string dailyAvailLimit { get; set; }
            public string monthlyAvailLimit { get; set; }
            public string dailyAvailTxnCount { get; set; }
            public string monthlyAvailTxnCount { get; set; }
            public string productCode { get; set; }
            public string isActiveStatus { get; set; }
        }

        public class Data
        {
            public Balance balance { get; set; }
            public string partnerId { get; set; }
            public string agentId { get; set; }
            public string channel { get; set; }
            public string customerMob { get; set; }
            public string udf1 { get; set; }
            public string udf2 { get; set; }
            public string udf3 { get; set; }
            public string udf4 { get; set; }
            public string udf5 { get; set; }
            public string beneAccountNo { get; set; }
            public string beneIfsc { get; set; }
        }

        public class Root
        {
            public string responseCode { get; set; }
            public string responseMsg { get; set; }
            public string txnId { get; set; }
            public Data data { get; set; }
            public List<ErrorResponse> errorResponse { get; set; }
        }

        public class ErrorResponse
        {
            public string errorCode { get; set; }
            public string errorMsg { get; set; }
            public List<object> fieldName { get; set; }
        }

        /*

        public class Root
        {
            public string responseCode { get; set; }
            public string responseMsg { get; set; }
            public string txnId { get; set; }
            public object data { get; set; }
            public List<ErrorResponse> errorResponse { get; set; }
        }

        */

    }
}

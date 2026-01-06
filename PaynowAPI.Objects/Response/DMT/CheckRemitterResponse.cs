using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Response.DMT
{
    public class CheckRemitterResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public AksCheckRemitter.RootObject data { get; set; }
    }

    public class PaynnowCustomerInfo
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
            public List<Balance> balance { get; set; }
        }

        public class Root
        {
            public string responseCode { get; set; }
            public string responseMsg { get; set; }
            public string txnId { get; set; }
            public Data data { get; set; }
            public List<object> errorResponse { get; set; }
        }
    }

    public class AksCheckRemitter
    {
        public class Route
        {
            public string routeid { get; set; }
            public string limit { get; set; }
            public string monthlylimit { get; set; }
            public string dailylimit { get; set; }
            public string OtpLength { get; set; }
            public string RouteName { get; set; }
            public string isuserexists { get; set; }
            public int IsTransferOn { get; set; }
            public string kycstatus { get; set; }
            public string dailyAvailableTxntCount { get; set; }
            public string monthlyAvailableTxntCount { get; set; }
        }

        public class RootObject//Posting
        {
            public string status { get; set; }
            public string message { get; set; }
            public string name { get; set; }
            public string mobile { get; set; }

            public List<Route> routes { get; set; }

            public RootObject()
            {
                routes = new List<Route>();
            }
        }
    }
}

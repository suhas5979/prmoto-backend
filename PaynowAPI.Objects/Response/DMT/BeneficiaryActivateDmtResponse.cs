using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Response.DMT
{
    public class BeneficiaryActivateDmtResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public Data data { get; set; }
        public class Data
        {
            public string remitterNumber { get; set; }
            public string ifscCode { get; set; }     
            public string accountNumber { get; set; }
        }
    }

    public class BeneficiaryActivationPaynnow
    {
        public string responseCode { get; set; }
        public string responseMsg { get; set; }
        public string txnId { get; set; }
        public object data { get; set; }
        public List<object> errorResponse { get; set; }
    }
    public class ErrorResponse
    {
        public string errorCode { get; set; }
        public string errorMsg { get; set; }
        public List<object> fieldName { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.PaymentReq
{
    public class YesBankAEPSEncryptedRequest
    {
        public string data { get; set; }
        public string token { get; set; }
    }

    public class YesBankAEPSDecryptedPaynnowRequest
    {
        public string txnId { get; set; }
        public string hashKey { get; set; }
        public string agentId { get; set; }
        public string partnerId { get; set; }
        public string aadharNumber { get; set; }
        public bool isVid { get; set; }
        public string txnType { get; set; }
        public string BiometricData { get; set; }
        public int customerConsent { get; set; }
        public string latitude { get; set; }
        public string longitude { get; set; }
        public string appVersion { get; set; }
        public string appId { get; set; }
        public string agentName { get; set; }
        public string agentAddress { get; set; }
        public string agentPincode { get; set; }
        public string agentDistrict { get; set; }
        public string agentState { get; set; }
        public string agentCountry { get; set; }
        public string deviceType { get; set; }
        public string deviceMake { get; set; }
        public string deviceModel { get; set; }
        public string deviceIp { get; set; }
    }
}

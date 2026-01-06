using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.AEPS
{
    public class YesBankAepsCashWithdrawlEncyptedRequest
    {
    }
    public class YesBankAepsCashWithdrawlPaynnowRequest
    {
        public string txnId { get; set; }
        public string orderId { get; set; }
        public string sorTxnId { get; set; }
        public string hashKey { get; set; }
        public string agentId { get; set; }
        public string partnerId { get; set; }
        public string amount { get; set; }
        public string channel { get; set; }
        public string aadharNumber { get; set; }
        public string isVid { get; set; }
        public string txnType { get; set; }
        public string bankIIN { get; set; }
        public string biometricData { get; set; }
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
        public string customerName { get; set; }
        public string customerMob { get; set; }
    }
}

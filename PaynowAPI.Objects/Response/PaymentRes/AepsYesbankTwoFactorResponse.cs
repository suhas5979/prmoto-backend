using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Response.PaymentRes
{
    public class AepsYesbankTwoFactorResponse
    {
        public string stan { get; set; }
        public string rrn { get; set; }
        public string iin { get; set; }
        public string responseCode { get; set; }
        public string accountType { get; set; }
        public string balanceType { get; set; }
        public string currancyCode { get; set; }
        public string balanceIndicator { get; set; }
        public string balanceAmount { get; set; }
        public string accountTypeLedger { get; set; }
        public string balanceTypeLedger { get; set; }
        public string currancyCodeLedger { get; set; }
        public string balanceIndicatorLedger { get; set; }
        public string balanceAmountLedger { get; set; }
        public string accountTypeActual { get; set; }
        public string balanceTypeActual { get; set; }
        public string currancyCodeActual { get; set; }
        public string balanceIndicatorActual { get; set; }
        public string balanceAmountActual { get; set; }
        public string status { get; set; }
        public string uidaiAuthenticationCode { get; set; }
        public string retailerTxnId { get; set; }
        public string miniStatementData { get; set; }
        public string bankName { get; set; }
        public string otpKey { get; set; }
        public string txnId { get; set; }

    }
}

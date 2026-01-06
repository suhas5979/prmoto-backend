using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.PaymentReq
{
    public class AepsYesbankTwoFactorRequest
    {

        public string userid { get; set; }
        public string device { get; set; }
        public string RetailerTxnId { get; set; }
        public string AcquirerInstitutationId { get; set; }
        public string AadharNumber { get; set; }
        public string IIN { get; set; }
        public string RetailerId { get; set; }
        public string BiometricData { get; set; }
        public string TxnTypeCode { get; set; }
        public string AppId { get; set; }
        public string AppVersion { get; set; }
        public string CustomerConsent { get; set; }
        public string Mobile { get; set; }
        public string IsVID { get; set; }
        public string Latitude { get; set; }
        public string Longitude { get; set; }
        public string Param1 { get; set; }
        public string Param2 { get; set; }
        public string Param3 { get; set; }
        public string Param4 { get; set; }
        public string Param5 { get; set; }
        public string Is1FADone { get; set; }
        public string location { get; set; }
        public string pincode { get; set; }
    }

    public class AepsYesbankTwoFactorPaynnowRequest
    {
        public string RetailerTxnId { get; set; }
        public string AcquirerInstitutationId { get; set; }
        public string AadharNumber { get; set; }
        public string IIN { get; set; }
        public string RetailerId { get; set; }
        public string BiometricData { get; set; }
        public string TxnTypeCode { get; set; }
        public string AppId { get; set; }
        public string AppVersion { get; set; }
        public string CustomerConsent { get; set; }
        public string Mobile { get; set; }
        public string IsVID { get; set; }
        public string Latitude { get; set; }
        public string Longitude { get; set; }
        public string Param1 { get; set; }
        public string Param2 { get; set; }
        public string Param3 { get; set; }
        public string Param4 { get; set; }
        public string Param5 { get; set; }
        public string Is1FADone { get; set; }
        public string location { get; set; }
        public string pincode { get; set; }
    }
}

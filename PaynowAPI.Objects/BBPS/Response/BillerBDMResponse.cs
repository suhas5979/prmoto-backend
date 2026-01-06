using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.BBPS.Response
{
   public  class BillerBDMResponse
    {
        public Head head { get; set; }
        public Biller[] biller { get; set; }
    }
    public class Head
    {
        public string organisationId { get; set; }
        public string referenceId { get; set; }
        public DateTime timestamp { get; set; }
        public string version { get; set; }
    }

    public class Biller
    {
        public string billerId { get; set; }
        public string billerName { get; set; }
        public string billerAliasName { get; set; }
        public string billerCategoryName { get; set; }
        public string billerMode { get; set; }
        public string billerAcceptsAdhoc { get; set; }
        public string parentBiller { get; set; }
        public string parentBillerId { get; set; }
        public string billerCoverage { get; set; }
        public string fetchRequirement { get; set; }
        public string paymentAmountExactness { get; set; }
        public string supportBillValidation { get; set; }
        public string billerEffctvFrom { get; set; }
        public string billerEffctvTo { get; set; }
        public Billerpymtmode[] billerPymtModes { get; set; }
        public Billerpymtchnl[] billerPymtChnls { get; set; }
        public Customerparams[] customerParams { get; set; }
        public Reponseparam[] reponseParams { get; set; }
        public Additonalinfo[] additonalInfo { get; set; }
        public Intfeeconf[] intFeeConf { get; set; }
        public Intchngfee[] intChngFee { get; set; }
        public string status { get; set; }
    }
    public class Billerpymtmode
    {
        public string paymentMode { get; set; }
        public string maxLimit { get; set; }
        public string minLimit { get; set; }
    }

    public class Billerpymtchnl
    {
        public string paymentChannel { get; set; }
        public string maxLimit { get; set; }
        public string minLimit { get; set; }
    }

    public class Customerparams
    {
        public string paramName { get; set; }
        public string dataType { get; set; }
        public string optional { get; set; }
        public string minLength { get; set; }
        public string maxLength { get; set; }
        public string regex { get; set; } 
    }
    public class Customerparams1
    {  
        public string name { get; set; }
        public string value { get; set; }
    }

    public class Reponseparam
    {
        public Amtbreakuplist[] amtBreakupList { get; set; }
    }

    public class Amtbreakuplist
    {
        public string amtBreakup { get; set; }
    }

    public class Additonalinfo
    {
        public string paramName { get; set; }
        public string dataType { get; set; }
        public string optional { get; set; }
    }

    public class Intfeeconf
    {
        public string mti { get; set; }
        public string paymentMode { get; set; }
        public string paymentChannel { get; set; }
        public string responseCode { get; set; }
        public Feelist[] feeList { get; set; }
        public string defaultFee { get; set; }
    }

    public class Feelist
    {
        public string fee { get; set; }
    }

    public class Intchngfee
    {
        public string feeCode { get; set; }
        public string feeDesc { get; set; }
        public string feeDirection { get; set; }
        public Feedetail[] feeDetails { get; set; }
    }

    public class Feedetail
    {
        public string tranAmtRangeMax { get; set; }
        public string tranAmtRangeMin { get; set; }
        public string percentFee { get; set; }
        public string flatFee { get; set; }
        public string effctvFrom { get; set; }
        public string effctvTo { get; set; }
    }
}

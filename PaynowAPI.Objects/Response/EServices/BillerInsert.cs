using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Response.EServices
{

    public class AdditonalInfo
    {
        public string paramName { get; set; }
        public string dataType { get; set; }
        public string optional { get; set; }
    }

    public class AmtBreakupList
    {
        public string amtBreakup { get; set; }
    }

    public class BillerPymtChnl
    {
        public string paymentChannel { get; set; }
        public string maxLimit { get; set; }
        public string minLimit { get; set; }
    }

    public class BillerPymtMode
    {
        public string paymentMode { get; set; }
        public string maxLimit { get; set; }
        public string minLimit { get; set; }
    }

    public class CustomerParam
    {
        public string paramName { get; set; }
        public string dataType { get; set; }
        public string optional { get; set; }
        public string minLength { get; set; }
        public string maxLength { get; set; }
        public string regex { get; set; }
    }

    public class FeeDetail
    {
        public string tranAmtRangeMax { get; set; }
        public string tranAmtRangeMin { get; set; }
        public string percentFee { get; set; }
        public string flatFee { get; set; }
        public string effctvFrom { get; set; }
        public string effctvTo { get; set; }
    }

    public class FeeList
    {
        public string fee { get; set; }
    }

    public class IntChngFee
    {
        public string feeCode { get; set; }
        public string feeDesc { get; set; }
        public string feeDirection { get; set; }
        public List<FeeDetail> feeDetails { get; set; }
    }

    public class IntFeeConf
    {
        public string mti { get; set; }
        public string paymentMode { get; set; }
        public string paymentChannel { get; set; }
        public string responseCode { get; set; }
        public List<FeeList> feeList { get; set; }
        public string defaultFee { get; set; }
    }

    public class ReponseParam
    {
        public List<AmtBreakupList> amtBreakupList { get; set; }
    }

    public class BillerInsert
    {
        public string billerId { get; set; }
        public string billerName { get; set; }
        public string billerAliasName { get; set; }
        public string billerCategoryName { get; set; }
        public string billerSubCategoryName { get; set; }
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
        public List<BillerPymtMode> billerPymtModes { get; set; }
        public List<BillerPymtChnl> billerPymtChnls { get; set; }
        public List<CustomerParam> customerParams { get; set; }
        public List<ReponseParam> reponseParams { get; set; }
        public List<AdditonalInfo> additonalInfo { get; set; }
        public List<IntFeeConf> intFeeConf { get; set; }
        public List<IntChngFee> intChngFee { get; set; }
        public string status { get; set; }
        public string billerResponseType { get; set; }
    }
}

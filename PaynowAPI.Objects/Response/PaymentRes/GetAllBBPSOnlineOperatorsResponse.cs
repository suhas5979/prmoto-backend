using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.PaymentRes
{

    public class GetAllBBPSOnlineOperatorCustomerParam
    {
        public string paramName { get; set; }
        public string dataType { get; set; }
        public string optional { get; set; }
        public string minLength { get; set; }
        public string maxLength { get; set; }
        public string regex { get; set; }
    }

    public class GetAllBBPSOnlineOperatorItem
    {
        public string bId { get; set; }
        public string billerId { get; set; }
        public string billerName { get; set; }
        public string billerAliasName { get; set; }
        public string billerMode { get; set; }
        public string imagePath { get; set; }
        public string fetchRequirement { get; set; }
        public List<GetAllBBPSOnlineOperatorCustomerParam> customerParams { get; set; }
        public string stateId { get; set; }
        public string stateName { get; set; }
    }

    public class GetAllBBPSOnlineOperatorsResponse
    {
        public string responseCode { get; set; }
        public string responseMsg { get; set; }
        public List<GetAllBBPSOnlineOperatorItem> data { get; set; }
    }

    public class GetAllBBPSOnlineOperatorSPItem
    {
        [Key]
        public string bId { get; set; }
        public string billerId { get; set; }
        public string billerName { get; set; }
        public string billerAliasName { get; set; }
        public string billerMode { get; set; }
        public string imagePath { get; set; }
        public string fetchRequirement { get; set; }
        public string customerParams { get; set; }
        public string stateId { get; set; }
        public string stateName { get; set; }
    }






}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.Order
{
    public class GetSettlementConfigurationResponse
    {
    }

    public class GetSettlementConfigurationSPResponse
    {
        // id  settlementCycle  settlementDay  createdOn            updatedOn
        [Key]
        public string id { get; set; }
        public string settlementCycle { get; set; }
        public string settlementDay { get; set; }
        public string createdOn { get; set; }
        public string updatedOn { get; set; }
    }

    public class GetFreeItemSPResponse
    {
        // id  settlementCycle  settlementDay  createdOn            updatedOn
        [Key]
        public string id { get; set; }
        public string order_item { get; set; }
    }

    public class GetCouponCodesSPResponse
    {
        //  id  coupon_code    discount  discount_type  min_amount  coupon_title         coupon_description                   discountedAmount  discountApplicable
        [Key]
        public string id { get; set; }
        public string coupon_code { get; set; }
        public string discount { get; set; }
        public string discount_type { get; set; }
        public string min_amount { get; set; }
        public string coupon_title { get; set; }
        public string coupon_description { get; set; }
        public string discountAmount { get; set; }
        public string discountedAmount { get; set; }
        public string discountApplicable { get; set; }
    }
}

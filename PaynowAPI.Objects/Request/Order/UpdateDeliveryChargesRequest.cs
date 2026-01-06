using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.Order
{
    public class UpdateDeliveryChargesRequest
    {
        public string userid { get; set; }
        public string charges { get; set; }
        public string fromAmount { get; set; }
        public string toAmount { get; set; }
        public string chargeType { get; set; }
    }

    public class UpdateDiscountRequest
    {
        public string userid { get; set; }
        public string discount { get; set; }
        public string fromAmount { get; set; }
        public string toAmount { get; set; }
        public string maxDiscount { get; set; }
        public string discountType { get; set; }
        public string orderType { get; set; }
        public string singleUse { get; set; }
    }

    public class GetDeliveryChargesRequest
    {
        public string userid { get; set; }
    }


    public class DeleteDiscountRequest
    {
        public string userid { get; set; }
        public string discountId { get; set; }
    }

    public class DeleteDeliveryChargesRequest
    {
        public string userid { get; set; }
        public string chargeId { get; set; }
    }

    public class UpdateOrderChargesRequest
    {
        public string userid { get; set; }
        public string charges { get; set; }
        public string fromAmount { get; set; }
        public string toAmount { get; set; }
        public string chargeType { get; set; }
        public string chargeOn { get; set; }
    }

    public class GetOrderChargesRequest
    {
        public string userid { get; set; }
    }

    public class GetSettlementConfigRequest
    {
        public string userid { get; set; }
    }


    public class GetCouponCodesRequest
    {
        public string userid { get; set; }
        public string orderType { get; set; }
        public string amount { get; set; }
    }

    public class GetMerchantOffersRequest
    {
        public string userid { get; set; }
    }

    public class GetLoyaltyPointsRequest
    {
        public string userid { get; set; }
        public string customerMobile { get; set; }
    }

    public class GetRestaurantTimingRequest
    {
        public string userid { get; set; }
    }

    public class ApplyCouponCodeRequest
    {
        public string orderid { get; set; }
        public string couponCode { get; set; }
    }

    public class ApplyLoyaltyPointsRequest
    {
        public string orderid { get; set; }
        public string points { get; set; }
    }


    public class ChangeItemAvailabilityRequest
    {
        public string userid { get; set; }
        public string itemId { get; set; }
        public bool homeDelivery { get; set; }
        public bool takeaway { get; set; }
        public bool dining { get; set; }
    }

    public class ChangePaymentModeRequest
    {
        public string orderid { get; set; }
        public string paymentMode { get; set; }
        public string paymentCollectedBy { get; set; }
        public string remarks { get; set; }
    }

    public class CreateMerchantCouponCodeRequest
    {
        // userid, couponCode, discount, discountType, minAmount, maxDiscount, couponTitle, couponDiscription 
        public string userid { get; set; }
        public string couponCode { get; set; }
        public string discount { get; set; }
        public string discountType { get; set; }
        public string minOrderAmount { get; set; }
        public string maxDiscountAmount { get; set; }
        public string couponTitle { get; set; }
        public string couponDiscription { get; set; }
        public string singleUse { get; set; }
    }

    public class DisableMerchantCouponCodeRequest
    {
        // userid, couponCode, discount, discountType, minAmount, maxDiscount, couponTitle, couponDiscription 
        public string userid { get; set; }
        public string couponId { get; set; }
        public string operation { get; set; }
    }

    public class UpdateMerchantLoyaltyPointsConfigRequest
    {
        public string userid { get; set; }
        public string points { get; set; }
        public string value { get; set; }
    }

    public class UpdateRestaurantTimingRequest
    {
        public string userid { get; set; }
        public string opening { get; set; }
        public string closing { get; set; }
        public string weekOff { get; set; }
    }


}

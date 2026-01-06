using PaynowAPI.Objects.DbModel.SP_Flights;
using PaynowAPI.Objects.Entities.Flight;
using PaynowAPI.Objects.Request;
using PaynowAPI.Objects.Request.FlightsReq;
using PaynowAPI.Objects.Request.NotificationReq;
using PaynowAPI.Objects.Request.Order;
using PaynowAPI.Objects.Request.PaymentReq;
using PaynowAPI.Objects.Request.PmsReq;
using PaynowAPI.Objects.Request.SalesReq;
using PaynowAPI.Objects.Request.User;
using PaynowAPI.Objects.Request.Whatsapp;
using PaynowAPI.Objects.Response;
using PaynowAPI.Objects.Response.FlightsRes;
using PaynowAPI.Objects.Response.NotificationRes;
using PaynowAPI.Objects.Response.Order;
using PaynowAPI.Objects.Response.PaymentRes;
using PaynowAPI.Objects.Response.PmsRes;
using PaynowAPI.Objects.Response.Transactions;
using PaynowAPI.Objects.Response.User;
using PaynowAPI.Objects.Response.Whatsapp;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace PaynowAPI.BusinessService.Interfaces.Order
{
    public interface IOrder
    {

        Task<IEnumerable<AuthenticateResponse>> authorization(string authHeader, string ip);

        Task<IEnumerable<GetWhatsappCredentialsSPResponse>> getWhatsappCredentials(string userid, string secret);
        // Task<IEnumerable<GetWhatsappCredentialsSPResponse>> getWhatsappCredentials(string userid, string secret);

        Task<IEnumerable<GetAllOrdersDataSPResponse>> getOrderDataV1(string userid);

        Task<IEnumerable<GetOrderAnalyticsSP3Response>> getOrderAnalyticsV1(string userid);
        Task<IEnumerable<GeneratePaymentIntentSPResponse>> generatePaymentLink(string userid, string orderid);

        Task<IEnumerable<GeneratePaymentIntentSPResponse>> generatePaymentLinkV2(string userid, string orderid);

        Task<IEnumerable<GeneratePaymentIntentSPResponse>> deliveryDetailsV1(string orderId, string type, string p1, string p2, string p3);
        Task<IEnumerable<AddCampaignContactSPResponse>> updateOrderTrackId(string orderId, string trackId, string response);
        Task<IEnumerable<GeneratePayinLinkSPResponse>> generatePayinLink(string userid, string refId, string amount, string purpose);

        Task<IEnumerable<AddCatalogItemUploadSPResponse>> generateOrder(string userid);

        Task<IEnumerable<InsertCatelogOrderSPResponse>> insertCatelogOrder(string userid, string productId, string productName, string quantity, string itemPrice, string currency, string custMobile, string custName, string apiRes, string orderId, string phoneNumberId, string trackId);

        Task<IEnumerable<InsertCatelogOrderSPResponse>> addItemToCart(string userid, string productId, string productName, string quantity, string itemPrice, string currency, string custMobile, string custName, string apiRes, string orderId, string phoneNumberId, string trackId, string action, string itemImage, string actualName, string sizeWords,string customization, string createdOn = "whatsapp");
        Task<IEnumerable<InsertCatelogOrderSPResponse>> removeItemFromCart(string userid, string productId, string productName, string quantity, string itemPrice, string currency, string custMobile, string custName, string apiRes, string orderId, string phoneNumberId, string trackId, string action, string itemImage , string actualName, string sizeWords, string customization, string createdOn = "whatsapp");

        Task<IEnumerable<InsertCatelogOrderSPResponse>> placePosOrderV1(string userid, string productId, string productName, string quantity, string itemPrice, string currency, string custMobile, string custName, string apiRes, string orderId, string phoneNumberId, string trackId, string action, string itemImage, string actualName, string sizeWords, string customization, string status, string paymentMode, string address, string tableNo, string dailyOrderNumber, string createdOn = "whatsapp");

        Task<IEnumerable<InsertCatelogOrderSPResponse>> printKotV1(string orderId, string orderType);
        Task<IEnumerable<InsertCatelogOrderSPResponse>> placePosOrderMainV1(string userid, string custMobile, string custName, string orderId, string subTotal, string status, string paymentMode, string deliveryAddress, string tableNo, string dailyOderNo);

        Task<IEnumerable<InsertCatelogOrderSPResponse>> placePosOrderMainV2(string userid, string custMobile, string custName, string orderId, string subTotal, string status, string paymentMode, string deliveryAddress, string tableNo, string dailyOderNo);
        // Task<IEnumerable<GetPosOrderDetailsPlacePosOrdersSPResponse>> placePosOrderMainV2(string userid, string custMobile, string custName, string orderId, string subTotal, string status, string paymentMode, string deliveryAddress, string tableNo, string dailyOderNo);
        Task<IEnumerable<InsertCatelogOrderSPResponse>> generateDailyOrderNumberV1(string userid);

        Task<IEnumerable<InsertCatelogOrderSPResponse>> clearCartPosV1(string orderId);

        Task<IEnumerable<InsertCatelogOrderSPResponse>> insertPaymentRecordPosV1(string userid, string orderid, string amount, string paymentMode);
        Task<IEnumerable<GeneratePaymentIntentSPResponse>> updatePaymentLink(string userid, string orderid, string virtualAcc, string virtualIfsc, string paymentLink);

        Task<IEnumerable<GetWhatsappConversationSPResponse2>> insertWhatsappConversationV3(string userid, string contact, string message, string messageId, string sender, string messageType, string replyTo);

        Task<IEnumerable<GeneratePaymentIntentSPResponse>> orderPaymentCaptured(string utr, string accNo, string mode, string sender, string amount, string response);

        Task<IEnumerable<GetOrderDeliveryInfoSPResponse>> getOrderDeliveryInfo(string userid, string orderid, string platform);

        Task<IEnumerable<GeneratePaymentIntentSPResponse>> assignDeliveryPerson(string userid, string orderid, string deliveryPerson);
        Task<IEnumerable<GeneratePaymentIntentSPResponse>> deleteDeliveryPerson(string deliveryPerson);

        Task<IEnumerable<GetReceiptDataSPResponse>> getReceiptData(string orderid);
        Task<IEnumerable<GetPrintReceiptDataSPResponse>> getPrintReceiptData(string orderid);

        Task<IEnumerable<GetPrintReceiptDataSPResponseV2>> getPrintReceiptDataV2(string orderid);

        Task<IEnumerable<GetCartDetailsSPResponse>> getCartDetailsV1(string orderid);

        Task<IEnumerable<GetPosOrderDetailsSPResponse>> getPosOrderDetailsV1(string orderid);

        Task<IEnumerable<GetPosOrderItemsSPResponse>> getPosOrderItemsV1(string orderid);

        Task<IEnumerable<GetPosOrderMainSPResponse>> getPosOrderMainV1(string orderid);

        Task<GetPosOrderMainDetailsResponse> getPosOrderMainDetailsV1(string orderId);

        Task<IEnumerable<AddCampaignContactSPResponse>> getOrderLinkStatusV1(string orderId);

        Task<IEnumerable<GetPrintReceiptDataSPResponseV2>> getPrintReceiptDataV3(string orderid);

        Task<IEnumerable<GeneratePaymentIntentSPResponse>> editReceiptData(string userid, string address, string phone_no, string gst, string tagLine1, string tagLine2, string watermark1, string watermark2);


        Task<IEnumerable<GetOrderAnalyticsSP1Response>> getOrderAnalytics(string userid, string interval);

        Task<IEnumerable<GetOrderAnalyticsSP2Response>> getOrderAnalytics2(string userid, string interval);

        Task<IEnumerable<GetOrderSummaryDataSPResponse>> getOrderSummaryReport(string userid, string fromDate, string toDate);

        Task<IEnumerable<GetOrderSummaryDataV1SPResponse>> getOrderSummaryReportV1(string userid, string fromDate, string toDate);

        Task<IEnumerable<GetOrderSummaryDataV1SPResponse>> getPosOrderSummaryReportV1(string userid, string fromDate, string toDate);

        Task<IEnumerable<AddRestaurantTableSPResponse>> addRestaurantTable(string userid, string table);

        Task<IEnumerable<GetRestaurantTableSPResponse>> getRestaurantTable(string userid);

        Task<IEnumerable<AddRestaurantTableSPResponse>> updateDeliveryProvider(string userid, string deliveryProvider);

        Task<IEnumerable<AddRestaurantTableSPResponse>> updatePrintConfig(string userid, string config);

        Task<IEnumerable<AddRestaurantTableSPResponse>> getDeliveryProvider(string userid, string secret);

        Task<IEnumerable<GetPendingOrdersSPResponse>> getPendingOrders(string status);

        Task<IEnumerable<AddRestaurantTableSPResponse>> updatePendingOrders(string orderid, string status, string statusType);

        Task<IEnumerable<AddRestaurantTableSPResponse>> updateDeliveryPartnerDetailsV1(string orderid, string deliveryPartner, string deliveryPartnerStatus, string deliveryPersonName, string deliveryPersonMobile);

        Task<IEnumerable<GeneratePaymentIntentSPResponse>> calculateDeliveryChargesAndDiscountV1(string orderid, string orderType);

        Task<IEnumerable<GetOrderDetailsByOrderIdSPResponse>> getOrderDetailsByOrderIdV1(string orderid);

        Task<IEnumerable<AddRestaurantTableSPResponse>> updateDeliveryChargesV1(string userid, string charges, string fromAmount, string toAmount, string chargeType);

        Task<IEnumerable<AddRestaurantTableSPResponse>> updateDiscountV1(string userid, string charges, string fromAmount, string toAmount, string chargeType, string orderType, string maxDiscount);

        Task<IEnumerable<GetOrderDiscountSPResponse>> getOrderDiscountV1(string userid);

        Task<IEnumerable<GetDeliveryChargesSPResponse>> getDeliveryChargesV1(string userid);


        Task<IEnumerable<AddRestaurantTableSPResponse>> deleteDiscountV1(string userid, string discountId);
        Task<IEnumerable<AddRestaurantTableSPResponse>> deleteDeliveryChargesV1(string userid, string discountId);

        Task<IEnumerable<AddRestaurantTableSPResponse>> updateOrderChargesV1(string userid, string charges, string fromAmount, string toAmount, string chargeType, string chargeOn);


        Task<IEnumerable<GetOrderChargesSPResponse>> getOrderChargesV1(string userid);

        Task<IEnumerable<GetSettlementConfigurationSPResponse>> getSettlementConfigV1(string userid);

        Task<IEnumerable<GetFreeItemSPResponse>> getFreeItemsV1(string userid, string amount, string orderType);

        Task<IEnumerable<AddRestaurantTableSPResponse>> addFreeItemsV1(string userid, string minAmount, string itemId, string item,string singleUse);

        Task<IEnumerable<GetCouponCodesSPResponse>> getCouponCodesV1(string userid, string amount, string orderType);

        Task<IEnumerable<GetMerchantOffersSPResponse>> getMerchantOffersV1(string userid);

        Task<IEnumerable<GetCouponCodeSPResponse>> getMerchantCouponCodesV1(string userid);

        Task<IEnumerable<AddRestaurantTableSPResponse>> applyCouponCodeV1(string orderid, string couponCode);

        Task<IEnumerable<AddRestaurantTableSPResponse>> changePaymentMode(string orderid, string paymentMode, string collectedBy, string remark);

        Task<IEnumerable<AddRestaurantTableSPResponse>> createMerchantCouponCodeV1(string userid, string couponCode, string discount, string discountType, string minAmount, string maxDiscount, string couponTitle, string couponDiscription, string SingleUse);

        Task<IEnumerable<AddRestaurantTableSPResponse>> disableMerchantCouponCodeV1(string userid, string couponId, string operation);
        Task<IEnumerable<GetMerchantLoyaltyPointsConfigSPResponse>> getMerchantLoyaltyPointsConfigV1(string userid);

        Task<IEnumerable<AddRestaurantTableSPResponse>> updateMerchantLoyaltyPointsConfigV1(string userid, string points, string value);

        Task<IEnumerable<GetLoyaltyPointsSPResponse>> getgetLoyaltyPointsV1(string userid, string custMobile);

        Task<IEnumerable<AddRestaurantTableSPResponse>> updateRestaurantTimingV1(string userid, string opening, string closing, string weekOff);

        Task<IEnumerable<GetRestaurantTimingSPResponse>> getRestaurantTimingV1(string userid);

        Task<IEnumerable<AddRestaurantTableSPResponse>> applyLoyaltyPointsV1(string orderid, string couponCode);

        Task<IEnumerable<AddRestaurantTableSPResponse>> changeItemAvailabilityV1(string userid, string itemId, string homeDelivery, string takeaway, string dining);

        Task<IEnumerable<AddRestaurantTableSPResponse>> insertCatalogItemV1(
          string userid, string item_name, string item_id, string status, string item_description,
          string dish, string photo, string item_name_trans, string item_description_trans,
          string category, string ratings, string price, string discount, string discount_price,
          string size, string size_id, string size_trans, string icon_dish, string position,
          string cat_id, string category_name, string sub_category, string category_description,
          string customizations);

        Task<IEnumerable<GetCatalogItemSPResponse>> getCatalogItemsV1(string userid, string orderType);

        Task<IEnumerable<AddRestaurantTableSPResponse>> insertCatalogItemsV1(string fk_user_id, string item_name, string item_description, string dish, string photo, string item_name_tans, string item_description_trans, string category, int ratings, int price, int discount, int discount_price, string size, string size_trans, string icon_dish, string position, string category_name, string sub_category, string category_description);

        Task<IEnumerable<AddRestaurantTableSPResponse>> updateCatalogItemsV1(string userid, string itemId, string sizeId, string itemName, string category, string size, string sellingPrice, string homeDeliveryPrice, string takewayPrice, string diningPrice, string taxPercentage);
        Task<IEnumerable<AddRestaurantTableSPResponse>> updateStockV1(string userid, string id, string type, string stock, string inStock);

        Task<IEnumerable<AddRestaurantTableSPResponse>> updateCustomizationV1(string userid, string id, string type, string customization);

        Task<IEnumerable<GetCustomerListSPResponse>> getCustomerListV1(string userid, string digit);

        Task<IEnumerable<FetchCustomerDetailsSPResponse>> fetchCustomerV1(string userid, string digit);

        Task<IEnumerable<FetchCustomerAddressSPResponse>> fetchCustomerAddressV1(string userid, string digit);

        Task<IEnumerable<GetPosOrdersSPResponse>> getPosOrdersOrders(string userid, string secret, string status, string fromDate, string toDate);

        Task<IEnumerable<GetPosOrdersV2SPResponse>> getPosOrdersOrdersV2(string userid, string status, string fromDate, string toDate);

        Task<IEnumerable<GetPosOrdersV3SPResponse>> getPosOrdersV3(string userid, string status, string fromDate, string toDate, string pageIndex, string recordsPerPage);
        Task<IEnumerable<OrderDetailsSPResponse>> getOrderDetailsV1(string orderid, string purpose = "");

        Task<IEnumerable<AddRestaurantTableSPResponse>> updateOrderPaymentStatus(string orderid, string status);

        Task<IEnumerable<AddRestaurantTableSPResponse>> addDeliveryAddress(string userid, string custMobile, string custName, string address, string addressJson);

        Task<IEnumerable<AddRestaurantTableSPResponse>> updateOrderTypeOptionsV1(string userid, string orderType, string status);

        Task<IEnumerable<GetOrderTypeOptionsSPResponse>> getOrderTypeOptionsV1(string userid);

        Task<IEnumerable<AddRestaurantTableSPResponse>> updateCustomerNameV1(string userid, string custMobile, string custName, string billingName, string address, string orderId);

        Task<IEnumerable<AddRestaurantTableSPResponse>> addRestaurantRoomV1(string userid, string roomNumber);

        Task<IEnumerable<AddRestaurantTableSPResponse>> addPaymentMethodToPosOrderV1(string orderid, string paymentMethod);

        Task<IEnumerable<AddRestaurantTableSPResponse>> setDefaultDeliveryAddressV1(string userid, string custMobile, string address);

        Task<IEnumerable<GetPosDiscountListSPResponse>> getPosDiscountListV1(string userid, string amount, string orderType);

        Task<IEnumerable<GetPosDiscountListV2SPResponse>> getPosDiscountListV2(string userid);

        Task<IEnumerable<AddRestaurantTableSPResponse>> selectDiscountPosOrderV1(string orderId, string discountId);

        Task<IEnumerable<AddRestaurantTableSPResponse>> removeDiscountPosOrderV1(string orderId, string discountId);

        Task<IEnumerable<GetBestSellingProductsSPResponse>> getBestSellingProductsV1(string userid, string interval, string platform);

        Task<IEnumerable<GetRestaurantRoomsSPResponse>> getRestaurantRoomsV1(string userid);

        Task<IEnumerable<GetPosPaymentMethodsSPResponse>> getPosPaymentMethodsV1(string userid);

        Task<IEnumerable<GetPosOrderCustomizationsSPResponse>> getPosOrderCustomizationsV1(string userid);

        Task<IEnumerable<AddRestaurantTableSPResponse>> cancelPosOrderV1(string orderid, string reason, string platform);

        Task<IEnumerable<AddRestaurantTableSPResponse>> addPrinterCodeToItemV1(string userid, string itemId, string printerCode, string printerAlias);

        Task<IEnumerable<AddRestaurantTableSPResponse>> updatePosDiscountV1(string userid, string discount, string chargeType, string orderType);

        Task<IEnumerable<AddRestaurantTableSPResponse>> deletePosDiscountV1(string userid, string discountId);

        Task<IEnumerable<AddRestaurantTableSPResponse>> addPaymentMethodOptionPosV1(string userid, string paymentMethod);
        Task<IEnumerable<AddRestaurantTableSPResponse>> deletePaymentMethodOptionPosV1(string userid, string paymentMethodId);

        Task<IEnumerable<AddRestaurantTableSPResponse>> addCustomizationPosV1(string userid, string customization, string customizationType);

        Task<IEnumerable<AddRestaurantTableSPResponse>> deleteCustomizationPosV1(string userid, string customizationId);

        Task<IEnumerable<AddRestaurantTableSPResponse>> changeCustomerOrderV1(string userid, string orderId, string custMobile, string custName, string platform);

        Task<IEnumerable<AddRestaurantTableSPResponse>> addPrinterV1(string userid, string printerName, string printerAlias);

        Task<IEnumerable<GetOrderPrintersSPResponse>> getPrintersV1(string userid);

        Task<IEnumerable<GetMediaGallarySPResponse>> getMediaGalleryV1(string userid, string directory);

        Task<IEnumerable<GetOrderReceiptDetailsV1SPResponse>> getReceiptDetailsV1(string orderid, string platform);

        Task<IEnumerable<GetOrderReceiptDetailsItemV1SPResponse>> getReceiptDetailsItemsV1(string orderid, string platform);

        Task<IEnumerable<AddRestaurantTableSPResponse>> insertImageGalleryV1(string userid, string filename, string filecode, string parentid, string fileurl, string filetype);
        Task<IEnumerable<AddRestaurantTableSPResponse>> updateImageGalleryV1(string userid, string filecode);


    }
}





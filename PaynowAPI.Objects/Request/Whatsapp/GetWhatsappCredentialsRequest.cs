using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.Whatsapp
{
    public class GetWhatsappCredentialsRequest
    {
        public string userid { get; set; }
        public string secret { get; set; }
        public string fromdate { get; set; }
        public string todate { get; set; }
        public List<string> status { get; set; }
    }

    public class GetWhatsappNumbersRequest
    {
        public string userid { get; set; }
        public string secret { get; set; }
    }

    public class GetCalalogueOrdersByPartnerRequest
    {
        public string userid { get; set; }
        public string partner { get; set; }
        public string fromdate { get; set; }
        public string todate { get; set; }
    }

    public class GetCustomerListRequest
    {
        public string userid { get; set; }
        public string digit { get; set; }
    }

    public class FetchCustomerRequest
    {
        public string userid { get; set; }
        public string custMobile { get; set; }
    }

    public class GetPosDiscountListRequest
    {
        public string userid { get; set; }
        public string amount { get; set; }
        public string orderType { get; set; }
    }

    public class GetPosDiscountListV2Request
    {
        public string userid { get; set; }
    }


    public class AddDeliveryAddressRequest
    {
        public string userid { get; set; }
        public string custName { get; set; }
        public string custMobile { get; set; }
        public AddDeliveryAddressModelRequest address { get; set; }
    }

    public class UpdateOrderTypeOptionsRequest
    {
        public string userid { get; set; }
        public string orderType { get; set; }
        public string status { get; set; }
    }

    public class GetOrderTypeOptionsRequest
    {
        public string userid { get; set; }
    }

    public class UpdateCustomerNameRequest
    {
        public string userid { get; set; }
        public string custMobile { get; set; }
        public string custName { get; set; }
        public string billingName { get; set; }
        public string address { get; set; }
        public string orderId { get; set; }
    }

    public class CancelOrderRequest
    {
        public string orderid { get; set; }
        public string reason { get; set; }
        public string platform { get; set; }
    }

    public class AddPrinterCodeToItemRequest
    {
        public string userid { get; set; }
        public string itemId { get; set; }
        public string printerCode { get; set; }
        public string printerAlias { get; set; }
    }

    public class UpdatePosDiscountV1Request
    {
        public string userid { get; set; }
        public string discount { get; set; }
        public string orderType { get; set; }
        public string chargeType { get; set; }
    }

    public class DeletePosDiscountV1Request
    {
        public string userid { get; set; }
        public string discountId { get; set; }
    }

    public class AddPaymentMethodOptionPosV1Request
    {
        public string userid { get; set; }
        public string paymentMethod { get; set; }
    }

    public class DeletePaymentMethodOptionPosV1Request
    {
        public string userid { get; set; }
        public string paymentMethodId { get; set; }
    }

    public class AddCustomizationPosV1Request
    {
        public string userid { get; set; }
        public string customization { get; set; }
        public string customizationType { get; set; }
    }

    public class DeleteCustomizationPosV1Request
    {
        public string userid { get; set; }
        public string customizationId { get; set; }
    }

    public class ChangeCustomerOrderV1Request
    {
        public string userid { get; set; }
        public string orderId { get; set; }
        public string custMobile { get; set; }
        public string custName { get; set; }
        public string platform { get; set; }
    }


    public class AddPrinterRequest
    {
        public string userid { get; set; }
        public string printerName { get; set; }
        public string printerAlias { get; set; }
        public string deviceName { get; set; }
        public string deviceNumber { get; set; }
    }

    public class GetPrintersRequest
    {
        public string userid { get; set; }
    }

    public class AddRestaurantRoomRequest
    {
        public string userid { get; set; }
        public string roomNumber { get; set; }
    }

    public class AddPaymentMethodToPosOrderRequest
    {
        public string orderid { get; set; }
        public string paymentMethod { get; set; }
    }

    public class SetDefaultDeliveryAddressRequest
    {
        public string userid { get; set; }
        public string address { get; set; }
        public string custMobile { get; set; }
    }

    public class SetDiscountPosOrderRequest
    {
        public string orderId { get; set; }
        public string discountId { get; set; }
    }

    public class AddDeliveryAddressModelRequest
    {
        public string in_pin_code { get; set; }
        public string building_name { get; set; }
        public string landmark_area { get; set; }
        public string address { get; set; }
        public string tower_number { get; set; }
        public string city { get; set; }
        public string name { get; set; }
        public string phone_number { get; set; }
        public string house_number { get; set; }
        public string floor_number { get; set; }
        public string state { get; set; }
    }

    public class GetBestSellingProductsRequest
    {
        public string userid { get; set; }
        public string interval { get; set; }
        public string platform { get; set; }
    }

    public class GetRestaurantRoomsRequest
    {
        public string userid { get; set; }
    }
}

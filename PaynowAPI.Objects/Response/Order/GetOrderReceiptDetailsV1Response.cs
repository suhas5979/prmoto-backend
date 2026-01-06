using PaynowAPI.Objects.Request.Order;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;

namespace PaynowAPI.Objects.Response.Order
{
    public class GetOrderReceiptDetailsV1Response
    {
        [Key]
        public string orderId { get; set; }
        public string custMobile { get; set; }
        public string orderDate { get; set; }
        public string amountPaid { get; set; }
        public string organizationLogo { get; set; }
        public string organizationName { get; set; }
        public string qrLink { get; set; }
        public string gst { get; set; }
        public string organizationAddress { get; set; }
        public string watermark { get; set; }
        public string organizationMobile { get; set; }
        public string orderStatus { get; set; }
        public string paymentStatus { get; set; }
        public string deliveryStatus { get; set; }
        public string deliveryPersonName { get; set; }
        public string deliveryPersonMobile { get; set; }
        public string deliveryFee { get; set; }
        public string discountAmount { get; set; }
        public string couponCode { get; set; }
        public string loyaltyPointsDiscount { get; set; }
        public string deliveryAddress { get; set; }
        public string tableNo { get; set; }
        public string orderGst { get; set; }
        public List<GetOrderReceiptDetailsItemV1SPResponse> items { get; set; }
    }

    public class GetOrderReceiptDetailsV1SPResponse
    {
        [Key]
        public string orderId { get; set; }
        public string userid { get; set; }
        public string custMobile { get; set; }
        public string orderDate { get; set; }
        public string amountPaid { get; set; }
        public string organizationLogo { get; set; }
        public string organizationName { get; set; }
        public string qrLink { get; set; }
        public string gst { get; set; }
        public string organizationAddress { get; set; }
        public string watermark { get; set; }
        public string organizationMobile { get; set; }
        public string orderStatus { get; set; }
        public string paymentStatus { get; set; }
        public string deliveryStatus { get; set; }
        public string deliveryPersonName { get; set; }
        public string deliveryPersonMobile { get; set; }
        public string deliveryFee { get; set; }
        public string discountAmount { get; set; }
        public string couponCode { get; set; }
        public string loyaltyPointsDiscount { get; set; }
        public string deliveryAddress { get; set; }
        public string tableNo { get; set; }
        public string orderGst { get; set; }
        public string coupon_code_discount { get; set; }
        public string address_json { get; set; }
        public string customer_name { get; set; }
        public string daily_order_number { get; set; }
        public string order_type { get; set; }
        


        public GetOrderReceiptDetailsV1Response toReceiptDetails(List<GetOrderReceiptDetailsItemV1SPResponse> items)
        {
            var receiptDetails = new GetOrderReceiptDetailsV1Response
            {
                amountPaid = this.amountPaid,
                couponCode = this.couponCode,
                custMobile = this.custMobile,
                deliveryAddress = this.deliveryAddress,
                deliveryPersonMobile = this.deliveryPersonMobile,
                deliveryFee = this.deliveryFee,
                deliveryPersonName = this.deliveryPersonName,
                deliveryStatus = this.deliveryStatus,
                discountAmount = this.discountAmount,
                gst = this.gst,
                loyaltyPointsDiscount = this.loyaltyPointsDiscount,
                orderDate = this.orderDate ,
                orderId = this.orderId,
                orderStatus = this.orderStatus,
                organizationAddress = this.organizationAddress,
                organizationLogo = this.organizationLogo,
                organizationMobile = this.organizationMobile,
                organizationName = this.organizationName,
                paymentStatus = this.paymentStatus,
                qrLink = this.qrLink,
                tableNo = this.tableNo,
                watermark = this.watermark,
                items = items,
                orderGst = this.orderGst

            };

            return receiptDetails;
        }

        public SendWhatsappReceiptAPIRequest toSendReceiptDetails(GetOrderReceiptDetailsV1SPResponse util, List<GetOrderReceiptDetailsItemV1SPResponse> items)
        {
            var apiRequest = new SendWhatsappReceiptAPIRequest
            {
                reciptDetails = new SendWhatsappReceiptAPIReciptDetails
                {
                    address = util.organizationAddress,
                    business_name = util.organizationName,
                    gst = util.gst,
                    phone_no = util.organizationMobile,
                    tag_line1 = "Managed By Anlook"
                },
                item = new SendWhatsappReceiptAPIItem
                {
                    delivery_person_name = util.deliveryPersonName,
                    delivery_partner_status = util.deliveryStatus,
                    address_json = util.deliveryAddress,
                    address_line = util.deliveryAddress,
                    charges = "0",
                    coupon_code = util.couponCode,
                    coupon_code_discount = "0",
                    coupon_applied = "N",
                    customer_mobile = util.custMobile,
                    customer_name = util.customer_name,
                    delivery_fee = util.deliveryFee,
                    daily_order_id = util.daily_order_number,
                    discount_amount = util.discountAmount,
                    delivery_person_number = util.deliveryPersonMobile,
                    discount_percentage = "",
                    gst = util.orderGst,
                    gst_claim = "",
                    loyalty_points = util.loyaltyPointsDiscount,
                    loyalty_points_discount = util.loyaltyPointsDiscount,
                    orderid = util.orderId,
                    orderType = util.order_type,
                    platform = "whatsapp",
                    totalOrderPrice = util.amountPaid,
                    payment_status = util.paymentStatus,
                    pay_amount = util.amountPaid,
                    subtotal = util.amountPaid,
                    status = util.orderStatus,
                    order_charges = "0",
                    order_date = util.orderDate,
                    order_tax_gst = "0",
                    other_fee = "0",
                    payment_mode = "UPI",
                    table_no = "N",
                    tax_cgst = "0",
                    tax_sgst = "0",
                    virtual_acc = "N",
                    items = items.Select((e) =>
                    {
                        return new SendWhatsappReceiptAPIItem2
                        {
                            id = e.itemId,
                            item_price = e.itemPrice,
                            quantity = e.quantity,
                            product_id = e.itemName,
                            total_price = e.totalPrice
                        };
                    }).ToList()
                }
            };

            return apiRequest;
        }
    }

    public class GetOrderReceiptDetailsItemV1SPResponse
    {
        [Key]
        public string itemId { get; set; }
        public string quantity { get; set; }
        public string itemPrice { get; set; }
        public string totalPrice { get; set; }
        public string taxSgst { get; set; }
        public string taxCgst { get; set; }
        public string itemName { get; set; }
        public string taxSgstRate { get; set; }
        public string taxCgstRate { get; set; }
    }
}

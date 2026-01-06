using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;

namespace PaynowAPI.Objects.Response.Order
{
    public class GetCartDetailsResponse
    {
        [Key]
        public string id { get; set; }
        public string fk_user_id { get; set; }
        public string fk_catalog_id { get; set; }
        public string orderid { get; set; }
        public string orderType { get; set; }
        public string daily_order_id { get; set; }
        public string currency { get; set; }
        public string order_date { get; set; }
        public string update { get; set; }
        public string customer_mobile { get; set; }
        public string customer_name { get; set; }
        public string vendor_response { get; set; }
        public string latitude { get; set; }
        public string longitude { get; set; }
        public string status { get; set; }
        public string time { get; set; }
        public string remark { get; set; }
        public string totalOrderPrice { get; set; }
        public string address_line { get; set; }
        public string address_json { get; set; }
        public string payment_status { get; set; }
        public string delivery_partner_status { get; set; }
        public string pay_amount { get; set; }
        public string charges { get; set; }
        public string gst { get; set; }
        public string delivery_person_name { get; set; }
        public string delivery_person_number { get; set; }
        public string kitchen_note { get; set; }
        public string table_no { get; set; }
        public string delivery_fee { get; set; }
        public string other_fee { get; set; }
        public string discount_percentage { get; set; }
        public string discount_amount { get; set; }
        public string subtotal { get; set; }
        public string payment_mode { get; set; }
        public string tax_sgst { get; set; }
        public string tax_cgst { get; set; }
        // public string size_id { get; set; }
        public string order_charges { get; set; }
        public string order_tax_gst { get; set; }
        public string message_count { get; set; }
        public string message_charges { get; set; }
        public string message_charges_tax_gst { get; set; }
        public string per_message_cost { get; set; }
        public string coupon_code { get; set; }
        public string coupon_applied { get; set; }
        public string coupon_code_discount { get; set; }
        public string gst_claim { get; set; }
        public string loyalty_points { get; set; }
        public string link_status { get; set; }
        
        public List<GetCartDetailsItemResponse> items { get; set; }


    }

    public class GetCartDetailsSPResponse
    {
        [Key]
        public string id { get; set; }
        public string fk_user_id { get; set; }
        public string fk_catalog_id { get; set; }
        public string product_id { get; set; }
        public string quantity { get; set; }
        public string item_id { get; set; }
        public string item_name { get; set; }
        public string item_price { get; set; }
        public string total_price { get; set; }
        public string currency { get; set; }
        public string order_date { get; set; }
        public string update { get; set; }
        public string customer_mobile { get; set; }
        public string customer_name { get; set; }
        public string vendor_response { get; set; }
        public string latitude { get; set; }
        public string longitude { get; set; }
        public string orderid { get; set; }
        public string daily_order_id { get; set; }
        public string status { get; set; }
        public string time { get; set; }
        public string remark { get; set; }
        public string address_line { get; set; }
        public string address_json { get; set; }
        public string total_order_price { get; set; }
        public string payment_status { get; set; }
        public string pay_amount { get; set; }
        public string charges { get; set; }
        public string gst { get; set; }
        public string receipt_address { get; set; }
        public string receipt_phone { get; set; }
        public string receipt_gst { get; set; }
        public string receipt_tag_line { get; set; }
        public string receipt_watermark { get; set; }
        public string receipt_restaurant_name { get; set; }
        public string printed_on { get; set; }
        public string delivery_person_name { get; set; }
        public string delivery_person_number { get; set; }
        public string kitchen_note { get; set; }
        public string totalOrderPrice { get; set; }
        public string orderType { get; set; }

        public string table_no { get; set; }
        public string delivery_fee { get; set; }
        public string other_fee { get; set; }
        public string discount_percentage { get; set; }
        public string discount_amount { get; set; }
        public string subtotal { get; set; }
        public string size_id { get; set; }
        public string item_image { get; set; }

        public string actual_name { get; set; }
        public string size_words { get; set; }
        public string link_status { get; set; }

        public List<GetCartDetailsResponse> toCartDetails(List<GetCartDetailsSPResponse> list)
        {
            var groupedList = list.GroupBy(m => m.orderid)
                    .Select(g => new GetCartDetailsResponse
                    {
                        id = g.First().id,
                        customer_mobile = g.First().customer_mobile,
                        orderType = g.First().orderType,
                        daily_order_id = g.First().daily_order_id,
                        fk_catalog_id = g.First().fk_catalog_id,
                        customer_name = g.First().customer_name,
                        fk_user_id = g.First().fk_user_id,
                        latitude = g.First().latitude,
                        longitude = g.First().longitude,
                        order_date = g.First().order_date,
                        update = g.First().update,
                        vendor_response = g.First().vendor_response,
                        currency = g.First().currency,
                        orderid = g.First().orderid,
                        status = g.First().status,
                        time = g.First().time,
                        remark = g.First().remark,
                        address_json = g.First().address_json,
                        address_line = g.First().address_line,
                        totalOrderPrice = g.First().subtotal,
                        charges = g.First().charges,
                        gst = g.First().gst,
                        payment_status = g.First().payment_status,
                        pay_amount = g.First().pay_amount,
                        delivery_person_name = g.First().delivery_person_name,
                        delivery_person_number = g.First().delivery_person_number,
                        kitchen_note = g.First().kitchen_note,
                        delivery_fee = g.First().delivery_fee,
                        discount_amount = g.First().discount_amount,
                        discount_percentage = g.First().discount_percentage,
                        other_fee = g.First().other_fee,
                        table_no = g.First().table_no,
                        subtotal = g.First().totalOrderPrice,
                        payment_mode = "",
                        link_status = g.First().link_status,
                        items = g.Select(m => new GetCartDetailsItemResponse
                        {
                            id = m.id,
                            item_price = m.item_price,
                            product_id = m.product_id,
                            quantity = m.quantity,
                            total_price = m.total_price,
                            item_id = m.item_id,
                            item_name = m.item_name,
                            currency = "INR",
                            size_id = m.size_id,
                            itemImage = m.item_image,
                            actualName = m.actual_name,
                            sizeWords = m.size_words


                        }).ToList()
                    }).ToList();
            return groupedList;
        }

    }

    public class GetCartDetailsItemResponse
    {
        [Key]
        public string id { get; set; }
        public string product_id { get; set; }
        public string size_id { get; set; }
        public string quantity { get; set; }
        public string item_id { get; set; }
        public string item_name { get; set; }
        public string item_price { get; set; }
        public string total_price { get; set; }
        public string currency { get; set; }
        public string itemImage { get; set; }
        public string actualName { get; set; }
        public string sizeWords { get; set; }
        public string customization { get; set; }


    }

    public class GetCartDetailsKitchenReceiptResponse
    {
        [Key]
        public string receipt { get; set; }
        public string kitchen_receipt { get; set; }


    }
}

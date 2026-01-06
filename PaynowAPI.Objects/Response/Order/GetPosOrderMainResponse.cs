using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;

namespace PaynowAPI.Objects.Response.Order
{
    class GetPosOrderMainResponse
    {
    }

    public class GetPosOrderMainSPResponse
    {
        [Key]
        public string id { get; set; }
        public string daily_order_id { get; set; }
        public string fk_user_id { get; set; }
        public string fk_catalog_id { get; set; }
        public string orderType { get; set; }
        public string currency { get; set; }
        public string order_date { get; set; }
        public string update { get; set; }
        public string customer_mobile { get; set; }
        public string customer_name { get; set; }
        public string vendor_response { get; set; }
        public string latitude { get; set; }
        public string longitude { get; set; }
        public string orderid { get; set; }
        public string status { get; set; }
        public string time { get; set; }
        public string remark { get; set; }
        public string address_line { get; set; }
        public string address_json { get; set; }
        public string totalOrderPrice { get; set; }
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
        public string table_no { get; set; }
        public string delivery_fee { get; set; }
        public string other_fee { get; set; }
        public string discount_percentage { get; set; }
        public string discount_amount { get; set; }
        public string delivery_partner { get; set; }
        public string subtotal { get; set; }
        public string tax_sgst { get; set; }
        public string tax_cgst { get; set; }
        public string payment_mode { get; set; }
        public string due_amount { get; set; }
        public string billingName { get; set; }
        public string billingAddress { get; set; }
        public string billingGst { get; set; }

        public GetPosOrderMainDetailsResponse toOrderDetails(List<GetPosOrderItemsSPResponse> list)
        {

            var items = list.Select(m => new GetPosOrderDetailsMainItemResponse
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
                sizeWords = m.size_words,
                kot_quantity_printed = m.kot_quantity_printed,
                kot_quatity = m.kot_quantity,
                fullPrinted = m.quantity == m.kot_quantity_printed,
                customization = m.customization,
                printerAlias = m.printerAlias,
                printerCode = m.printerCode,
            }).ToList();
            var groupedList = new GetPosOrderMainDetailsResponse
            {
                id = this.id,
                customer_mobile = this.customer_mobile,
                orderType = this.orderType,
                daily_order_id = this.daily_order_id,
                fk_catalog_id = this.fk_catalog_id,
                customer_name = this.customer_name,
                fk_user_id = this.fk_user_id,
                latitude = this.latitude,
                longitude = this.longitude,
                order_date = this.order_date,
                update = this.update,
                vendor_response = this.vendor_response,
                currency = this.currency,
                orderid = this.orderid,
                status = this.status,
                time = this.time,
                remark = this.remark,
                address_json = this.address_json,
                address_line = this.address_line,
                totalOrderPrice = this.total_order_price,
                charges = this.charges,
                gst = this.gst,
                payment_status = this.payment_status,
                pay_amount = this.pay_amount,
                delivery_person_name = this.delivery_person_name,
                delivery_person_number = this.delivery_person_number,
                kitchen_note = this.kitchen_note,
                delivery_fee = this.delivery_fee,
                discount_amount = this.discount_amount,
                discount_percentage = this.discount_percentage,
                other_fee = this.other_fee,
                table_no = this.table_no,
                subtotal = this.totalOrderPrice,
                payment_mode = this.payment_mode,
                tax_cgst = this.tax_cgst,
                tax_sgst = this.tax_sgst,
                due_amount = this.due_amount,
                order_charges = "0.0",
                coupon_applied = "N",
                coupon_code = "N",
                coupon_code_discount = "0.0",
                delivery_partner_status = "N",
                gst_claim = "N",
                loyalty_points = "0",
                order_tax_gst = "0.0",
                billingAddress = this.billingAddress,
                billingGst = this.billingGst,
                billingName = this.billingName,
                items = items
            };
            return groupedList;
        }
    }

    //

    public class GetPosOrderMainDetailsResponse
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
        public string coupon_code { get; set; }
        public string coupon_applied { get; set; }
        public string coupon_code_discount { get; set; }
        public string gst_claim { get; set; }
        public string loyalty_points { get; set; }
        // public string link_status { get; set; }
        public string due_amount { get; set; }
        public string billingName { get; set; }
        public string billingAddress { get; set; }
        public string billingGst { get; set; }

        public List<GetPosOrderDetailsMainItemResponse> items { get; set; }


    }

    public class GetPosOrderDetailsMainItemResponse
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
        public string kot_quatity { get; set; }
        public bool fullPrinted { get; set; }
        public string kot_quantity_printed { get; set; }
        public string printerCode { get; set; }
        public string printerAlias { get; set; }

    }

}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.Order
{
    public class GetPrintReceiptDataSPResponse
    {
        [Key]
        public string id { get; set; }
        public string fk_user_id { get; set; }
        public string fk_catalog_id { get; set; }
        public string product_id { get; set; }
        public string quantity { get; set; }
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
        public string itemRow { get; set; }
        public string itemHeaderRow { get; set; }
        public string itemKitchenRow { get; set; }
        public string itemKitchenHeaderRow { get; set; }


    }

    public class GetPrintReceiptDataResponseV2
    {
        [Key]
        public string id { get; set; }
        public string fk_user_id { get; set; }
        public string fk_catalog_id { get; set; }
        public string order_date { get; set; }
        public string update { get; set; }
        public string customer_mobile { get; set; }
        public string customer_name { get; set; }
        public string vendor_response { get; set; }
        public string latitude { get; set; }
        public string longitude { get; set; }
        public string orderid { get; set; }
        public string daily_order_id { get; set; }
        public string currency { get; set; }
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
        public List<GetPrintReceiptDataSPResponseV3> items { get; set; }


    }

    public class GetPrintReceiptDataSPResponseV2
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


    }

    public class GetPrintReceiptDataSPResponseV3
    {
        [Key]
        public string id { get; set; }
        public string product_id { get; set; }
        public string quantity { get; set; }
        public string item_price { get; set; }
        public string total_price { get; set; }
        public string currency { get; set; }


    }

    public class GetPrintReceiptDataResponse
    {
        [Key]
        public string receipt { get; set; }
        public string kitchen_receipt { get; set; }


    }
}

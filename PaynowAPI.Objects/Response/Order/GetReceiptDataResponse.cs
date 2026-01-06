using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.Order
{

    public class GetReceiptDataSPResponse
    {
        [Key]
        public string id { get; set; }
        public string logo { get; set; }
        public string address { get; set; }
        public string phone_no { get; set; }
        public string tag_line1 { get; set; }
        public string tag_line2 { get; set; }
        public string watermark1 { get; set; }
        public string watermark2 { get; set; }
        public string bill_no { get; set; }
        public string gst { get; set; }
        public string business_name { get; set; }
        public string driverUrl { get; set; }
        public string autoPrint { get; set; }
        public string printOn { get; set; }
        public string printOption { get; set; }
        public string printSettings { get; set; }
        public string gstClaim { get; set; }
        public string taxGst { get; set; }
        public string taxCgst { get; set; }
        public string taxSgst { get; set; }
        public string kotEnabled { get; set; }
        public string fssaiNo { get; set; }

    }

    public class GetReceiptDataResponse2
    {
        public string ResponseCode { get; set; }
        public string ResponseMessage { get; set; }
        public object Response { get; set; }
        public object PaymentMethods { get; set; }
    }

    public class GetReceiptDataResponse
    {
        [Key]
        public string id { get; set; }
        public string fk_user_id { get; set; }
        public string fk_catalog_id { get; set; }
        public string orderid { get; set; }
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
        public string pay_amount { get; set; }
        public string charges { get; set; }
        public string gst { get; set; }

        public string address { get; set; }
        public string phone_no { get; set; }
        public string tag_line1 { get; set; }
        public string tag_line2 { get; set; }
        public string watermark1 { get; set; }
        public string watermark2 { get; set; }
        public string bill_no { get; set; }

        public List<GetReceiptDataSPResponseItem> items { get; set; }

    }

    public class GetReceiptDataSPResponseItem
    {
        [Key]
        public string id { get; set; }
        public string product_id { get; set; }
        public string quantity { get; set; }
        public string item_price { get; set; }
        public string total_price { get; set; }
        public string currency { get; set; }

    }
}

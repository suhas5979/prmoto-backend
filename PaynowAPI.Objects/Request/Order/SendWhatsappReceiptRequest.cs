using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.Order
{
    public class SendWhatsappReceiptRequest
    {
    }

    public class SendWhatsappReceiptAPIRequest
    {
        public SendWhatsappReceiptAPIReciptDetails reciptDetails { get; set; }
        public SendWhatsappReceiptAPIItem item { get; set; }
    }

    // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
    public class SendWhatsappReceiptAPIItem
    {
        public string orderid { get; set; }
        public string orderType { get; set; }
        public string daily_order_id { get; set; }
        public string order_date { get; set; }
        public string customer_mobile { get; set; }
        public string customer_name { get; set; }
        public string status { get; set; }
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
        public string table_no { get; set; }
        public string delivery_fee { get; set; }
        public string other_fee { get; set; }
        public string discount_percentage { get; set; }
        public string discount_amount { get; set; }
        public string subtotal { get; set; }
        public string payment_mode { get; set; }
        public string tax_sgst { get; set; }
        public string tax_cgst { get; set; }
        public string order_charges { get; set; }
        public string order_tax_gst { get; set; }
        public string coupon_code { get; set; }
        public string coupon_applied { get; set; }
        public string coupon_code_discount { get; set; }
        public string gst_claim { get; set; }
        public string loyalty_points { get; set; }
        public string loyalty_points_discount { get; set; }
        public string platform { get; set; }
        public string virtual_acc { get; set; }
        public List<SendWhatsappReceiptAPIItem2> items { get; set; }
    }

    public class SendWhatsappReceiptAPIItem2
    {
        public string id { get; set; }
        public string product_id { get; set; }
        public string quantity { get; set; }
        public string item_price { get; set; }
        public string total_price { get; set; }
    }

    public class SendWhatsappReceiptAPIReciptDetails
    {
        public string business_name { get; set; }
        public string address { get; set; }
        public string phone_no { get; set; }
        public string gst { get; set; }
        public string tag_line1 { get; set; }
    }




}

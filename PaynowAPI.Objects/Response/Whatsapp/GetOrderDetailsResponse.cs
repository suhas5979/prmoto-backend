using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.Whatsapp
{
    public class GetOrderDetailsResponse
    {
    }

    public class GetOrderDetailsSPResponse
    {
        [Key]
        public string id { get; set; }
        public string catalogue_id { get; set; }
        public string orderid { get; set; }
        public string product_id { get; set; }
        public string quantity { get; set; }
        public string item_price { get; set; }
        public string total_price { get; set; }
        public string currency { get; set; }
        public string order_date { get; set; }
        public string update { get; set; }
        public string customer_mobile { get; set; }
        public string customer_name { get; set; }
        public string latitude { get; set; }
        public string longitude { get; set; }
        public string status { get; set; }
        public string time { get; set; }
        public string payment_link { get; set; }
        public string delivery_contact_name { get; set; }
        public string delivery_contact_number { get; set; }
         
    }

    public class SendReceiptDetailsV1SPResponse
    {
        [Key]
        public string id { get; set; }
        public string catalogue_id { get; set; }
        public string orderid { get; set; }
        public string product_id { get; set; }
        public string quantity { get; set; }
        public string item_price { get; set; }
        public string total_price { get; set; }
        public string currency { get; set; }
        public string order_date { get; set; }
        public string update { get; set; }
        public string customer_mobile { get; set; }
        public string customer_name { get; set; }
        public string latitude { get; set; }
        public string longitude { get; set; }
        public string status { get; set; }
        public string time { get; set; }
        public string payment_link { get; set; }
        public string delivery_contact_name { get; set; }
        public string delivery_contact_number { get; set; }

    }
}

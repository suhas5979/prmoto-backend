using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.Order
{
    public class GetPosOrdersV3SPResponse
    {
        [Key]
        public string id { get; set; }
        public string daily_order_id { get; set; }
        public string orderType { get; set; }
        public string update { get; set; }
        public string customer_mobile { get; set; }
        public string customer_name { get; set; }
        public string orderid { get; set; }
        public string status { get; set; }
        public string totalOrderPrice { get; set; }
        public string payment_status { get; set; }
        public string pay_amount { get; set; }
        public string table_no { get; set; }
        public string subtotal { get; set; }
        public string delivery_partner_status { get; set; }
    }
}

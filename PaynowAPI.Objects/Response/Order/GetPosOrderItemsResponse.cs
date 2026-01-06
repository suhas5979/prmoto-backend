using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.Order
{
    class GetPosOrderItemsResponse
    {
    }

    public class GetPosOrderItemsSPResponse
    {
        [Key]
        public string id { get; set; }
        public string product_id { get; set; }
        public string item_id { get; set; }
        public string size_id { get; set; }
        public string item_name { get; set; }
        public string item_image { get; set; }
        public string quantity { get; set; }
        public string item_price { get; set; }
        public string total_price { get; set; }
        public string actual_name { get; set; }
        public string size_words { get; set; }
        public string kot_quantity { get; set; }
        public string kot_quantity_printed { get; set; }
        public string customization { get; set; }
        public string printerCode { get; set; }
        public string printerAlias { get; set; }
    }

}

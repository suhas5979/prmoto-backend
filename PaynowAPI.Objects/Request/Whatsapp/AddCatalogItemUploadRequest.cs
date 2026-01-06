using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.Whatsapp
{
    public class AddCatalogItemUploadRequest
    {
        public string userid { get; set; }
        public string title { get; set; }
        public string description { get; set; }
        public string availability { get; set; }
        public string condition { get; set; }
        public string price { get; set; }
        public string link { get; set; }
        public string image_link { get; set; }
        public string brand { get; set; }
        public string google_product_category { get; set; }
        public string fb_product_category { get; set; }
        public string quantity_to_sell_on_facebook { get; set; }
        public string sale_price { get; set; }
        public string sale_price_effective_date { get; set; }
        public string item_group_id { get; set; }
        public string gender { get; set; }
        public string color { get; set; }
        public string size { get; set; }
        public string age_group { get; set; }
        public string material { get; set; }
        public string pattern { get; set; }
        public string shipping { get; set; }
        public string shipping_weight { get; set; }
        public string videoUrl { get; set; }
        public string videoTag { get; set; }
        public string style { get; set; }
    }
}

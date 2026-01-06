using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.Json.Serialization;

namespace PaynowAPI.Objects.Response.Whatsapp
{
    public class DeleteCatalogItemUploadResponse
    {
    }

    public class GetAllCatalogItemUploadSPResponse
    {
        //  id  userid  title         description         availability  condition  price   link     image_link         brand
        //  google_product_category    fb_product_category  quantity_to_sell_on_facebook  sale_price  sale_price_effective_date  item_group_id
        //  gender  color   size    age_group  material  pattern  shipping       shipping_weight  video_url     video_tag   style   status

        [Key]
        public string id { get; set; }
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
        [JsonPropertyName("video[0].url")]
        public string video_url { get; set; }
        [JsonPropertyName("video[0].tag[0]")]
        public string video_tag { get; set; }
        [JsonPropertyName("style[0]")]
        public string style { get; set; }
        public string status { get; set; }
    }
}

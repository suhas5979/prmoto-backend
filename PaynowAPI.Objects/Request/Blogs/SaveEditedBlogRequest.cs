using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.FlightAdmin
{
    public class SaveEditedBlogRequest
    {
        public string p_temp_post_id { get; set; }
        public string p_post_title { get; set; }
        public string p_post_content { get; set; }
        public string p_post_excerpt { get; set; }
        public string p_post_author { get; set; }
        public string p_post_featured_image { get; set; }
        public string p_status { get; set; }
        public string p_product_name { get; set; }
        public string p_post_keywords { get; set; }
        public string p_post_featured_image_title { get; set; }
        public string p_post_featured_image_desc { get; set; }
        public string p_post_featured_image_alt { get; set; }
        public string p_post_category { get; set; }
        public string p_post_subcategory { get; set; }
        public string p_slug { get; set; }
    }
}

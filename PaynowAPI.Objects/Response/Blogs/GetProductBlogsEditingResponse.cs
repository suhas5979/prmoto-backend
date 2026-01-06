using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.FlightAdmin
{
    public class GetProductBlogsEditingResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public List<ProductBlogsEditing> data { get; set; }
    }
    public class ProductBlogsEditing
    {
        [Key]
        public string post_id { get; set; }
        public string post_tempid { get; set; }
        public string post_title { get; set; }

        public string post_excerpt { get; set; }
        public string post_featured_image { get; set; }
        public string post_content { get; set; }

        public string post_author { get; set; }
        public string created_at { get; set; }
        public string updated_at { get; set; }

        public string status { get; set; }
        public string product_name { get; set; }
        public string post_keywords { get; set; }
        public string post_featured_image_alt { get; set; }
        public string post_featured_image_title { get; set; }
        public string post_featured_image_desc { get; set; }
        public string post_category { get; set; }
        public string post_subcategory { get; set; }
        public string post_slug { get; set; }
    }
}


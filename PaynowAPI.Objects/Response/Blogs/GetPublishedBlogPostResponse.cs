using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.FlightAdmin
{
    public class GetPublishedBlogPostResponse
    {
        public string status { get; set; }
        public string msg { get; set; }

        public List<PublishedBlogPost> data { get; set; }
    }
    public class PublishedBlogPost
    {
        [Key]
        public string post_id { get; set; }
        public string post_tempid { get; set; }
        public string post_title { get; set; }
        public string post_content { get; set; }

        public string post_excerpt { get; set; }
        public string post_featured_image { get; set; }
        public string post_author { get; set; }
        public string author_slug { get; set; }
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
        public string meta_description { get; set; }
        public string meta_keywords { get; set; }
        public string meta_title { get; set; }
        public string og_title { get; set; }
        public string og_description { get; set; }
        public string og_image { get; set; }
        public string og_url { get; set; }
        public string og_type { get; set; }
        public string twitter_card { get; set; }
        public string twitter_title { get; set; }
        public string twitter_description { get; set; }
        public string twitter_image { get; set; }
        public string schema_json { get; set; }
        public string created_on { get; set; }
        public string updated_on { get; set; }

    }
}


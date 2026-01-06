using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.FlightAdmin
{
    public class GetBlogForEditingResponse
    {
        public string status { get; set; }
        public string msg { get; set; }

        public List<postdetails> data { get; set; }
    }
    public class GetEditBlog
    {
        [Key]

        public string id { get; set; }
        public string temp_id { get; set; }
        public string temp_post_id { get; set; }
        public string block_type { get; set; }
        public string block_content { get; set; }
        public string block_style { get; set; }
        public string block_image { get; set; }
        public string block_order { get; set; }
        public string created_at { get; set; }
        public string updated_at { get; set; }
        public string user_id { get; set; }
        public string block_image_alt { get; set; }
        public string block_image_desc { get; set; }
        public string block_image_title { get; set; }
        public string post_id { get; set; }
        public string post_tempid { get; set; }
        public string post_title { get; set; }
        public string post_content { get; set; }
        public string post_excerpt { get; set; }
        public string post_featured_image { get; set; }
        public string post_author { get; set; }
        public string post_keywords { get; set; }
        public string post_featured_image_alt { get; set; }
        public string post_featured_image_title { get; set; }
        public string post_featured_image_desc { get; set; }
        public string category_name { get; set; }
        public string sub_category { get; set; }
        public string post_slug { get; set; }



    }
    public class postdetails
    {
        [Key]
        public string post_id { get; set; }
        public string post_tempid { get; set; }
        public string post_title { get; set; }
        public string post_content { get; set; }
        public string post_excerpt { get; set; }
        public string post_featured_image { get; set; }
        public string post_author { get; set; }
        public string post_keywords { get; set; }
        public string post_featured_image_alt { get; set; }
        public string post_featured_image_title { get; set; }
        public string post_featured_image_desc { get; set; }
        public string category_name { get; set; }
        public string sub_category { get; set; }
        public string post_slug { get; set; }

        public List<editDetails> blogdetails { get; set; }
    }
    public class editDetails
    {
        [Key]

        public string id { get; set; }

        public string temp_id { get; set; }
        public string temp_post_id { get; set; }
        public string block_type { get; set; }
        public string block_content { get; set; }
        public string block_style { get; set; }
        public string block_image { get; set; }
        public string block_order { get; set; }
        public string created_at { get; set; }
        public string updated_at { get; set; }
        public string user_id { get; set; }
        public string block_image_alt { get; set; }
        public string block_image_desc { get; set; }
        public string block_image_title { get; set; }

    }

}


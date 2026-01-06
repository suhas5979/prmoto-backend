using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace PaynowAPI.Objects.Response.FlightAdmin
{
    public class GetBlogsByAuthorsResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public List<AuthorWithPosts> data { get; set; }
    }
    public class BlogsByAuthors
    {
        [Key]
        public string post_id { get; set; }
        public string post_tempid { get; set; }
        public string post_title { get; set; }
        public string post_content { get; set; }
        public string post_excerpt { get; set; }
        public string post_featured_image { get; set; }
        public string author_name { get; set; }
        public string author_image { get; set; }
        public string created_at { get; set; }
        public string updated_at { get; set; }
        public string status { get; set; }
        public string product_name { get; set; }
        public string post_keywords { get; set; }
        public string post_featured_image_alt { get; set; }
        public string post_featured_image_title { get; set; }
        public string post_featured_image_desc { get; set; }
        public string post_slug { get; set; }
        public string updated_on { get; set; }
    }
    public class AuthorWithPosts
    {
        public string author_name { get; set; }
        public string author_image { get; set; }
        public List<BlogPostV1> posts { get; set; }
    }

    public class BlogPostV1
    {
        public string post_id { get; set; }
        public string post_tempid { get; set; }
        public string post_title { get; set; }
        public string post_content { get; set; }
        public string post_excerpt { get; set; }
        public string post_featured_image { get; set; }
        public string created_at { get; set; }
        public string updated_at { get; set; }
        public string status { get; set; }
        public string product_name { get; set; }
        public string post_keywords { get; set; }
        public string post_featured_image_alt { get; set; }
        public string post_featured_image_title { get; set; }
        public string post_featured_image_desc { get; set; }
        public string post_slug { get; set; }
        public string updated_on { get; set; }
    }
}

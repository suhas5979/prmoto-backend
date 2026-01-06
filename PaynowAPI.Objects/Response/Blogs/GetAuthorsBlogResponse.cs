using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.FlightAdmin
{
    public class GetAuthorsBlogResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public List<AuthorsBlog> data
        {
            get; set;
        }
        public class AuthorsBlog
        {
            [Key]
            public string id { get; set; }
            public string fullname { get; set; }
            public string username { get; set; }
            public string email { get; set; }
            public string bio { get; set; }
            public string profile_image { get; set; }
            public string website_url { get; set; }
            public string social_links { get; set; }
            public string created_at { get; set; }
            public string updated_at { get; set; }
            public string slug { get; set; }

        }
    }
}

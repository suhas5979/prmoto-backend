using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.FlightAdmin
{
    public class GetBlogKeywordsResponse
    {
        public string status { get; set; }
        public string msg { get; set; }

        public List<BlogKeywords> data { get; set; }

    }
    public class BlogKeywords
    {
        [Key]
        public string id { get; set; }
        public string post_tempid { get; set; }
        public string keyword { get; set; }

    }
}

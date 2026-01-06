using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.FlightAdmin
{

    public class publishBlogResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public List<BlogPost> result { get; set; }
    }
    public class BlogPost
    {
        [Key]
        public string Result { get; set; }
        public string Message { get; set; }
        public string tempid { get; set; }

    }
}

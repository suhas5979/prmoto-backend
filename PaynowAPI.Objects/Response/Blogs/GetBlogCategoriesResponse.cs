using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Text;

namespace PaynowAPI.Objects.Response.FlightAdmin
{
    public class GetBlogCategoriesResponse
    {
        public string status { get; set; }
        public string msg { get; set; }

        public List<BlogCategories> data { get; set; }
    }
    public class BlogCategories
    {
        [Key]

        public string id { get; set; }
        public string category_name { get; set; }
    }
}

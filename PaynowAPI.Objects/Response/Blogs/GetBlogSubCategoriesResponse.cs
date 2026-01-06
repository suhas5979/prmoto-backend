using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.FlightAdmin
{
    public class GetBlogSubCategoriesResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public List<BlogSubCategories> data { get; set; }
    }
    public class BlogSubCategories
    {
        [Key]

        public string id { get; set; }
        public string fk_categoryid { get; set; }
        public string sub_category { get; set; }

    }
}

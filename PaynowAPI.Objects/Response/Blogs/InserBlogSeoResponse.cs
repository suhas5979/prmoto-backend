using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.FlightAdmin
{
    public class InserBlogSeoResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public List<CreateBlogSeo> result { get; set; }
    }
    public class CreateBlogSeo
    {
        [Key]
        public string Result { get; set; }
        public string Message { get; set; }
    }
}

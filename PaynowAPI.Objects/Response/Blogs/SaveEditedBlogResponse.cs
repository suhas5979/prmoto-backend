using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.FlightAdmin
{
    public class SaveEditedBlogResponse
    {
        public string status { get; set; }
        public string msg { get; set; }

        public List<EditedBlog> result { get; set; }
    }
    public class EditedBlog
    {
        [Key]

        public string Result { get; set; }
        public string Message { get; set; }
        public string tempid { get; set; }
    }

}

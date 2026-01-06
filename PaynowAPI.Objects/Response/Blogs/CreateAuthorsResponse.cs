using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.FlightAdmin
{
    public class CreateAuthorsResponse
    {
        public string status { get; set; }
        public string msg { get; set; }

        public List<NewAuthors> result { get; set; }
    }

    public class NewAuthors
    {
        [Key]

        public string Result { get; set; }
        public string Message { get; set; }
    }
}

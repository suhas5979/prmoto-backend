using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.Admin
{
    public class AdminChangeUserDetailsResponse
    {
    }

    public class AdminChangeUserDetailsSPResponse
    {
        [Key]
        public string Id { get; set; }
        public string Message { get; set; }
        public string Extra { get; set; }
    }
}

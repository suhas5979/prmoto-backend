using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.PaymentRes
{
    public class AepsResponseUpdateResponse
    {
        public string Status { get; set; }
        public string Description { get; set; }
    }

    public class AepsResponseUpdateItem
    {
        [Key]
        public string Id { get; set; }
        public string Message { get; set; }
        public string tid { get; set; }
        public string user_mobile { get; set; }
        public string Extra { get; set; }
    }
}

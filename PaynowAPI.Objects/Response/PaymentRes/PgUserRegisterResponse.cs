using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.PaymentRes
{
    public class PgUserRegisterResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public PgUserRegisterItem data { get; set; }
    }
    public class PgUserRegisterItem
    {
        [Key]
        public string Id { get; set; }
        public string Message { get; set; }
        public string Extra { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Request.PaymentReq
{
    public class PgUserLoginRequest
    {
        [Required]
        public string loginid { get; set; }
        [Required]
        public string password { get; set; }
        public string usertype { get; set; }
        public string step { get; set; }
    }
}

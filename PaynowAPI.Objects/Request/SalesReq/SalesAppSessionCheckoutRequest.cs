using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Request.SalesReq
{
    public class SalesAppSessionCheckoutRequest
    {
        [Required]
        public string userid { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.PaymentRes
{
    public class ReleaseHoldingAmountCronResponse
    {
        public string Id { get; set; }
        public string Message { get; set; }
        public string Extra { get; set; }
    }

    public class ReleaseHoldingAmountCronItem
    {
        [Key]
        public string id { get; set; }
    }
}

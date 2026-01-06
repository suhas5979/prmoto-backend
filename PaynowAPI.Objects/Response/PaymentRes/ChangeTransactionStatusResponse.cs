using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.PaymentRes
{
    public class ChangeTransactionStatusResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public ChangeTransactionStatusItem data { get; set; }
    }
    public class ChangeTransactionStatusItem
    {
        [Key]
        public string Id { get; set; }
        public string Message { get; set; }
        public string Extra { get; set; }
    }
}

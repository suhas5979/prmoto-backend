using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.PaymentRes
{
    public class TransactionRefundAdminResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
    }

    public class TransactionRefundAdminItem
    {
        [Key]
        public string Id { get; set; }
        public string Message { get; set; }
        public string Extra { get; set; }
    }
}

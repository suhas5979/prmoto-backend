using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.PaymentRes
{

    public class GetTransactionChargesResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public GetTransactionChargesItem data { get; set; }
    }
    public class GetTransactionChargesItem
    {
        [Key]
        public string Id { get; set; }
        public string Message { get; set; }
        public string Extra { get; set; }
        public string charges { get; set; }
        public string note { get; set; }
    }
}

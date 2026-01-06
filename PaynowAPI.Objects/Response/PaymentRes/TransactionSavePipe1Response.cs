using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Response.PaymentRes
{
    public class TransactionSavePipe1Response
    {

        public string status { get; set; }
        public string msg { get; set; }
        public TransactionSavePipe1Item data { get; set; }
       
    }
    public class TransactionSavePipe1Item
    {
        public string Id { get; set; }
        public string Message { get; set; }
        public string Extra { get; set; }
    }
}

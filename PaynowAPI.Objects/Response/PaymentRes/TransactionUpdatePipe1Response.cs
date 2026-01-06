using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Response.PaymentRes
{
    public class TransactionUpdatePipe1Response
    {

        public string status { get; set; }
        public string msg { get; set; }
        public TransactionUpdatePipe1Item data { get; set; }

    }
    public class TransactionUpdatePipe1Item
    {
        public string Id { get; set; }
        public string Message { get; set; }
        public string callback { get; set; }
    }
}

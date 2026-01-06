using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.PaymentReq
{
    public class TransactionUpdatePipe1Request
    {
        // _orderid VARCHAR(100),_status VARCHAR(100),_refrence VARCHAR(100),_req_token VARCHAR(100), _hash VARCHAR(100),_api_res VARCHAR(100)

        public string status { get; set; }
        public string refrence { get; set; }
        public string orderid { get; set; }
        public string token { get; set; }
        public string hash { get; set; }
        public string apiResponse { get; set; }
    }
}

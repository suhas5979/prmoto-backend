using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.Whatsapp
{
    public class ChangeCatelogOrderStatusRequest
    {
        // string userid, string orderid, string productid, string status , string time , string payment
        public string userid { get; set; }
        public string orderid { get; set; }
        public string productid { get; set; }
        public string status { get; set; }
        public string time { get; set; }
        public string payment { get; set; }
        public string remark { get; set; }
    }

    public class PayinRefundRequest
    {
        public string intentId { get; set; }
        public string refId { get; set; }
        public string amount { get; set; }
        public string merchantId { get; set; }
    }
}

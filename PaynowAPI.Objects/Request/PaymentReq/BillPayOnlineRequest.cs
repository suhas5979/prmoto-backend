using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.PaymentReq
{
    public class BillPayOnlineRequest
    {
        public string agent_id { get; set; }
        public string amount { get; set; }
        public string mobileNo { get; set; }
        public BillDetail billDetails { get; set; }
        public string refId { get; set; }
        public string paymode { get; set; }
        public string isDirectPay { get; set; }
        public string retailer_id { get; set; }
    }
    public class BillDetail
    {
        public string billerId { get; set; }
        public List<CustomerParam> customerParams { get; set; }
    }

    public class CustomerParam
    {
        public string name { get; set; }
        public string value { get; set; }
    }


}

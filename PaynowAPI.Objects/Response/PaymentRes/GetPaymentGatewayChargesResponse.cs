using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.PaymentRes
{
    public class GetPaymentGatewayChargesResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public List<PaymentGatewayChargesItem> data { get; set; }
    }

    public class PaymentGatewayChargesItem
    {
        [Key]
        public string fund_settlement_id { get; set; }
        public string mode { get; set; }
        public string charge { get; set; }
        public string charge_type { get; set; }
        public string description { get; set; }
        public string route_id { get; set; }
        public string route_name { get; set; }
 
        
    }
}

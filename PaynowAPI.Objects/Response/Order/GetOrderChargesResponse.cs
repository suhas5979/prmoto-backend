using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.Order
{
    class GetOrderChargesResponse
    {
    }


    public class GetOrderChargesSPResponse
    {
        //   id  fk_user_id  fk_plan_id  settlement_type  from_amount      to_amount   charges  charge_type  payment_method   status  charges_on
        [Key]
        public string id { get; set; }
        public string fk_user_id { get; set; }
        public string settlement_type { get; set; }
        public string from_amount { get; set; }
        public string to_amount { get; set; }
        public string charges { get; set; }
        public string charge_type { get; set; }
        public string payment_method { get; set; }
        public string status { get; set; }
        public string charges_on { get; set; }
    }
}

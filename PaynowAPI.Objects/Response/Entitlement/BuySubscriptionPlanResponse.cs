using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.Entitlement
{
    public class BuySubscriptionPlanResponse
    {
        public string paymentLink { get; set; }
    }



    public class BuySubscriptionPlanSPResponse
    {
        [Key]
        public string Id { get; set; }
        public string Message { get; set; }
        public string Extra { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.Order
{
    public class GeneratePaymentIntentResponse
    {
        public string paymentLink { get; set; }
    }

    public class GeneratePaymentIntentSPResponse
    {
        public string Id { get; set; }
        public string Message { get; set; }
        public string Extra { get; set; }
    }

    public class CreateUpiIntentResponse
    {
        public string accountno { get; set; }
        public string ifsccode { get; set; }
        public string upiIntent { get; set; }

    }

    public class PaynnowLoginResponse
    {
        public string userName { get; set; }
        public string role { get; set; }
        public string accessToken { get; set; }
        public string refreshToken { get; set; }
        public string expiresIn { get; set; }
        public string userId { get; set; }
    }


    public class GetWalletRechargeVirtualAPIResponse
    {
        public int status { get; set; }
        public object message { get; set; }
        public VirtualAccount data { get; set; }

        public class VirtualAccount
        {
            public int sCode { get; set; }
            public string msg { get; set; }
            public string accountno { get; set; }
            public string ifsccode { get; set; }
        }

    }

    public class GetOrderDeliveryInfoSPResponse
    {

        // custMobile    custName  deliveryAddress  dailyOrderNumber  orderId  deliveryDate      userId  restaurantMobile  taskName
        [Key]
        public string orderId { get; set; }
        public string custMobile { get; set; }
        public string custName { get; set; }
        public string deliveryAddress { get; set; }
        public string dailyOrderNumber { get; set; }
        public string deliveryDate { get; set; }
        public string userId { get; set; }
        public string restaurantMobile { get; set; }
        public string taskName { get; set; }
        public string orderType { get; set; }
    }
}

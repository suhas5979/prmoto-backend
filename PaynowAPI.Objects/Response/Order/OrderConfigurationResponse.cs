using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Response.Order
{
    class OrderConfigurationResponse
    {
    }

    public class GetDeliveryProviderResponse
    {
        public string deliveryPartner { get; set; }
        public string paymentProvider { get; set; }
    }
}

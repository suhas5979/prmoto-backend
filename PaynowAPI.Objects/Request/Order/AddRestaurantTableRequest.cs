using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.Order
{
    public class AddRestaurantTableRequest
    {
        public string userid { get; set; }
        public string tableNo { get; set; }
    }

    public class GetRestaurantTableRequest
    {
        public string userid { get; set; }
    }

    public class GetOrdersDataRequest
    {
        public string adminId { get; set; }
    }

    public class AssignDeliveryPartnerRequest
    {
        public string userid { get; set; }
        public string orderId { get; set; }
        public string platform { get; set; }
        public string deliveryPartner { get; set; }
    }

    public class GetOrdersAnalyticsRequest
    {
        public string userid { get; set; }
    }
}

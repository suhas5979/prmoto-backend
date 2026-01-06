using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.Order
{
    class CreateDeliveryRequest
    {
    }
    public class CreateDeliveryPackkyRequest
    {
        public string orderId { get; set; }
        public string dailyOrderId { get; set; }
        public string userType { get; set; }
        public string restaurantId { get; set; }
        public string taskDescription { get; set; }
        public string taskType { get; set; }
        public string restaurantNumber { get; set; }
        public string restaurantEmail { get; set; }
        public string customerName { get; set; }
        public string customerMobile { get; set; }
        public string deliveryDate { get; set; }
        public string deliveryAddress { get; set; }
        public string deliveryLatitude { get; set; }
        public string deliveryLongitude { get; set; }
        public DeliveryDetails deliveryDetails { get; set; }
    }

    public class DeliveryDetailsItem
    {
        public string itemName { get; set; }
        public string itemType { get; set; }
        public string itemDescription { get; set; }
        public string width { get; set; }
        public string height { get; set; }
        public string length { get; set; }
        public string weight { get; set; }
    }

    public class DeliveryDetails
    {
        public List<DeliveryDetailsItem> items { get; set; }

        public DeliveryDetails()
        {
            this.items = new List<DeliveryDetailsItem>();
        }
    }

    public class CreateDeliveryQuotePackkyRequest
    {
        public string pickupAddress { get; set; }
        public string deliveryAddress { get; set; }
        public string pickupLatitude { get; set; }
        public string pickupLongitude { get; set; }
        public string deliveryLatitude { get; set; }
        public string deliveryLongitude { get; set; }
    }

}

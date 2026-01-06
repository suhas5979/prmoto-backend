using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.Delivery
{
    public class DeliveryWebhookRequest
    {
        public string orderId { get; set; }
        public string storeId { get; set; }
        public string deliveryStatus { get; set; }
        public DeliveryWebhookDeliveryPerson deliveryPerson { get; set; }
        public DeliveryWebhookReceiverInfo receiverInfo { get; set; }
    }

    public class DeliveryWebhookDeliveryPerson
    {
        public string mobile { get; set; }
        public string name { get; set; }
        public string email { get; set; }
        public string vehicle { get; set; }
        public string latitude { get; set; }
        public string longitude { get; set; }
    }

    public class DeliveryWebhookReceiverInfo
    {
        public string mobile { get; set; }
        public string address { get; set; }
        public string name { get; set; }
        public string email { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Entities.Notification
{
    public class PushNotification
    {
        public string entity { get; set; }
        public string account_id { get; set; }
        public string @event { get; set; }
        public List<string> contains { get; set; }
        public Payload payload { get; set; }
        public DateTime created_at { get; set; }
    }
    public class AcquirerData
    {
    }

    public class Entity
    {
        public string id { get; set; }
        public string entity { get; set; }
        public decimal ? amount { get; set; }
        public string currency { get; set; }
        public string status { get; set; }
        public object order_id { get; set; }
        public object invoice_id { get; set; }
        public bool international { get; set; }
        public string method { get; set; }
        public int amount_refunded { get; set; }
        public object refund_status { get; set; }
        public bool captured { get; set; }
        public string description { get; set; }
        public object card_id { get; set; }
        public object bank { get; set; }
        public object wallet { get; set; }
        public object vpa { get; set; }
        public object email { get; set; }
        public object contact { get; set; }
        public List<object> notes { get; set; }
        public int fee { get; set; }
        public int tax { get; set; }
        public object error_code { get; set; }
        public object error_description { get; set; }
        public object error_source { get; set; }
        public object error_step { get; set; }
        public object error_reason { get; set; }
        public AcquirerData acquirer_data { get; set; }
        public DateTime created_at { get; set; }
    }

    public class Payment
    {
        public Entity entity { get; set; }
    }

    public class Payload
    {
        public Payment payment { get; set; }
    }

    
    
}

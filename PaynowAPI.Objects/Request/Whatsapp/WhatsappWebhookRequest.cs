using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.Whatsapp
{

    public class WhatsappWebhookRequest
    {
        public string @object { get; set; }
        public List<WhatsappWebhookEntry> entry { get; set; }
    }

    public class WhatsappWebhookChange
    {
        public WhatsappWebhookValue value { get; set; }
        public string field { get; set; }
    }

    public class WhatsappWebhookContact
    {
        public WhatsappWebhookProfile profile { get; set; }
        public string wa_id { get; set; }
    }

    public class WhatsappWebhookEntry
    {
        public string id { get; set; }
        public List<WhatsappWebhookChange> changes { get; set; }
    }

    public class WhatsappWebhookMessage
    {
        public string from { get; set; }
        public string id { get; set; }
        public string timestamp { get; set; }
        public WhatsappWebhookText text { get; set; }
        public WhatsappWebhookOrder order { get; set; }
        public WhatsappWebhookLocation location { get; set; }
        public WhatsappWebhookContext context { get; set; }
        public WhatsappWebhookInteractive interactive { get; set; }
        public WhatsappWebhookButton button { get; set; }
        public string type { get; set; }
    }

    public class WhatsappWebhookButton
    {
        public string payload { get; set; }
        public string text { get; set; }
    }

    public class WhatsappWebhookContext
    {
        public string from { get; set; }
        public string id { get; set; }
    }

    public class WhatsappWebhookInteractive
    {
        public string type { get; set; }
        public WhatsappWebhookNfmReply nfm_reply { get; set; }
        public WhatsappWebhookButtonReply button_reply { get; set; }
        public WhatsappWebhookListReply list_reply { get; set; }
    }
    public class WhatsappWebhookListReply
    {
        public string id { get; set; }
        public string title { get; set; }
        public string description { get; set; }
    }
    public class WhatsappWebhookNfmReply
    {
        public string response_json { get; set; }
        public string body { get; set; }
        public string name { get; set; }
    }

    public class WhatsappWebhookButtonReply
    {
        public string id { get; set; }
        public string title { get; set; }
    }

    public class WhatsappWebhookMetadata
    {
        public string display_phone_number { get; set; }
        public string phone_number_id { get; set; }
    }

    public class WhatsappWebhookProfile
    {
        public string name { get; set; }
    }



    public class WhatsappWebhookText
    {
        public string body { get; set; }
    }

    public class WhatsappWebhookValue
    {
        public string messaging_product { get; set; }
        public WhatsappWebhookMetadata metadata { get; set; }
        public List<WhatsappWebhookContact> contacts { get; set; }
        public List<WhatsappWebhookMessage> messages { get; set; }
        public List<WhatsappWebhookStatus> statuses { get; set; }
    }

    public class WhatsappWebhookStatus
    {
        public string id { get; set; }
        public string status { get; set; }
        public string timestamp { get; set; }
        public string recipient_id { get; set; }
        public List<WhatsappWebhookError> errors { get; set; }
        public WhatsappWebhookConversation conversation { get; set; }
        public WhatsappWebhookPricing pricing { get; set; }
    }


    public class WhatsappWebhookProductItem
    {
        public string product_retailer_id { get; set; }
        public int quantity { get; set; }
        public int item_price { get; set; }
        public string currency { get; set; }
    }

    public class WhatsappWebhookOrder
    {
        public string catalog_id { get; set; }
        public string text { get; set; }
        public List<WhatsappWebhookProductItem> product_items { get; set; }
    }

    public class WhatsappWebhookLocation
    {
        public string latitude { get; set; }
        public string longitude { get; set; }
        public string address { get; set; }
        public string name { get; set; }
    }

    public class WhatsappWebhookError
    {
        public int code { get; set; }
        public string title { get; set; }
        public string message { get; set; }
        public WhatsappWebhookErrorData error_data { get; set; }
        public string href { get; set; }
    }

    public class WhatsappWebhookErrorData
    {
        public string details { get; set; }
    }

    public class WhatsappWebhookConversation
    {
        public string id { get; set; }
        public WhatsappWebhookOrigin origin { get; set; }
    }

    public class WhatsappWebhookOrigin
    {
        public string type { get; set; }
    }

    public class WhatsappWebhookPricing
    {
        public bool billable { get; set; }
        public string pricing_model { get; set; }
        public string category { get; set; }
    }



}

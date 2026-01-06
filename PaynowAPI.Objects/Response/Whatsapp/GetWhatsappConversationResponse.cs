using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.Whatsapp
{
    public class GetWhatsappConversationResponse
    {
    }

    public class GetWhatsappConversationSPResponse
    {
        [Key]
        public string message_id { get; set; }
        public string message_type { get; set; }
        public string reply_to { get; set; }
        public string sender { get; set; }
        public string message { get; set; }
        public string datetime { get; set; }
        public string update_on { get; set; }
        public string contact_number { get; set; }
        public string contact_name { get; set; }
        public string contact_email { get; set; }
        public string Id { get; set; }
    }

    public class GetWhatsappConversationSPResponse2
    {
        [Key]
        public string message_id { get; set; }
        public string message_type { get; set; }
        public string reply_to { get; set; }
        public string sender { get; set; }
        public string message { get; set; }
        public string datetime { get; set; }
        public string update_on { get; set; }
        public string contact_number { get; set; }
        public string contact_name { get; set; }
        public string contact_email { get; set; }
        public string Id { get; set; }
    }

    public class GetWhatsappConversationSPResponse3
    {
        [Key]
        public string message_id { get; set; }
        public string message_type { get; set; }
        public string reply_to { get; set; }
        public string sender { get; set; }
        public object message { get; set; }
        public string datetime { get; set; }
        public string update_on { get; set; }
        public string contact_number { get; set; }
        public string contact_name { get; set; }
        public string contact_email { get; set; }
        public string Id { get; set; }
    }
}

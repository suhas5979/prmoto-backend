using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Entities.Webhook
{
    public class WebhookUpdateModel
    {
        public long webhookId { get; set; }
        public string WebhookUrl { get; set; }
        public long UserId { get; set; }
        public bool IsActive { get; set; }
    }
}

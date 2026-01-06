using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Entities.Webhook
{
    public class WebhookCreateModel
    {
        public string WebhookUrl { get; set; }
        public long UserId { get; set; }
        public bool IsActive { get; set; }
    }
}

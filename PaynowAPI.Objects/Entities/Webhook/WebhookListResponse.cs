using PaynowAPI.Objects.DbModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Entities.Webhook
{
    public class WebhookListResponse
    {
        public string responseCode { get; set; }
        public string responseMsg { get; set; }
        public int? totalRecord { get; set; }
        public List<SP_GetWebhook> data { get; set; }
    }
}

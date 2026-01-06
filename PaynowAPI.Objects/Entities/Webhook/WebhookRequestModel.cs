using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Entities.Webhook
{
    public class WebhookRequestModel
    {
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public int UserId { get; set; }
    }
}

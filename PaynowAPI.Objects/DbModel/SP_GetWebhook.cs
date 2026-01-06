using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.DbModel
{
    public class SP_GetWebhook
    {
        [Key]
        public long WebhookId { get; set; }
        public string WebhookUrl { get; set; }
        public string UserName { get; set; }
        public bool IsActive { get; set; }
        public int RecordCount { get; set; }
    }
}

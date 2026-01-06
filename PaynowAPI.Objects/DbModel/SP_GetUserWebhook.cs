using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.DbModel
{
    public class SP_GetUserWebhook
    {
        [Key]
        public long webHookId { get; set; }
        public string webHookUrl { get; set; }
    }
}

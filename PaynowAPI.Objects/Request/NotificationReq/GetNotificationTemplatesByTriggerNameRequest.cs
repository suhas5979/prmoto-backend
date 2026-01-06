using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Request.NotificationReq
{
    public class GetNotificationTemplatesByTriggerNameRequest
    {
        [Required]
        public string triggerName { get; set; }
        public List<string> mobile { get; set; }

        public List<string> vars { get; set; }
    }
}

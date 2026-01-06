using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.NotificationReq
{
    public class EditNotificationTriggerRequest
    {
        public string userid { get; set; }
        public string triggerId { get; set; }
        public string trigger_name { get; set; }
        public string channels { get; set; }
        public string templates { get; set; }
        public string status { get; set; }
    }
}

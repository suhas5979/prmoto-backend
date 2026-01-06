using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.NotificationRes
{
    public class EditNotificationTriggerResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public EditNotificationTriggerItem data { get; set; }
    }
    public class EditNotificationTriggerItem
    {
        [Key]
        public string Id { get; set; }
        public string Message { get; set; }
        public string Extra { get; set; }
    }
}

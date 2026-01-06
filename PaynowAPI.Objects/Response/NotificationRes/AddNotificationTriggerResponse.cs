using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.NotificationRes
{
    public class AddNotificationTriggerResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public AddNotificationTriggerItem data { get; set; }
    }
    public class AddNotificationTriggerItem
    {
        [Key]
        public string Id { get; set; }
        public string Message { get; set; }
        public string Extra { get; set; }
    }
}

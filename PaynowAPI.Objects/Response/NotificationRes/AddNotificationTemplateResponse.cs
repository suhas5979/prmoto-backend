using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.NotificationRes
{

    public class AddNotificationTemplateResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public AddNotificationTemplateItem data { get; set; }
    }
    public class AddNotificationTemplateItem
    {
        [Key]
        public string Id { get; set; }
        public string Message { get; set; }
        public string Extra { get; set; }
    }
}

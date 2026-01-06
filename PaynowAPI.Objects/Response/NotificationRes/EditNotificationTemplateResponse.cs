using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.NotificationRes
{

    public class EditNotificationTemplateResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public EditNotificationTemplateItem data { get; set; }
    }
    public class EditNotificationTemplateItem
    {
        [Key]
        public string Id { get; set; }
        public string Message { get; set; }
        public string Extra { get; set; }
    }
}

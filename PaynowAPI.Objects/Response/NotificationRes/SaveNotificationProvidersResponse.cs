using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.NotificationRes
{
    public class SaveNotificationProvidersResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public SaveNotificationProvidersItem data { get; set; }
    }

    public class SaveNotificationProvidersItem
    {
        [Key]
        public string Id { get; set; }
        public string Message { get; set; }
        public string Extra { get; set; }
    }
}

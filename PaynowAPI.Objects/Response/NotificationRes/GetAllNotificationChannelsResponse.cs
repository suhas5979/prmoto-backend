using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.NotificationRes
{
    public class GetAllNotificationChannelsResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public List<GetAllNotificationChannelsItem> data { get; set; }

    }
    public class GetAllNotificationChannelsItem
    {
        // id  channel_name  channel_alias  status
        [Key]
        public string id { get; set; }
        public string channel_name { get; set; }
        public string channel_alias { get; set; }
        public string status { get; set; }

    }
}

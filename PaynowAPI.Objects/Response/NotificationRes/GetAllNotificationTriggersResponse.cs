using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.NotificationRes
{
    public class GetAllNotificationTriggersResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public List<GetAllNotificationTriggersItem> data { get; set; }

    }
    public class GetAllNotificationTriggersItem
    {
        // id  trigger_name  trigger_alias  channels  templates  indate               insert_date          status
        [Key]
        public string id { get; set; }
        public string trigger_name { get; set; }
        public string trigger_alias { get; set; }
        public string channels { get; set; }
        public string templates { get; set; }
        public string indate { get; set; }
        public string insert_date { get; set; }
        public string status { get; set; }

    }

    public class GetAllNotificationTriggersItem2
    {
        // id  trigger_name  trigger_alias  channels  templates  indate               insert_date          status
        [Key]
        public string id { get; set; }
        public string trigger_name { get; set; }
        public string trigger_alias { get; set; }
        public string channels { get; set; }
        public string templates { get; set; }
        public string indate { get; set; }
        public string insert_date { get; set; }
        public string status { get; set; }

    }
}

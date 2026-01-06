using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.NotificationRes
{
    public class GetAllNotificationLogsResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public List<GetAllNotificationLogsItem> data { get; set; }

    }
    public class GetAllNotificationLogsItem
    {
        // pk_log_id  provider_id  provider_name  customer_name      customer_mobile  text_message   status  provider_response  indate  log_insert_date  notification_type
        [Key]
        public string pk_log_id { get; set; }
        public string provider_id { get; set; }
        public string provider_name { get; set; }
        public string customer_name { get; set; }
        public string customer_mobile { get; set; }
        public string text_message { get; set; }
        public string status { get; set; }
        public string provider_response { get; set; }
        public string indate { get; set; }
        public string log_insert_date { get; set; }
        public string notification_type { get; set; }

    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.NotificationRes
{
    public class GetNotificationTemplatesByTriggerNameResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public List<GetNotificationTemplatesByTriggerNameItem> data { get; set; }

    }
    public class GetNotificationTemplatesByTriggerNameItem
    {
        [Key]
        public string id { get; set; }
        public string template_id { get; set; }
        public string telemarketer { get; set; }
        public string template_name { get; set; }
        public string template_type { get; set; }
        public string header { get; set; }
        public string template_category { get; set; }
        public string registered_dlt { get; set; }
        public string requested_on { get; set; }
        public string status_date { get; set; }
        public string created_by { get; set; }
        public string blacklisted_by { get; set; }
        public string approval_status { get; set; }
        public string template_status { get; set; }
        public string template_message { get; set; }
        public string consent_type { get; set; }
        public string reason { get; set; }
        public string ttype { get; set; }
        public string channel { get; set; }
        public string entity_id { get; set; }

    }
}

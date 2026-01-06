using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.NotificationRes
{
    public class GetAllNotificationProvidersResponse
    {

        public string status { get; set; }
        public string msg { get; set; }
        public List<GetAllNotificationProvidersItem> data { get; set; }

    }
    public class GetAllNotificationProvidersItem
    {
        [Key]
        public string pk_provider_id { get; set; }
        public string provider_name { get; set; }
        public string provider_api_key { get; set; }
        public string provider_username { get; set; }
        public string provider_password { get; set; }
        public string provider_token { get; set; }
        public string provider_url { get; set; }
        public string provider_status { get; set; }
        public string provider_type { get; set; }

    }
}

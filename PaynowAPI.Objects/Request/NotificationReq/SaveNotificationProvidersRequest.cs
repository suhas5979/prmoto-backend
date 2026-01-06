using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.NotificationReq
{
    public class SaveNotificationProvidersRequest
    {
        public string provider_id { get; set; }
        public string provider_name { get; set; }
        public string api_key { get; set; }
        public string auth_username { get; set; }
        public string auth_password { get; set; }
        public string auth_token { get; set; }
        public string provider_requrl { get; set; }
        public string status { get; set; }
        public string channel { get; set; }
    }
}

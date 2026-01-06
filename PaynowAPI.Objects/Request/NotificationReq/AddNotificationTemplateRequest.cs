using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.NotificationReq
{
    public class AddNotificationTemplateRequest
    {
        // _template_id VARCHAR(200), _telemarketer VARCHAR(20) , _template_name VARCHAR(20),_template_type VARCHAR(20),_header VARCHAR(20),
        // _category VARCHAR(200), _ttype VARCHAR(20) , _consent_type VARCHAR(20),_template_message VARCHAR(20),_adminId VARCHAR(20)
        public string template_id { get; set; }
        public string telemarketer { get; set; }
        public string template_name { get; set; }
        public string template_type { get; set; }
        public string header { get; set; }
        public string category { get; set; }
        public string created_by { get; set; }
        public string template_message { get; set; }
        public string consent_type { get; set; }
        public string ttype { get; set; }
        public string adminId { get; set; }
    }
}

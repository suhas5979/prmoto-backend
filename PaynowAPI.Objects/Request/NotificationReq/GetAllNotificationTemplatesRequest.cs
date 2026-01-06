using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace PaynowAPI.Objects.Request.NotificationReq
{
    public class GetAllNotificationTemplatesRequest
    {
        [Required]
        public string userid { get; set; }
        [Required]
        public string type { get; set; }
    }
}

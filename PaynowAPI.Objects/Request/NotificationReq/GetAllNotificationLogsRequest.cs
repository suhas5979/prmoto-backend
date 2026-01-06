using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Request.NotificationReq
{
    public class GetAllNotificationLogsRequest
    {
        [Required]
        public string userid { get; set; }
        [Required]
        public string type { get; set; }
    }
}

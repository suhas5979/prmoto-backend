using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Request.NotificationReq
{
    public class GetTemplateByIdRequest
    {
        [Required]
        public string templateId { get; set; }
        public List<string> mobile { get; set; }

        public List<string> vars { get; set; }
    }
}

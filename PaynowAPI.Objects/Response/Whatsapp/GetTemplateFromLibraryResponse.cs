using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.Whatsapp
{
    public class GetTemplateFromLibraryResponse
    {
        [Key]
        public string id { get; set; }
        public string fk_user_id { get; set; }
        public string message { get; set; }
        public string template_type { get; set; }
    }
}

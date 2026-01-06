using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Response.Whatsapp
{
    public class CreateImageTemplateStep1MetaResponse
    {
        public string id { get; set; }
        public CreateImageTemplateStep2MetaDebugInfo debug_info { get; set; }
    }

    public class CreateImageTemplateStep2MetaResponse
    {
        public string h { get; set; }
        public CreateImageTemplateStep2MetaDebugInfo debug_info { get; set; }
    }

    public class CreateImageTemplateStep2MetaDebugInfo
    {
        public bool retriable { get; set; }
        public string type { get; set; }
        public string message { get; set; }
    }


}

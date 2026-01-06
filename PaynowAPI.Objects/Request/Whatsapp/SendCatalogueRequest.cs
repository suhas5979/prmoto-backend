using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.Whatsapp
{
    public class SendCatalogueRequest
    {
        public string userid { get; set; }
        public string secret { get; set; }
        public string templateName { get; set; }
        public List<string> contacts { get; set; }
        public List<string> bodyParams { get; set; }
    }

    public class SendCatalogueAPIRequest
    {
        public string messaging_product { get; set; }
        public string recipient_type { get; set; }
        public string to { get; set; }
        public string type { get; set; }
        public Template template { get; set; }

        public class Component
        {
            public string type { get; set; }
            public List<Parameter> parameters { get; set; }
            public string sub_type { get; set; }
            public string? index { get; set; }
        }

        public class Language
        {
            public string code { get; set; }
        }

        public class Parameter
        {
            public string type { get; set; }
            public string text { get; set; }
        }

        public class Template
        {
            public string name { get; set; }
            public Language language { get; set; }
            public List<Component> components { get; set; }
        }
    }


}

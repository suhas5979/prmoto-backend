using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.Whatsapp
{

    public class WhatsappExecuteTemplateRequest
    {
        public string userid { get; set; }
        public string secret { get; set; }
        public string templateName { get; set; }
        public string languageCode { get; set; }
        public string messaging_product { get; set; }
        public List<string> contacts { get; set; }
        public List<string> headerParams { get; set; }
        public List<string> bodyParams { get; set; }
        public List<string> footerParams { get; set; }
        public string type { get; set; }
        public string execute_type { get; set; }
        public string format { get; set; }
    }
    public class WhatsappExecuteTemplateAPIRequest
    {
        public string messaging_product { get; set; }
        public List<string> to { get; set; }
        public string type { get; set; }
        public Template template { get; set; }
        public class Component
        {
            public string type { get; set; }
            public List<Parameter> parameters { get; set; }
        }

        public class Language
        {
            public string code { get; set; }
        }

        public class Parameter
        {
            public string type { get; set; }
            public string text { get; set; }
            public ImageTemplateParameterImage image { get; set; }
            public TemplateParameterVideo video { get; set; }
            public TemplateParameterDocument document { get; set; }

        }
        public class TemplateParameterVideo
        {
            public string id { get; set; }
        }

        public class TemplateParameterDocument
        {
            public string id { get; set; }
        }

        public class ImageTemplateParameter
        {
            public string type { get; set; }
            public ImageTemplateParameterImage image { get; set; }
        }

        public class ImageTemplateParameterImage
        {
            public string link { get; set; }
        }

        public class Template
        {
            public string name { get; set; }
            public Language language { get; set; }
            public List<Component> components { get; set; }
        }
    }
  


}

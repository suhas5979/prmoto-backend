using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.Whatsapp
{

    public class EditTemplateRequest
    {
        public string userid { get; set; }
        public string secret { get; set; }
        public string templateId { get; set; }

        public string name { get; set; }
        public string language { get; set; }
        public string category { get; set; }

        public List<object> components { get; set; }
    }

    public class EditTemplateMetaRequest
    {
        public string name { get; set; }
        public string language { get; set; }
        public string category { get; set; }
        public List<object> components { get; set; }

        public class EditTemplateButton
        {
            public string type { get; set; }
            public string text { get; set; }
        }

        public class EditTemplateComponent
        {
            public string type { get; set; }
            public string format { get; set; }
            public string text { get; set; }
            public EditTemplateExample example { get; set; }
            public List<EditTemplateButton> buttons { get; set; }
        }

        public class EditTemplateExample
        {
            public List<string> header_text { get; set; }
            public List<List<string>> body_text { get; set; }
        }
    }







}

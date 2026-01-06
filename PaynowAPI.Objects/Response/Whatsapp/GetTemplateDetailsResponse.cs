using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Response.Whatsapp
{
    public class GetTemplateDetailsResponse
    {
    }

    public class DeleteTemplateApiResponse
    {
        public bool success { get; set; }
        public Error error { get; set; }
    }

    public class GetTemplateDetailsApiResponse
    {
        public List<TemplateList> data { get; set; }
        public Paging paging { get; set; }

        public class GetTemplateDetailsComponent
        {
            public string type { get; set; }
            public string format { get; set; }
            public TemplateDetailsExample example { get; set; }
            public string text { get; set; }
            public List<TemplateDetailsButton> buttons { get; set; }
        }

        public class TemplateDetailsExample
        {
            public List<string> header_handle { get; set; }
            public List<List<string>> body_text { get; set; }
        }

        public class TemplateDetailsButton
        {
            public string type { get; set; }
            public string text { get; set; }
            public string url { get; set; }
        }

        public class Cursors
        {
            public string before { get; set; }
            public string after { get; set; }
        }

        public class TemplateList
        {
            public string name { get; set; }
            public List<GetTemplateDetailsComponent> components { get; set; }
            public string language { get; set; }
            public string status { get; set; }
            public string category { get; set; }
            public string id { get; set; }
        }

        public class Paging
        {
            public Cursors cursors { get; set; }
        }
    }



   
}

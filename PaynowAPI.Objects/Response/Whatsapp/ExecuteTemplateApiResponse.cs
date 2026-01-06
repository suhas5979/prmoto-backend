using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Response.Whatsapp
{
    public class ExecuteTemplateApiResponse
    {
        public string messaging_product { get; set; }
        public List<Contact> contacts { get; set; }
        public List<Message> messages { get; set; }
        public ExecuteTemplateApiError error { get; set; }
    }

    public class Contact
    {
        public string input { get; set; }
        public string wa_id { get; set; }
    }

    public class Message
    {
        public string id { get; set; }
        public string message_status { get; set; }
    }

    public class ExecuteTemplateApiError
    {
        public string message { get; set; }
        public string type { get; set; }
        public int code { get; set; }
        public ExecuteTemplateApiErrorData error_data { get; set; }
        public string fbtrace_id { get; set; }
    }

    public class ExecuteTemplateApiErrorData
    {
        public string messaging_product { get; set; }
        public string details { get; set; }
    }

}

using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Response.Whatsapp
{

    public class CreateTemplateAPIResponse
    {
        public string id { get; set; }
        public string status { get; set; }
        public string category { get; set; }
        public Error error { get; set; }
    }
    public class Error
    {
        public string message { get; set; }
        public string type { get; set; }
        public int code { get; set; }
        public ErrorData error_data { get; set; }
        public int error_subcode { get; set; }
        public bool is_transient { get; set; }
        public string error_user_title { get; set; }
        public string error_user_msg { get; set; }
        public string fbtrace_id { get; set; }
    }

    public class ErrorData
    {
        public List<List<string>> blame_field_specs { get; set; }
    }


}

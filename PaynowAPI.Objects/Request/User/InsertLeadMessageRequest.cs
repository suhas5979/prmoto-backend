using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.User
{
    public class InsertLeadMessageRequest
    {
        public string mobile { get; set; }
        public string email { get; set; }
        public string name { get; set; }
        public string message { get; set; }
        public string source { get; set; }
        public string callback { get; set; }
    }
}

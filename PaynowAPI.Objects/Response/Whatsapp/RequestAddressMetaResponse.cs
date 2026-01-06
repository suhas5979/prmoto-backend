using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Response.Whatsapp
{
    public class RequestAddressMetaResponse
    {
        public string messaging_product { get; set; }
        public List<Contact> contacts { get; set; }
        public List<Message> messages { get; set; }
    }

    public class RequestAddressMetaContact
    {
        public string input { get; set; }
        public string wa_id { get; set; }
    }

    public class RequestAddressMetaMessage
    {
        public string id { get; set; }
    }

   
}

using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.Whatsapp
{
    public class WhatsappHiReplyRequest
    {
    }

    public class WhatsappHiReplyAPIRequest
    {
        public string messaging_product { get; set; }
        public string recipient_type { get; set; }
        public string to { get; set; }
        public string type { get; set; }
        public Interactive interactive { get; set; }

        public class Action
        {
            public List<Button> buttons { get; set; }
            public string name { get; set; }
            public Parameters parameters { get; set; }
        }

        public class Parameters
        {
            public string display_text { get; set; }
            public string url { get; set; }
        }

        public class Body
        {
            public string text { get; set; }
        }

        public class Button
        {
            public string type { get; set; }
            public Reply reply { get; set; }
        }

        public class Footer
        {
            public string text { get; set; }
        }

        public class Header
        {
            public string type { get; set; }
            public string text { get; set; }
        }

        public class Interactive
        {
            public string type { get; set; }
            public Header header { get; set; }
            public Body body { get; set; }
            public Footer footer { get; set; }
            public Action action { get; set; }
        }

        public class Reply
        {
            public string id { get; set; }
            public string title { get; set; }
        }
    }




}

using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.Order
{
    public class SendPaymentLinkAPIRequest
    {
        public string messaging_product { get; set; }
        public string recipient_type { get; set; }
        public string to { get; set; }
        public string type { get; set; }
        public SendPaymentLinkAPIInteractive interactive { get; set; }

        public class SendPaymentLinkAPIAction
        {
            public string name { get; set; }
            public SendPaymentLinkAPIParameters parameters { get; set; }
        }

        public class SendPaymentLinkAPIBody
        {
            public string text { get; set; }
        }

        public class SendPaymentLinkAPIFooter
        {
            public string text { get; set; }
        }

        public class SendPaymentLinkAPIHeader
        {
            public string type { get; set; }
            public string text { get; set; }
            public SendPaymentLinkAPIImage image { get; set; }
        }

        public class SendPaymentLinkAPIImage
        {
            public string link { get; set; }
        }

        public class SendPaymentLinkAPIInteractive
        {
            public string type { get; set; }
            public SendPaymentLinkAPIHeader header { get; set; }
            public SendPaymentLinkAPIBody body { get; set; }
            public SendPaymentLinkAPIFooter footer { get; set; }
            public SendPaymentLinkAPIAction action { get; set; }
        }

        public class SendPaymentLinkAPIParameters
        {
            public string display_text { get; set; }
            public string url { get; set; }
        }
    }



  
}

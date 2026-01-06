using System;
using System.Collections.Generic;
using System.Text;
using static PaynowAPI.Objects.Request.Whatsapp.WhatsappHiReplyAPIRequest;

namespace PaynowAPI.Objects.Request.Whatsapp
{

    public class RequestAddressMetaRequest
    {
        public string messaging_product { get; set; }
        public string recipient_type { get; set; }
        public string to { get; set; }
        public string type { get; set; }
        public RequestAddressMetaInteractive interactive { get; set; }
    }

    public class RequestAddressMetaAction
    {
        public string name { get; set; }
        public string button { get; set; }
        public RequestAddressMetaParameters parameters { get; set; }
        public List<RequestAddressButton> buttons { get; set; }

        public List<RequestAddressMetaSection> sections { get; set; }
    }

    public class RequestAddressMetaSectionRow
    {
        public string id { get; set; }
        public string title { get; set; }
        public string description { get; set; }
    }

    public class RequestAddressMetaSection
    {
        public string title { get; set; }
        public List<RequestAddressMetaSectionRow> rows { get; set; }
    }


    public class RequestAddressMetaBody
    {
        public string text { get; set; }
    }

    public class RequestAddressMetaFooter
    {
        public string text { get; set; }
    }

    public class RequestAddressMetaInteractive
    {
        public string type { get; set; }
        public RequestAddressMetaBody body { get; set; }
        public Header header { get; set; }
        public RequestAddressMetaFooter footer { get; set; }
        public RequestAddressMetaAction action { get; set; }
    }

    public class RequestAddressMetaParameters
    {
        public string country { get; set; }
        public RequestAddressMetaValues values { get; set; }

        public string flow_message_version { get; set; }
        public string flow_token { get; set; }
        public string flow_id { get; set; }
        public string flow_cta { get; set; }
        public string flow_action { get; set; }
        public FlowActionPayload flow_action_payload { get; set; }
    }

    public class FlowActionPayload
    {
        public string screen { get; set; }
        public FlowData data { get; set; }
    }

    public class FlowData
    {
        public string subtotal { get; set; }
        public string delivery_fee { get; set; }
        public string taxes { get; set; }
        public string other_fee { get; set; }
        public string total { get; set; }
    }

    public class RequestAddressMetaValues
    {
        public string name { get; set; }
        public string phone_number { get; set; }
    }

    public class RequestAddressButton
    {
        public string type { get; set; }
        public RequestAddressButtonReply reply { get; set; }
    }

    public class RequestAddressButtonReply
    {
        public string id { get; set; }
        public string title { get; set; }
    }


}

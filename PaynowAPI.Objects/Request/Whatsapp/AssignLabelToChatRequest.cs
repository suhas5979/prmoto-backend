using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.Whatsapp
{
    public class AssignLabelToChatRequest
    {
        public string contactId { get; set; }
        public string contactNumber { get; set; }
        public string userid { get; set; }
        public ChatLabelEntity label { get; set; }
    }

    public class GetChatLabelsRequest
    {
        public string userid { get; set; }
    }

    public class AssignUserToChatRequest
    {
        public string contactId { get; set; }
        public string teamMemberId { get; set; }
        public string userid { get; set; }
    }
    public class ChatLabelEntity
    {
        public string icon { get; set; }
        public string color { get; set; }
        public string title { get; set; }
        public string description { get; set; }
    }
}

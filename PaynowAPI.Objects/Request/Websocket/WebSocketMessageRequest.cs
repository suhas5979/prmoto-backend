using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.Websocket
{
    public class WebSocketMessageRequest
    {
        public string SenderId { get; set; }
        public string ReceiverId { get; set; }
        public string Message { get; set; }
    }

    public class WebSocketMessageItemRequest
    {
        public string SenderId { get; set; }
        public string ReceiverId { get; set; }
        public string Message { get; set; }
    }
}

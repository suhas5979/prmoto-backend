using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.Whatsapp
{
    public class AddWhatsappCredentialsRequest
    {
        // _userid VARCHAR(20) , _appid VARCHAR(2000), _bussinness_acc_id VARCHAR(20) , 
        // _token VARCHAR(2000), _phone_no_id VARCHAR(2000)

        public string userid { get; set; }
        public string appId { get; set; }
        public string businessAccId { get; set; }
        public string token { get; set; }
        public string phoneNoId { get; set; }
    }

    public class WebsocketTestRequest
    {
        public string SenderId { get; set; }
        public string ReceiverId { get; set; }
        public string roomId { get; set; }
        public string message { get; set; }
    }
}

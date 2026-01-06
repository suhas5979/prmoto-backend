using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.Support
{
    internal class GetSupportChatUserResponse
    {
    }

    public class GetSupportChatUserSPResponse
    {
        // `pk_chat_user_id` AS 'id' , `user_name` , `user_mobile` , `user_email` , `last_message` , `created_on` , `updated_on`
        [Key]
        public string id { get; set; }
        public string user_name { get; set; }
        public string user_mobile { get; set; }
        public string user_email { get; set; }
        public string last_message { get; set; }
        public string created_on { get; set; }
        public string updated_on { get; set; }
    }
}

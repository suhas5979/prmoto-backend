using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.User
{
    public class GetAllUserListSPResponse
    {
        // userid  user_mobile  user_email                    user_name          user_status  
        [Key]
        public string id { get; set; }
        public string userid { get; set; }
        public string user_mobile { get; set; }
        public string user_email { get; set; }
        public string user_name { get; set; }
        public string user_status { get; set; }
    }
}

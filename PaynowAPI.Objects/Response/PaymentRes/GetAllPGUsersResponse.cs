using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.PaymentRes
{
    public class GetAllPGUsersResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public List<GetAllPGUsersItem> data { get; set; }
    }
    public class GetAllPGUsersItem
    {
        // pk_user_id  user_mobile  user_name          user_type  user_code    plan  portal  Extra 
        [Key]
        public string pk_user_id { get; set; }
        public string user_mobile { get; set; }
        public string user_name { get; set; }
        public string user_type { get; set; }
        public string user_code { get; set; }

        public string plan { get; set; }
        public string portal { get; set; }
        public string Extra { get; set; }
    }
}

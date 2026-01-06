using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.User
{
    public class GetUserRolesSPResponse
    {
        // id  role_title   status  indate
        [Key]
        public string id { get; set; }
        public string role_title { get; set; }
        public string status { get; set; }
        public string indate { get; set; }
    }

    public class GetUserAccountsSPResponse
    {
        //   id  account_id  status    account_name 
        [Key]
        public string id { get; set; }
        public string account_id { get; set; }
        public string status { get; set; }
        public string account_name { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.PG
{
    public class UserRedeemRewardResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
    }
    public class UserRedeemRewardItem
    {
        // id  fk_user_id  acc_no  acc_ifsc  status  api_response  orderid  indate  update
        [Key]
        public string Id { get; set; }
        public string Message { get; set; }
        public string Extra { get; set; }
    }
}

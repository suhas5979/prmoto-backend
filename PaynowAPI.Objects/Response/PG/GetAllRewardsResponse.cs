using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.PG
{
    public class GetAllRewardsResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public List<GetAllRewardsItem> data { get; set; }
    }
    public class GetAllRewardsItem
    {
        // id  fk_user_id  coupon_code    amount  reward_type  reward_title           reward_desc
        // // reward_scratched  redeem_status  indate               update               expire_on  earned_on  reward_img
        [Key]
        public string id { get; set; }
        public string user_code { get; set; }
        public string user_name { get; set; }
        public string user_mobile { get; set; }
        public string coupon_code { get; set; }
        public string amount { get; set; }
        public string reward_type { get; set; }
        public string reward_title { get; set; }
        public string reward_desc { get; set; }
        public string reward_scratched { get; set; }
        public string redeem_status { get; set; }
        public string expire_on { get; set; }
        public string earned_on { get; set; }
        public string reward_img { get; set; }
        public string indate { get; set; }
        public string update { get; set; }
    }
}

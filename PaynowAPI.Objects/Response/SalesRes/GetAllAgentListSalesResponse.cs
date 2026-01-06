using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.SalesRes
{

    public class GetAllAgentListSalesResponse
    {

        public string status { get; set; }
        public string msg { get; set; }
        public List<GetAllAgentListSalesItem> data { get; set; }

    }
    public class GetAllAgentListSalesItem
    {

        //  id  user_code  user_mobile        user_email   user_name   user_type    user_shopname     user_created_by  parent_level_1  parent_level_2  parent_level_3  kyc_status  created_on  kyc_on
        [Key]

        public string id { get; set; }
        public string user_code { get; set; }
        public string user_mobile { get; set; }
        public string user_email { get; set; }
        public string user_name { get; set; }
        public string user_type { get; set; }
        public string user_shopname { get; set; }
        public string user_created_by { get; set; }
        public string parent_level_1 { get; set; }
        public string parent_level_2 { get; set; }
        public string parent_level_3 { get; set; }
        public string kyc_status { get; set; }
        public string created_on { get; set; }
        public string kyc_on { get; set; }

    }
}

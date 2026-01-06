using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.PaymentRes
{

    public class GetAllCategoriesBBPSResponse
    {

        public string status { get; set; }
        public string msg { get; set; }
        public List<GetAllCategoriesBBPSItem> data { get; set; }

    }
    public class GetAllCategoriesBBPSItem
    {
        //     id  category_name           online_category_id  status  image   offline_status  web_icon  online_status  offline_category_id  
        [Key]
        public string id { get; set; }
        public string category_name { get; set; }
        public string online_category_id { get; set; }
        public string status { get; set; }
        public string image { get; set; }
        public string offline_status { get; set; }
        public string web_icon { get; set; }
        public string online_status { get; set; }
        public string offline_category_id { get; set; }

    }
}

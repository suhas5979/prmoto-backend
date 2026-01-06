using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.PaymentRes
{
    public class GetAllServicesResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public List<GetAllServicesItem> data { get; set; }
    }
    public class GetAllServicesItem
    {
        // pk_menu_id  menu_title                 status  indate               menu_url                             menu_icon                menu_type  role_id 
        [Key]
        public string pk_menu_id { get; set; }
        public string menu_title { get; set; }
        public string status { get; set; }
        public string indate { get; set; }
        public string menu_url { get; set; }
        public string menu_icon { get; set; }
        public string menu_type { get; set; }
        public string role_id { get; set; }

    }
}

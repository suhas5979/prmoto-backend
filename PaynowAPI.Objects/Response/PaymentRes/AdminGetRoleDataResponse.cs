using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.PaymentRes
{

    public class AdminGetRoleDataResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public List<AdminGetRoleDataItem> menus { get; set; }
        public List<AdminGetRoleDataItem2> sub_menus { get; set; }
    }
     public class AdminGetRoleDataItem
    {
        [Key]
        public string pk_menu_id { get; set; }
        public string menu_title { get; set; }
        public string menu_icon { get; set; }
        public string menu_url { get; set; }
        public string menu_id { get; set; }
        public string str_access_rights { get; set; }
    }

    public class AdminGetRoleDataItem2
    {
        [Key]
        public string pk_menu_id { get; set; }
        public string menu_title { get; set; }
        public string menu_icon { get; set; }
        public string menu_url { get; set; }
        public string menu_id { get; set; }
        public string str_access_rights { get; set; }
    }
}

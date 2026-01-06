using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.Admin
{
    class AdminAccessResponse
    {
    }

    public class AdminAccessSPResponse
    {
        // id pk_menu_id  pk_submenu_id menu_title     menu_icon menu_url          submenu_title submenu_icon  submenu_url menu_type
        [Key]
        public string id { get; set; }
        public string pk_menu_id { get; set; }
        public string pk_submenu_id { get; set; }
        public string menu_title { get; set; }
        public string menu_icon { get; set; }
        public string menu_url { get; set; }
        public string submenu_title { get; set; }
        public string submenu_icon { get; set; }
        public string submenu_url { get; set; }
        public string menu_type { get; set; }
    }

    public class AdminAccessSPResponse1
    {
        // id pk_menu_id  pk_submenu_id menu_title     menu_icon menu_url          submenu_title submenu_icon  submenu_url menu_type
        [Key]
        public string id { get; set; }
        public string pk_menu_id { get; set; }
        public string pk_submenu_id { get; set; }
        public string menu_title { get; set; }
        public string menu_icon { get; set; }
        public string menu_url { get; set; }
        public string menu_type { get; set; }
        public List<AdminAccessSPResponse2> submenus { get; set; }
    }


    public class AdminAccessSPResponse2
    {
        // id pk_menu_id  pk_submenu_id menu_title     menu_icon menu_url          submenu_title submenu_icon  submenu_url menu_type
        [Key]
        public string id { get; set; }
        public string submenu_title { get; set; }
        public string submenu_icon { get; set; }
        public string submenu_url { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.User
{
    class GetUserAccessResponse
    {
    }

    public class GetUserAccessMenuItem
    {
        [Key]
        public string id { get; set; }
        public string menu_title { get; set; }
        public string menu_url { get; set; }
        public string menu_icon { get; set; }
        public List<GetUserAccessSubmenuItem> submenus { get; set; }
    }

    public class GetUserAccessSubmenuItem
    {
        [Key]
        public string id { get; set; }
        public string submenu_title { get; set; }
        public string submenu_url { get; set; }
        public string submenu_icon { get; set; }
        public string submenu_status { get; set; }
    }

    public class GetUserAccessSPResponse
    {
        //   id  submenu_title  submenu_url                submenu_icon  submenu_status  menu_title  menu_url
        [Key]
        public string id { get; set; }
        public string submenu_title { get; set; }
        public string submenu_url { get; set; }
        public string submenu_icon { get; set; }
        public string submenu_status { get; set; }
        public string menu_title { get; set; }
        public string menu_url { get; set; }
        public string menu_icon { get; set; }
    }
}

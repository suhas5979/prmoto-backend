using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.PmsRes
{

    public class GetPropertyMemberAccessInfoResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public List<PropertyMemberAccess> data { get; set; }
    }
    public class PropertyMemberAccessInfoItem
    {
        [Key]
        public string fk_member_id { get; set; }
        public string access_string { get; set; }
        public string status { get; set; }
        public string indate { get; set; }
        public string access_update { get; set; }
    }

    public class PropertyMemberAccesMenuItem
    {
        [Key]
        public string menu_id { get; set; }
        public string menu_title { get; set; }
        public string menu_status { get; set; }
        public string role { get; set; }
    }

    public class PropertyMemberAccess
    {
        [Key]
        public string menu_title { get; set; }
        public string menu_id { get; set; }
        public string menu_status { get; set; }
        public string role { get; set; }
    }
}

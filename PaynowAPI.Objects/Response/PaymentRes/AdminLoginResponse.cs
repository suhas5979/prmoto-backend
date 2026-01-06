using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Response.PaymentRes
{
    public class AdminLoginResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public AdminLoginItem data { get; set; }
    }

    public class AdminLoginItem
    {
        public string Id { get; set; }
        public string Message { get; set; }
        public string? adname { get; set; }
        public string? adminno { get; set; }
        public string? PortalId { get; set; }
        public string? fk_role_id { get; set; }
        public string? rolename { get; set; }
        public string? mobile { get; set; }
        public string? pkid { get; set; }
        public string? userType { get; set; }

        public AdminLoginItem()
        {
            Id = "";
            Message = "";
            adname = null;
            adminno = null;
            PortalId = null;
            fk_role_id = null;
            rolename = null;
            mobile = null;
            pkid = null;
            userType = "Orphan";
        }

    }
}

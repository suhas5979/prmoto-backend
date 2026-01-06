using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.Admin
{
    public class GetAllVendorTopupAdmin
    {
        public string status { get; set; }
        public string msg { get; set; }
        public List<GetAllVendorTopupItem> data { get; set; }
    }
    public class GetAllVendorTopupItem
    {
        // id  fk_user_id  acc_no  acc_ifsc  status  api_response  orderid  indate  update
        [Key]
        public string id { get; set; }
        public string admin_user { get; set; }
        public string acc_no { get; set; }
        public string acc_ifsc { get; set; }
        public string api_response { get; set; }
        public string status { get; set; }
        public string orderid { get; set; }
        public string amount { get; set; }
        public string rrn { get; set; }
        public string vendor { get; set; }
        public string indate { get; set; }
        public string update { get; set; }
    }
}

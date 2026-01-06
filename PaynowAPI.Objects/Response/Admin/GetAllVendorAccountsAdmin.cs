using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.Admin
{
    public class GetAllVendorAccountsAdmin
    {
        public string status { get; set; }
        public string msg { get; set; }
        public List<GetAllVendorAccountsAdminItem> data { get; set; }
    }
    public class GetAllVendorAccountsAdminItem
    {
        // id  vendor_name  vendor_alias  acc_no            acc_ifsc     status  txn_mode  indate               update
        [Key]
        public string id { get; set; }
        public string vendor_name { get; set; }
        public string vendor_alias { get; set; }
        public string acc_no { get; set; }
        public string acc_ifsc { get; set; }
        public string status { get; set; }
        public string txn_mode { get; set; }
        public string bank_name { get; set; }
        public string indate { get; set; }
        public string update { get; set; }
    }
}

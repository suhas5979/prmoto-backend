using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.PaymentRes
{
    public class GetUserConfigSettingsResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public GetUserConfigSettingsItem data { get; set; }
    }
    public class GetUserConfigSettingsItem
    {
        [Key]
        public string add_balance_otp { get; set; }
        public string reverse_balance_otp { get; set; }
        public string dmt_limit_from { get; set; }
        public string dmt_limit_to { get; set; }
        public string dmt_express_limit_from { get; set; }
        public string dmt_express_limit_to { get; set; }
        public string settlement_limit_from { get; set; }
        public string settlement_limit_to { get; set; }
        public string aeps_cw_limit_from { get; set; }
        public string aeps_cw_limit_to { get; set; }
        public string aeps_ap_limit_from { get; set; }
        public string aeps_ap_limit_to { get; set; }
        public string login_otp { get; set; }
        

    }
}

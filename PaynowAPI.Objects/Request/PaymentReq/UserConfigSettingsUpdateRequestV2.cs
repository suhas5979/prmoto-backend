using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.PaymentReq
{
    public class UserConfigSettingsUpdateRequestV2
    {
        
        public string userid { get; set; }
        public string type { get; set; }
        public string step { get; set; }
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

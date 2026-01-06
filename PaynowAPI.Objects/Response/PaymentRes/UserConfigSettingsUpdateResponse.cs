using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.PaymentRes
{
    public class UserConfigSettingsUpdateResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public UserConfigSettingsUpdateItem data { get; set; }
    }
    public class UserConfigSettingsUpdateItem
    {
        [Key]
        public string Result { get; set; }
        public string Message { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.BBPS.Request
{
    public class Custdetails
    {
        public string mobileNo { get; set; }
        public CustomerTag[] customerTags { get; set; }
    }
}

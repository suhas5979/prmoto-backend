using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Response.DMT
{
    public class CreateRemitterResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public AksCheckRemitter.RootObject data { get; set; }

    }
}

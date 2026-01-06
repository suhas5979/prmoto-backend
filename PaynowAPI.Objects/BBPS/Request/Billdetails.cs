using PaynowAPI.Objects.BBPS.Response;
using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.BBPS.Request
{
    public class Billdetails
    {
        public string billerId { get; set; }
        public Customerparams1[] customerParams { get; set; }
    }
}

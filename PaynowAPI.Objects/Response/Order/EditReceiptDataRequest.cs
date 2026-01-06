using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Response.Order
{
    public class EditReceiptDataRequest
    {
        public string userid { get; set; }
        public string address { get; set; }
        public string phone_no { get; set; }
        public string tagLine1 { get; set; }
        public string tagLine2 { get; set; }
        public string watermark1 { get; set; }
        public string watermark2 { get; set; }
        public string gst { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.Order
{
    public class WhatsappOrderAddressFormValuesRequest
    {
        public WhatsappOrderAddressFormValuesValues values { get; set; }
    }

    public class WhatsappOrderAddressFormValuesValues
    {
        public string in_pin_code { get; set; }
        public string building_name { get; set; }
        public string landmark_area { get; set; }
        public string address { get; set; }
        public string tower_number { get; set; }
        public string city { get; set; }
        public string name { get; set; }
        public string phone_number { get; set; }
        public string house_number { get; set; }
        public string floor_number { get; set; }
        public string state { get; set; }

    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.User
{
    public class AddDeliveryPersonsRequest
    {
        public string userid { get; set; }
        public string contactName { get; set; }
        public string contactNumber { get; set; }
        public string location { get; set; }
    }
}

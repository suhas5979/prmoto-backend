using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.Inventory
{
    public class GetInventoryItemDetailsRequest
    {
        public string userid { get; set; }
        public string itemId { get; set; }
    }
}

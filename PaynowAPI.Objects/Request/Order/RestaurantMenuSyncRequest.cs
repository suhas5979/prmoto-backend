using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.Order
{
    public class RestaurantMenuSyncRequest
    {
    }

    public class RestaurantMenuSyncWithChaafoRequest
    {
        public string merchantKey { get; set; }
        public string userId { get; set; }
    }
}

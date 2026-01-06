using PaynowAPI.Objects.Response.Order;
using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.Order
{
    class FreeItemsOnOrderRequest
    {
    }
    public class GetFreeItemsRequest
    {
        public string userid { get; set; }
        public string orderType { get; set; }
        public string amount { get; set; }
    }

    public class AddFreeItemsRequest
    {
        public string userid { get; set; }
        public string minAmount { get; set; }
        public string singleUse { get; set; }
        public GetMerchantMenuItemsMenuItem3 item { get; set; }

    }
}

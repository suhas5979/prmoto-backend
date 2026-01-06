using PaynowAPI.Objects.Response.Order;
using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.Order
{
    public class UpdateStockRequest
    {
        public string userid { get; set; }
        public string id { get; set; }
        public string type { get; set; }
        public string stock { get; set; }
        public string inStock { get; set; }
    }

    public class UpdateCustomizationRequest
    {
        public string userid { get; set; }
        public string id { get; set; }
        public string type { get; set; }
        public List<GetCatalogItemCustomization> customizations { get; set; }
    }

    public class UpdatePrintConfigRequest
    {
        public string userid { get; set; }
        public object printConfig { get; set; }
    }

    public class GenerateOrderNumberRequest
    {
        public string userid { get; set; }
        public string custMobile { get; set; }
        public string orderType { get; set; }
    }
}

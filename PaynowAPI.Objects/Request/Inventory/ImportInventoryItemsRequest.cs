using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.Inventory
{
    public class ImportInventoryItemsRequest
    {
        public List<ImportInventoryItemsRoot> items { get; set; }
    }

    public class ImportInventoryItemsProduct
    {
        public string name { get; set; }
        public string weight { get; set; }
        public string price { get; set; }
        public string originalPrice { get; set; }
        public string discount { get; set; }
        public string image { get; set; }
        public bool outOfStock { get; set; }
    }

    public class ImportInventoryItemsRoot
    {
        public string category { get; set; }
        public List<ImportInventoryItemsSubcategory> subcategories { get; set; }
    }

    public class ImportInventoryItemsSubcategory
    {
        public string subcategory { get; set; }
        public string url { get; set; }
        public List<ImportInventoryItemsProduct> products { get; set; }
    }

    public class ImportInventoryItemsImageUploadRequest
    {
        public string userid { get; set; }
        public string item_name { get; set; }
        public string image_data { get; set; }
        public string type { get; set; }
    }

}

using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Response.Inventory
{
    class ImportInventoryItemsResponse
    {
    }
    public class ImportInventoryItemsImageUploadResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public string image_name { get; set; }
        public string image_url { get; set; }
        public List<object> errors { get; set; }
    }

}

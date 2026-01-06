using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.PmsRes
{
    public class GetPropertyCollectionDataResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public GetPropertyCollectionDataItem data { get; set; }
    }

    public class GetPropertyCollectionDataItem
    {
        [Key]
        public string daily_collection_amount { get; set; }
        public string weekly_collection_amount { get; set; }
        public string monthly_collection_amount { get; set; }
        public string total_due { get; set; }
    }
}

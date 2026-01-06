using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.PmsRes
{
    public class GetAllCollectionTypesResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public List<CollectionType> data { get; set; }


    }
    public class CollectionType
    {
        [Key]
        public string id { get; set; }
        public string name { get; set; }
        public string type { get; set; }
        public string desc { get; set; }
        public string status { get; set; }

    }
}

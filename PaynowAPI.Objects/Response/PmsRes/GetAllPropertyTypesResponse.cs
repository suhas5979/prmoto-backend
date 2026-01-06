using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.PmsRes
{
    public class GetAllPropertyTypesResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public List<GetAllPropertyType> data { get; set; }


    }
    public class GetAllPropertyType
    {
        [Key]
        public string property_type { get; set; }
        public string status { get; set; }
        public string category_name { get; set; }
        public string category_id { get; set; }

    }
}

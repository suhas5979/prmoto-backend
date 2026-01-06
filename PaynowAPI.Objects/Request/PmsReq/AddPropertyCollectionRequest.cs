using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Request.PmsReq
{

    public class AddPropertyCollectionRequest
    {
        [Key]
        public string propertyid { get; set; }
        public string towerid { get; set; }
        public string memberid { get; set; }
        public string amount { get; set; }
        public string collection_type { get; set; }
        public string duration_type { get; set; }
        public string typedesc { get; set; }
    }

}

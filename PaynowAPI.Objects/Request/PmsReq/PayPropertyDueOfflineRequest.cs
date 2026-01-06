using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Request.PmsReq
{
    public class PayPropertyDueOfflineRequest
    {
        [Key]
        public string userid { get; set; }
        public string propertyid { get; set; }
        public string towerid { get; set; }
        public string collectionid { get; set; }
        public string type { get; set; }
        public string amount { get; set; }
        public string tpin { get; set; }
        public string usercomment { get; set; }
    }
}

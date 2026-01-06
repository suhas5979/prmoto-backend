using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Request.PmsReq
{

    // `sp_r_pms_pay_due`(_userid VARCHAR(20),_propertyid VARCHAR(20),_towerid VARCHAR(20),_collectionid VARCHAR(20),_type VARCHAR(20),_amount VARCHAR(20),_tpin VARCHAR(150),_usercomment VARCHAR(150))
    public class PayPropertyDueRequest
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

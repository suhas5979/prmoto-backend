using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Request.PaymentReq
{
    public class PgUserRegisterRequest
    {
        // _loginid VARCHAR(50),_password VARCHAR(100),_username VARCHAR(100),_tariff VARCHAR(100),
        // _portalId VARCHAR(200),_usertype VARCHAR(200)

        [Required]
        public string mobile { get; set; }
        [Required]
        public string password { get; set; }
        [Required]
        public string name { get; set; }
        public string portalid { get; set; }
        [Required]
        public string tariff { get; set; }
        [Required]
        public string usertype { get; set; }
    }
}

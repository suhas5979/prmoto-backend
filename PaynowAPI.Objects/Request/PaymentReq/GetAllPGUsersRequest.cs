using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Request.PaymentReq
{
    public class GetAllPGUsersRequest
    {
        [Required]
        public string portalid { get; set; }
        [Required]
        public string usertype { get; set; }
    }
}

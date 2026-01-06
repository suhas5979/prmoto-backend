using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Request.AEPS
{
    public class AEPSLoginRequest
    {
        public string token { get; set; }
         
    }
    public class AEPSLoginResponse
    {
        [Key]
        public string token { get; set; }

    }
}

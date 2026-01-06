using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.DbModel
{
    public class SP_CheckValidate
    {
        [Key]
        public bool IsFind { get; set; }
        public string Msg { get; set; }

        public long UserId { get; set; }
    }
}

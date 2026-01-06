using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.DbModel
{
    public  class SP_InsertVirtualAccount
    {
        [Key]
        public long SCode { get; set; }
        public string Msg { get; set; }
    }
}

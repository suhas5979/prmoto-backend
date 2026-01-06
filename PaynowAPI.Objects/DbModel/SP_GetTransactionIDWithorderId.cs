using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.DbModel
{
    public class SP_GetTransactionIDWithorderId
    {
        [Key]
        public int SCode { get; set; }

        public string txtId { get; set; }
        public string Msg { get; set; }
    }
}

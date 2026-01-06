using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.DbModel.SP_Flights
{
    public class SP_GetFlightToken
    {
        [Key]
        public bool IsFind { get; set; }
        public string Msg { get; set; }

        public string TokenId { get; set; }
    }
}

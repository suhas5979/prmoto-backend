using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.DbModel.SP_Flights
{
    public  class SP_InsertFlightToken
    {
        [Key]
        public long SCode { get; set; }
        public string Msg { get; set; }
    }
}

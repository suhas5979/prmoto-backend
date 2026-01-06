using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.DbModel.SP_Flights
{
   public class sp_updateticketBooking
    {
      
            [Key]
            public int SCode { get; set; }
            public string Msg { get; set; }
        }
    }


using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.DbModel.SP_SightSeen
{
   public class SP_SightSeenget
    {
        public class SP_SightSeenSearch
        {
            [Key]
            public int SCode { get; set; }
            public string Msg { get; set; }
        }
    }
}

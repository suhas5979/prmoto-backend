using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.DbModel.SP_Flights
{
    public class SP_GetCountryFlight
    {
        [Key]
        public int countryId { get; set; }
        public string countryName { get; set; }

        public string countryCode { get; set; }

        public string alpha3Code { get; set; }

        public bool IsDomestic { get; set; }
    }
}

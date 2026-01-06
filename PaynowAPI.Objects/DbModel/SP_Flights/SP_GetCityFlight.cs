using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.DbModel.SP_Flights
{
    public class SP_GetCityFlight
    {
        [Key]
        public int CityId { get; set; }
        public string CityCode { get; set; }
        public string CityName { get; set; }
        public string AirportCode { get; set; }
        public string AirportName { get; set; }
        public string CurrencyCode { get; set; }
        
    }
}

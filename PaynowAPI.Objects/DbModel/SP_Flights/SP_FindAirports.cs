using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.Json.Serialization;
namespace PaynowAPI.Objects.DbModel.SP_Flights
{
   public class SP_FindAirports
    {
        [Key]
        public string CityName { get; set; }
        public string AirportCode { get; set; }
        public string AirportName { get; set; }
        public string CurrencyCode { get; set; }
        public string CountryName { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Entities.Flight
{
    public  class FlightAuthenticationModel
    {
        
        [Required]
        public string UserName { get; set; }
    }
}

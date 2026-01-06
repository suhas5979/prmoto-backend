using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Request.FlightsReq
{
   public class FlightSendChangeRequest
    {
        [Required]
        public int BookingId { get; set; }
        [Required]
        public int RequestType { get; set; }
        [Required]
        public int CancellationType { get; set; }
        [Required]
        public string Remarks { get; set; }
        [Required]
        public string EndUserIp { get; set; }
        [Required]
        public string TokenId { get; set; }
    }
}

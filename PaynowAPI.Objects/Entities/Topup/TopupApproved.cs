using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Entities.Topup
{
    public class TopupApproved
    {
        [Required]
        public long topUpId { get; set; }
        [Required]
        public long UserId { get; set; }

        [Required]
        public bool? IsApproved { get; set; }
    }
}

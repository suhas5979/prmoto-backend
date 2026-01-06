using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Request.DMT
{
    public class VerifyAccountDmtRequest
    {
        [Required]
        public string beneMobile { get; set; }
        [Required]
        public string userid { get; set; }
        [Required]
        public string ifsc { get; set; }
        [Required]
        public string accountno { get; set; }
        [Required]
        public string paytmlimit { get; set; }
        [Required]
        public string bankitlimit { get; set; }
        [Required]
        public string beneName { get; set; }
        [Required]
        public string remitterNumber { get; set; }

        [Required]
        public string device { get; set; }
        [Required]
        public string latitude { get; set; }
        [Required]
        public string longitude { get; set; }

    }
}

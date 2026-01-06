using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.DbModel
{
    public class SP_GetTopupInfo
    {
        [Key]
        public long topUpId { get; set; }

        public decimal amount { get; set; }

        public long userId { get; set; }

        public bool IsApproved { get; set; }

        public string CreatedBy { get; set; }

        public DateTime CreatedOn { get; set; }

        public string UpdatedBy { get; set; }

        public DateTime ? UpdatedOn { get; set; }
        public int ? RecordCount { get; set; }
    }
}

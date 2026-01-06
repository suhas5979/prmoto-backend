using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Entities.Topup
{
    public class TopupRequest
    {
        [Required]
        public long UserId { get; set; }
        [Required]
        public decimal Amount { get; set; }

        public bool? IsApproved { get; set; }

        [Required]
        public string TransactionId { get; set; }

        [Required]
        public DateTime TransactionDate { get; set; }
        [Required]
        public string BankName { get; set; }
        [Required]
        public int PaymentMode { get; set; }

        public string Remarks { get; set; }
    }
}

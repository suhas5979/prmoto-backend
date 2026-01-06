using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.PaymentRes
{
    public class AddBankAccountCreditCardKycResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public AddBankAccountCreditCardKycItem data { get; set; }
    }
    public class AddBankAccountCreditCardKycItem
    {
        [Key]
        public string Id { get; set; }
        public string Message { get; set; }
        public string Extra { get; set; }
    }
}

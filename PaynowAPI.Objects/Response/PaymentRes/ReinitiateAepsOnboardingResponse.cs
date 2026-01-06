using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Response.PaymentRes
{
    public class ReinitiateAepsOnboardingResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public ReinitiateAepsOnboardingItem data { get; set; }
    }
    public class ReinitiateAepsOnboardingItem
    {
        public string Id { get; set; }
        public string Message { get; set; }
        public string Extra { get; set; }
    }
}

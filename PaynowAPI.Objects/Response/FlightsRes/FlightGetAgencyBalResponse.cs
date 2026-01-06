using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Response.FlightsRes
{
  public  class FlightGetAgencyBalResponse
    {
        public int AgencyType { get; set; }
        public float CashBalance { get; set; }
        public object CashBalanceInPrefCurrency { get; set; }
        public float CreditBalance { get; set; }
        public object CreditBalanceInPrefCurrency { get; set; }
        public bool DomHotelConfirmBookingLimitRequired { get; set; }
        public int DomHotelHoldBalanceLeft { get; set; }
        public object DomHotelHoldBalanceLeftInPrefCurrency { get; set; }
        public Error0 Error { get; set; }
        public bool IntlHotelConfirmBookingLimitRequired { get; set; }
        public int IntlHotelHoldBalanceLeft { get; set; }
        public object IntlHotelHoldBalanceLeftInPrefCurrency { get; set; }
        public bool IsNonAirOverrideCreditLimit { get; set; }
        public bool IsOverrideCreditLimit { get; set; }
        public object PreferredCurrency { get; set; }
        public int Status { get; set; }
    }

    public class Error0
    {
        public int ErrorCode { get; set; }
        public string ErrorMessage { get; set; }
    }

}


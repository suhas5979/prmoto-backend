using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Response.HotelRes
{
  public class HotelBookResponse
    {
        public BookResult BookResult { get; set; }
    }
    public class BookResult
    {
        public bool VoucherStatus { get; set; }
        public int ResponseStatus { get; set; }
        public Error11 Error { get; set; }
        public string TraceId { get; set; }
        public int Status { get; set; }
        public string HotelBookingStatus { get; set; }
        public string InvoiceNumber { get; set; }
        public string ConfirmationNo { get; set; }
        public string BookingRefNo { get; set; }
        public int BookingId { get; set; }
        public bool IsPriceChanged { get; set; }
        public bool IsCancellationPolicyChanged { get; set; }
    }
    public class Error11
    {
        public int ErrorCode { get; set; }
        public string ErrorMessage { get; set; }
    }
}

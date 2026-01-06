using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Response.HotelRes
{
  public  class Authentication1
    {
        public int Status { get; set; }
        public string TokenId { get; set; }
        public Error3 Error { get; set; }
        public Member Member { get; set; }

    }
    public class Member
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public int MemberId { get; set; }
        public int AgencyId { get; set; }
        public string LoginName { get; set; }
        public string LoginDetails { get; set; }
        public bool isPrimaryAgent { get; set; }
    }
    public class Error3
    {
        public int ErrorCode { get; set; }
        public string ErrorMessage { get; set; }
    }
}

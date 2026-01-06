using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.User
{
    public class SubmitFreeTrialPlanFormRequest
    {
        public string firstName { get; set; }
        public string lastName { get; set; }
        public string countryCode { get; set; }
        public string mobileNo { get; set; }
        public string emailId { get; set; }
        public string businessName { get; set; }
        public string website { get; set; }
        public string location { get; set; }
        public string industry { get; set; }
        public string employeeSize { get; set; }
    }

    public class SubmitFreeTrialPlanFormRequest2
    {
        public string firstName { get; set; }
        public string lastName { get; set; }
        public string countryCode { get; set; }
        public string mobileNo { get; set; }
        public string emailId { get; set; }
        public string dob { get; set; }
        public string gender { get; set; }
        public string password { get; set; }
        public string isTrial { get; set; }
    }

    public class UserRegisterRequest
    {
        public string username { get; set; }
        public string password { get; set; }
        public string firstName { get; set; }
        public string lastName { get; set; }
        public string dob { get; set; }
        public string gender { get; set; }
        public string country { get; set; }
        public string latitude { get; set; }
        public string longitude { get; set; }
        public string device { get; set; }
        public string callback { get; set; }
        public string productId { get; set; }
    }

    public class OAuthResponse
    {
        public string Status { get; set; }
        public string Message { get; set; }

        public OAuthResponse2 Data { get; set; }
    }

    public class OAuthResponse2
    {
        public string Id { get; set; }
        public string Message { get; set; }

        public string Extra { get; set; }
    }

    public class SubmitFreeTrialPlanFormRequest3
    {
        public string mobile { get; set; }
        public string otp { get; set; }
    }

    public class SSOVerificationRequest
    {
        public string username { get; set; }
        public string step { get; set; }
        public string otp { get; set; }
    }
}

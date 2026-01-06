using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.User
{
    public class UserLoginRequest
    {
        public string mobile { get; set; }
        public string password { get; set; }
        public string step { get; set; }
        public string otp { get; set; }
        public string latitude { get; set; }
        public string longitude { get; set; }
    }

    public class UserLoginV2Request
    {
        public string mobile { get; set; }
        public string password { get; set; }
        public string latitude { get; set; }
        public string longitude { get; set; }
    }

    public class ForgetPasswordStep1V1Request
    {
        public string mobile { get; set; }
    }

    public class ForgetPasswordStep2V1Request
    {
        public string mobile { get; set; }
        public string otp { get; set; }
    }

    public class ForgetPasswordStep3V1Request
    {
        public string mobile { get; set; }
        public string newPassword { get; set; }
        public string otp { get; set; }
        public string step { get; set; }
    }

    public class ForgetPasswordStep4V1Request
    {
        public string mobile { get; set; }
        public string newPassword { get; set; }
        public string step { get; set; }
        public string otp { get; set; }
    }

    public class ResetPasswordV1Request
    {
        public string mobile { get; set; }
        public string oldPassword { get; set; }
        public string newPassword { get; set; }
    }



}

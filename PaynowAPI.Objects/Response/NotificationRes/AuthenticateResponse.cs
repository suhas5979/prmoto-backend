using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.NotificationRes
{
    public class AuthenticateResponse
    {
        [Key]
        public string Id { get; set; }
    }
}

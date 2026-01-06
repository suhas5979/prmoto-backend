using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Model
{
    public class ApplicationUser : IdentityUser<long>
    {
        public string Name { get; set; }
        public string IP { get; set; }
        public long UserId { get;set; }

        public bool IsEnabled { get; set; }
    }
}

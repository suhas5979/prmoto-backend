using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.ViewModel
{
    public class RoleCreateModel
    {
        [Required]
        public string RoleName { get; set; }
    }
}

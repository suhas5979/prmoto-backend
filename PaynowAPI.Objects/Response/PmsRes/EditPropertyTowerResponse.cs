using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.PmsRes
{
    public class EditPropertyTowerResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public string result { get; set; }
    }

    public class EditPropertyTower
    {
        [Key]
        public string Result { get; set; }
        public string Message { get; set; }
    }

}
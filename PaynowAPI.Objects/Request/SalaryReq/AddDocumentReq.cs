using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Request.SalaryReq
{

    public class AddDocumentReq
    {
        [Key]

        public string empid { get; set; }
        public string firmid { get; set; }
        public string xcertificate { get; set; }
        public string xiicertificate { get; set; }
        public string degreecertificate { get; set; }
        public string aadharcard { get; set; }
        public string pancard { get; set; }
        public string aadharnumber { get; set; }
        public string pannumber { get; set; }
        public string uannumber { get; set; }



    }
}

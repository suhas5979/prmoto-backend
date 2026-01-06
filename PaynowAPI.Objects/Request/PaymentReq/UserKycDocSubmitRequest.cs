using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Request.PaymentReq
{
    public class UserKycDocSubmitRequest
    {
        /*
         _imgpancard VARCHAR(550),
        _imgaadharfront VARCHAR(550),
        _imgaadharback VARCHAR(550),
        _pdfgstdoc VARCHAR(550),
        _usrimage VARCHAR(500),
        _passportimage VARCHAR(500),
        _signimage VARCHAR(500),
        _selfi_with_doc VARCHAR(500),
        _selfi_with_employee VARCHAR(500)
         * */
        [Required]
        public string userid { get; set; }
        public string Pancard { get; set; }
        public string aadharFront { get; set; }
        public string aadharBack { get; set; }
        public string gstdoc { get; set; }
        public string userImage { get; set; }
        public string passportImage { get; set; }
        public string signature { get; set; }
        public string selfiWithDoc { get; set; }
        public string selfiWithEmployee { get; set; }
    }
}

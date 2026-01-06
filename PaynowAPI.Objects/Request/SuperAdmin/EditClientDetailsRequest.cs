using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Request.SuperAdmin
{
    public class EditClientDetailsRequest
    {
        // _userid VARCHAR(100) , _clientId VARCHAR(200),_firstName VARCHAR(200),_lastName VARCHAR(200) ,
        // //_email VARCHAR(200) , _mobile VARCHAR(200),_billingName VARCHAR(200),_expiredOn VARCHAR(200), _allowedIp VARCHAR(200)
        [Required]
        public string userid { get; set; }
        [Required]
        public string clientId { get; set; }
        [Required]
        public string firstName { get; set; }
        [Required]
        public string lastName { get; set; }
        [Required]
        public string emailId { get; set; }
        [Required]
        public string mobileNumber { get; set; }
        [Required]
        public string billingName { get; set; }
        [Required]
        public string expiredOn { get; set; }
        [Required]
        public string allowedIp { get; set; }
    }
}

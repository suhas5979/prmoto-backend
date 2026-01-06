using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.Whatsapp
{
    public class AddCampaignContactRequest
    {
        // _userid VARCHAR(20) , _contact_number VARCHAR(2000), _contact_email VARCHAR(20) ,
        // _contact_name VARCHAR(20) ,  _gender VARCHAR(2000), _tags VARCHAR(2000)

        public string userid { get; set; }
        public string contactNumber { get; set; }
        public string contactEmail { get; set; }
        public string contactName { get; set; }
        public string gender { get; set; }
        public  List<string> tags  { get; set; }
    }
}

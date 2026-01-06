using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.User
{
    public class SupportChatResponse
    {
    }

    public class GetSupportChatSPResponse
    {

        //  id  mobile      message             type      datetime  

        [Key]
        public string id { get; set; }
        public string mobile { get; set; }
        public string message { get; set; }
        public string type { get; set; }
        public string datetime { get; set; }
    }

    public class GetAppVersionSPResponse
    {

        //  id      result   versionlatest  oldversion  msgprint 

        [Key]
        public string id { get; set; }
        public string result { get; set; }
        public string versionlatest { get; set; }
        public string oldversion { get; set; }
        public string msgprint { get; set; }
    }
}

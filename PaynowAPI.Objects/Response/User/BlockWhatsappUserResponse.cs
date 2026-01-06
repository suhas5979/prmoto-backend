using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.User
{
    public class BlockWhatsappUserSPResponse
    {
        [Key]
        public string Id { get; set; }
        public string Message { get; set; }
        public string Extra { get; set; }
    }

    public class GetBlockWhatsappUserSPResponse
    {
        [Key]
        public string id { get; set; }
        public string mobile { get; set; }
        public string name { get; set; }
        public string status { get; set; }
        public string created_on { get; set; }
    }
}

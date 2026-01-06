using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.Whatsapp
{
    public class GetUserUploadedSPMediaResponse
    {
        // id  fk_user_id  media_url  media_id   meta_id  created_on           status 
        [Key]
        public string id { get; set; }
        public string fk_user_id { get; set; }
        public string media_url { get; set; }
        public string media_id { get; set; }
        public string meta_id { get; set; }
        public string created_on { get; set; }
        public string status { get; set; }
    }
}

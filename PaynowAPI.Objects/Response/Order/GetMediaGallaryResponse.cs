using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.Order
{
    public class GetMediaGallaryResponse
    {
    }

    public class GetMediaGallarySPResponse
    {
        [Key]
        public string galleryId { get; set; }
        public string fileName { get; set; }
        public string fileUrl { get; set; }
        public string fileType { get; set; }

    }
}

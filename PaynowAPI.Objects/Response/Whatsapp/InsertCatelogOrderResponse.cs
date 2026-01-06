using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.Whatsapp
{
    class InsertCatelogOrderResponse
    {
    }

    public class InsertCatelogOrderSPResponse
    {
        public string Id { get; set; }
        [Key]
        public string Message { get; set; }


        public string Extra { get; set; }
    }
}

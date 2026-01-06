using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.ViewModel
{
    public  class Response
    {
        public int Status { get; set; }
        public string Message { get; set; }

        public object Data { get; set; }
    }
}

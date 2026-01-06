using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.SightSeenReq
{
  public  class SightSeenGetRequest
    {
        public int ResultIndex { get; set; }
        public string EndUserIp { get; set; }
        public string TraceId { get; set; }
        public string TokenId { get; set; }
    }
}

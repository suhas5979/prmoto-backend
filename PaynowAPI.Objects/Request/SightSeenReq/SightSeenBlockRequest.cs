using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.SightSeenReq
{
  // public class SightSeenBlockRequest
   // {
        public class AgeBand
        {
            public int AgeBandIndex { get; set; }
            public string BandDescription { get; set; }
            public int BandQuantity { get; set; }
            public bool IsAgeRequired { get; set; }
            public int MaximumCount { get; set; }
            public int MinimumCount { get; set; }
        }

        public class SightSeenBlockRequest
        {
            public List<AgeBand> AgeBands { get; set; }
            public int TourIndex { get; set; }
            public int ResultIndex { get; set; }
            public string EndUserIp { get; set; }
            public string TraceId { get; set; }
            public string TokenId { get; set; }
        }
    }



using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.Order
{
    public class SettlementConfigurationRequest
    {
    }

    public class UpdateSettlementConfigurationRequest
    {
        // _userid VARCHAR(20) , _adminId VARCHAR(200) , _settlementCycle VARCHAR(200) , _settlementDay VARCHAR(200)
        public string userid { get; set; }
        public string adminId { get; set; }
        public string settlementCycle { get; set; }
        public string settlementDay { get; set; }
    }


}

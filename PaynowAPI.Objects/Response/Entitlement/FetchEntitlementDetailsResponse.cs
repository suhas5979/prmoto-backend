using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;

namespace PaynowAPI.Objects.Response.Entitlement
{
    public class FetchEntitlementDetailsResponse
    {
    }

    public class FetchEntitlementDetailsServicesResponse
    {
        [Key]
        public string id { get; set; }
        public string service_id { get; set; }
        public string service_code { get; set; }
        public string service_name { get; set; }
        public string service_desc { get; set; }
        public string service_icon { get; set; }
        public string url { get; set; }
        public string service_active_icon { get; set; }
        public string service_inactive_icon { get; set; }
        public string service_selected_icon { get; set; }
        public string service_url { get; set; }
    }

    public class FetchEntitlementDetailsModulesResponse
    {
        [Key]
        public string id { get; set; }
        public string module_id { get; set; }
        public string module_name { get; set; }
        public string module_desc { get; set; }
        public string module_active_icon { get; set; }
        public string module_inactive_icon { get; set; }
        public string module_selected_icon { get; set; }
        public string module_url { get; set; }
        public List<FetchEntitlementDetailsServicesResponse> services { get; set; }
    }

    public class FetchEntitlementDetailsSPResponse
    {
        // id  module_id  module_name  module_desc    service_id  service_code  service_name
        // service_desc                      service_icon  url
        [Key]
        public string id { get; set; }
        public string module_id { get; set; }
        public string module_name { get; set; }
        public string module_desc { get; set; }
        public string service_id { get; set; }
        public string service_code { get; set; }
        public string service_name { get; set; }
        public string service_desc { get; set; }
        public string service_icon { get; set; }
        public string url { get; set; }
    }

    public class FetchEntitlementDetailsV2SPResponse
    {
        [Key]
        public string id { get; set; }
        public string module_name { get; set; }
        public string module_desc { get; set; }
        public string module_active_icon { get; set; }
        public string module_inactive_icon { get; set; }
        public string module_selected_icon { get; set; }
        public string module_url { get; set; }
        public string service_code { get; set; }
        public string service_name { get; set; }
        public string service_desc { get; set; }
        public string service_active_icon { get; set; }
        public string service_inactive_icon { get; set; }
        public string service_selected_icon { get; set; }
        public string service_url { get; set; }

        public List<FetchEntitlementDetailsModulesResponse> toEntitleMentResponse(List<FetchEntitlementDetailsV2SPResponse> list)
        {
            var groupedList = list.GroupBy(m => m.module_name)
                   .Select(g => new FetchEntitlementDetailsModulesResponse
                   {
                       id = g.First().id,
                       module_desc = g.First().module_desc,
                       module_id = g.First().id,
                       module_name = g.First().module_name,
                       module_active_icon = g.First().module_active_icon,
                       module_inactive_icon = g.First().module_inactive_icon,
                       module_selected_icon = g.First().module_selected_icon,
                       module_url = g.First().module_url,
                       services = g.Select(m => new FetchEntitlementDetailsServicesResponse
                       {
                           id = m.id,
                           service_code = m.service_code,
                           service_desc = m.service_desc,
                           service_icon = m.service_active_icon,
                           service_id = m.id,
                           service_name = m.service_name,
                           url = m.service_url,
                           service_active_icon = m.service_active_icon,
                           service_inactive_icon = m.service_inactive_icon,
                           service_selected_icon = m.service_selected_icon,
                           service_url = m.service_url
                       }).ToList()
                   }).ToList();

            return groupedList;
        }
    }

    public class FetchEntitlementDetailsSPV1Response
    {
        // id  module_id  module_name  module_desc    service_id  service_code  service_name
        // service_desc                      service_icon  url
        [Key]
        public string id { get; set; }
        public string module_name { get; set; }
        public string module_desc { get; set; }
    }

    public class FetchEntitlementDetailsSPV2Response
    {
        // id  module_id  module_name  module_desc    service_id  service_code  service_name
        // service_desc                      service_icon  url
        [Key]
        public string id { get; set; }
        public string service_code { get; set; }
        public string service_name { get; set; }
        public string service_desc { get; set; }
        public string service_icon { get; set; }
        public string url { get; set; }
    }

    public class FetchEntitlementDetailsSPV3Response
    {
        // id  module_id  module_name  module_desc    service_id  service_code  service_name
        // service_desc                      service_icon  url
        [Key]
        public string id { get; set; }
        public string service_code { get; set; }
        public string service_name { get; set; }
        public string service_desc { get; set; }
        public string service_icon { get; set; }
        public string url { get; set; }
    }

    public class FetchEntitlementDetailsGetAllModulesSPResponse
    {
        //  id  module_name  module_desc  module_active_icon  module_inactive_icon  module_url
        [Key]
        public string id { get; set; }
        public string module_name { get; set; }
        public string module_desc { get; set; }
        public string module_active_icon { get; set; }
        public string module_inactive_icon { get; set; }
        public string module_selected_icon { get; set; }
        public string module_url { get; set; }
    }

    public class FetchEntitlementDetailsGetAllServicesSPResponse
    {
        //  id  service_code  service_name     service_desc  service_active_icon  service_inactive_icon  service_selected_icon  service_url
        [Key]
        public string id { get; set; }
        public string service_code { get; set; }
        public string service_name { get; set; }
        public string service_desc { get; set; }
        public string service_active_icon { get; set; }
        public string service_inactive_icon { get; set; }
        public string service_selected_icon { get; set; }
        public string service_url { get; set; }
    }

    public class FetchEntitlementDetailsGetAllModulesResponse
    {
        //  id  module_name  module_desc  module_active_icon  module_inactive_icon  module_url
        [Key]
        public string id { get; set; }
        public string module_name { get; set; }
        public string module_desc { get; set; }
        public string module_active_icon { get; set; }
        public string module_inactive_icon { get; set; }
        public string module_selected_icon { get; set; }
        public string module_url { get; set; }
        public string status { get; set; }
    }

    public class FetchEntitlementDetailsGetAllModulesResponseNew
    {
        //  id  module_name  module_desc  module_active_icon  module_inactive_icon  module_url
        [Key]
        public string id { get; set; }
        public string module_name { get; set; }
        public string module_desc { get; set; }
        public string module_active_icon { get; set; }
        public string module_inactive_icon { get; set; }
        public string module_selected_icon { get; set; }
        public string module_url { get; set; }
        public string status { get; set; }
        public List<FetchEntitlementDetailsGetAllServicesResponse> services { get; set; }
    }

    public class FetchEntitlementDetailsGetAllServicesResponse
    {
        //  id  service_code  service_name     service_desc  service_active_icon  service_inactive_icon  service_selected_icon  service_url
        [Key]
        public string id { get; set; }
        public string service_code { get; set; }
        public string service_name { get; set; }
        public string service_desc { get; set; }
        public string service_active_icon { get; set; }
        public string service_inactive_icon { get; set; }
        public string service_selected_icon { get; set; }
        public string service_url { get; set; }
        public string status { get; set; }
    }
}

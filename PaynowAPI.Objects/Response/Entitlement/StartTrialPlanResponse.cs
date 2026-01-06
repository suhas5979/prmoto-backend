using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;

namespace PaynowAPI.Objects.Response.Entitlement
{
    public class StartTrialPlanResponse
    {
        [Key]
        public string Id { get; set; }
        public string Message { get; set; }
        public string Extra { get; set; }
    }

    public class StartTrialPlanSPResponse
    {
        [Key]
        public string Id { get; set; }
        public string Message { get; set; }
        public string Extra { get; set; }
    }

    public class GetPosAccessSPResponse
    {
        // accessId  moduleName  serviceName  serviceCode  status
        [Key]
        public string accessId { get; set; }
        public string moduleName { get; set; }
        public string serviceName { get; set; }
        public string serviceCode { get; set; }
        public string status { get; set; }

        public List<GetPosAccessResponse> toAccessResponse(List<GetPosAccessSPResponse> catalogItemList)
        {
            var groupedList = catalogItemList.GroupBy(m => m.moduleName)
                    .Select(g => new GetPosAccessResponse
                    {
                        moduleId = g.First().accessId,
                        moduleName = g.First().moduleName,
                        services = g.Select(m => new GetPosAccessResponseItem
                        {
                            accessId = m.accessId,
                            serviceCode = m.serviceCode,
                            serviceName = m.serviceName,
                            status = m.status
                        }).ToList()
                    }).ToList();

            return groupedList;
        }
    }

    public class GetPosAccessResponse
    {
        // accessId  moduleName  serviceName  serviceCode  status
        [Key]
        public string moduleId { get; set; }
        public string moduleName { get; set; }
        public List<GetPosAccessResponseItem> services { get; set; }
    }

    public class GetPosAccessResponseItem
    {
        // accessId  moduleName  serviceName  serviceCode  status
        [Key]
        public string accessId { get; set; }
        public string serviceName { get; set; }
        public string serviceCode { get; set; }
        public string status { get; set; }
    }
}

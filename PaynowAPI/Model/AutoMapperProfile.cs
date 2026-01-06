using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PaynowAPI.Model
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            //CreateMap<CreateAgentRequest, AgentDbModel>().ForMember(src => src.Id, opt => opt.Ignore())
            //    .ForMember(src => src.CreatedOn, opt => opt.Ignore())
            //    .ForMember(src => src.UpdatedOn, opt => opt.Ignore());

            //CreateMap<UpdateAgentRequest, AgentDbModel>().ForMember(src => src.Id, opt => opt.Ignore())
            //    .ForMember(src => src.CreatedOn, opt => opt.Ignore())
            //    .ForMember(src => src.UpdatedOn, opt => opt.Ignore());
        }
    }
}

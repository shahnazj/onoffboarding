using AutoMapper;
using OnOffboardingApi.Shared.DTOs.Requests;
using OnOffboardingApi.Shared.DTOs.Responses;
using OnOffboardingApi.Core.Domain.Entities;

namespace OnOffboardingApi.API.Mappings;

// maps between CaseResource entity and the DTOs
public class CaseResourceMappingProfile : Profile
{
    public CaseResourceMappingProfile()
    {
        // from CreateCaseResourceRequest to CaseResource entity
        CreateMap<CreateCaseResourceRequest, CaseResource>();

        // from UpdateCaseResourceRequest to CaseResource entity
        CreateMap<UpdateCaseResourceRequest, CaseResource>();

        // from CaseResource entity to CaseResourceResponse
        // we also map the resource name from the navigation property
        CreateMap<CaseResource, CaseResourceResponse>()
            .ForMember(dest => dest.ResourceName, opt => opt.MapFrom(src =>
                src.Resource != null ? src.Resource.Name : ""));
    }
}

using AutoMapper;
using OnOffboardingApi.Shared.DTOs.Requests;
using OnOffboardingApi.Shared.DTOs.Responses;
using OnOffboardingApi.Core.Domain.Entities;

namespace OnOffboardingApi.API.Mappings;

// maps between Resource entity and the DTOs
public class ResourceMappingProfile : Profile
{
    public ResourceMappingProfile()
    {
        // from CreateResourceRequest to Resource entity
        CreateMap<CreateResourceRequest, Resource>();

        // from UpdateResourceRequest to Resource entity
        CreateMap<UpdateResourceRequest, Resource>();

        // from Resource entity to ResourceResponse
        CreateMap<Resource, ResourceResponse>();
    }
}

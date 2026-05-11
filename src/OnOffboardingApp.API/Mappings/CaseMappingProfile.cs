using AutoMapper;
using OnOffboardingApi.Shared.DTOs.Requests;
using OnOffboardingApi.Shared.DTOs.Responses;
using OnOffboardingApi.Core.Domain.Entities;

namespace OnOffboardingApi.API.Mappings;

// maps between Case entity and the DTOs so we don't have to copy properties by hand
public class CaseMappingProfile : Profile
{
    public CaseMappingProfile()
    {
        // from CreateCaseRequest to Case entity
        CreateMap<CreateCaseRequest, Case>();

        // from UpdateCaseRequest to Case entity
        CreateMap<UpdateCaseRequest, Case>()
            .ForMember(d => d.Id, o => o.Ignore())
            .ForMember(d => d.EmployeeId, o => o.Ignore())
            .ForMember(d => d.CreatedByManagerId, o => o.Ignore())
            .ForMember(d => d.CreatedAt, o => o.Ignore())
            .ForMember(d => d.TotalResourcesCount, o => o.Ignore())
            .ForMember(d => d.CompletedResourcesCount, o => o.Ignore())
            .ForMember(d => d.CompletedAt, o => o.Ignore());

        // from Case entity to CaseResponse (what we return to the client)
        CreateMap<Case, CaseResponse>()
            .ForMember(d => d.AssignedCaseAdminName, o => o.MapFrom(s => s.AssignedCaseAdmin != null
                ? $"{s.AssignedCaseAdmin.FirstName} {s.AssignedCaseAdmin.LastName}".Trim()
                : null));
    }
}

using AutoMapper;
using OnOffboardingApi.Shared.DTOs.Requests;
using OnOffboardingApi.Shared.DTOs.Responses;
using OnOffboardingApi.Core.Domain.Entities;

namespace OnOffboardingApi.API.Mappings;

// maps between User entity and the DTOs
public class UserMappingProfile : Profile
{
    public UserMappingProfile()
    {
        CreateMap<CreateUserRequest, User>();

        // from User entity to UserResponse
        CreateMap<User, UserResponse>();
    }
}

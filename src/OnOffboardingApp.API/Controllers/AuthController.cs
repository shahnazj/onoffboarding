using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnOffboardingApi.Core.Interfaces.Services;
using OnOffboardingApi.Shared.DTOs.Responses;

namespace OnOffboardingApi.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IUserService _userService;
    private readonly IMapper _mapper;

    public AuthController(IUserService userService, IMapper mapper)
    {
        _userService = userService;
        _mapper = mapper;
    }

    /// <summary>Current user profile from SQL, keyed by Entra <c>oid</c> in the access token.</summary>
    [HttpGet("me")]
    [Authorize]
    public async Task<ActionResult<UserResponse>> GetCurrentUser(CancellationToken cancellationToken)
    {
        var oid = User.FindFirst("oid")?.Value
            ?? User.FindFirst("http://schemas.microsoft.com/identity/claims/objectidentifier")?.Value;
        if (string.IsNullOrWhiteSpace(oid))
            return Unauthorized(new { message = "No Entra object id (oid) in token." });

        var user = await _userService.GetByEntraObjectIdAsync(oid, cancellationToken);
        if (user == null)
            return NotFound(new { message = "User not provisioned yet. Use the app so the account is created from Entra." });

        return Ok(_mapper.Map<UserResponse>(user));
    }
}

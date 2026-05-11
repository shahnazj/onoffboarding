using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnOffboardingApi.Shared.DTOs.Requests;
using OnOffboardingApi.Shared.DTOs.Responses;
using OnOffboardingApi.Core.Domain.Entities;
using OnOffboardingApi.Core.Interfaces.Services;

namespace OnOffboardingApi.API.Controllers;

// handles all the HTTP requests for IT resources
[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = "AnyRole")]
public class ResourcesController : ControllerBase
{
    private readonly IResourceService _resourceService;
    private readonly IUserService _userService;
    private readonly IMapper _mapper;

    public ResourcesController(IResourceService resourceService, IUserService userService, IMapper mapper)
    {
        _resourceService = resourceService;
        _userService = userService;
        _mapper = mapper;
    }

    // GET api/resources
    // returns all resources
    [HttpGet]
    public async Task<ActionResult<List<ResourceResponse>>> GetAll(CancellationToken cancellationToken)
    {
        var resources = await _resourceService.GetAllResourcesAsync(cancellationToken);
        var response = _mapper.Map<List<ResourceResponse>>(resources);
        return Ok(response);
    }

    // GET api/resources/my
    // returns resources that current user still has active access to
    [HttpGet("my")]
    public async Task<ActionResult<List<ResourceResponse>>> GetMyResources(CancellationToken cancellationToken)
    {
        var oid = User.FindFirst("oid")?.Value
            ?? User.FindFirst("http://schemas.microsoft.com/identity/claims/objectidentifier")?.Value;
        if (string.IsNullOrWhiteSpace(oid))
            return Unauthorized();

        var me = await _userService.GetByEntraObjectIdAsync(oid, cancellationToken);
        if (me == null)
            return Unauthorized();

        var activeIds = await _userService.GetActiveResourceIdsForUserAsync(me.Id, cancellationToken);
        var idSet = activeIds.ToHashSet();
        var resources = await _resourceService.GetAllResourcesAsync(cancellationToken);
        var mine = resources
            .Where(r => idSet.Contains(r.Id))
            .OrderBy(r => r.DisplayOrder)
            .ThenBy(r => r.Name, StringComparer.OrdinalIgnoreCase)
            .ToList();

        return Ok(_mapper.Map<List<ResourceResponse>>(mine));
    }

    // GET api/resources/5
    // returns a single resource by id
    [HttpGet("{id}")]
    public async Task<ActionResult<ResourceResponse>> GetById(int id, CancellationToken cancellationToken)
    {
        var resource = await _resourceService.GetByIdAsync(id, cancellationToken);

        if (resource == null)
        {
            return NotFound();
        }

        var response = _mapper.Map<ResourceResponse>(resource);
        return Ok(response);
    }

    // GET api/resources/my/5
    // returns a single resource only if current user has active access to it
    [HttpGet("my/{id}")]
    public async Task<ActionResult<ResourceResponse>> GetMyResourceById(int id, CancellationToken cancellationToken)
    {
        var oid = User.FindFirst("oid")?.Value
            ?? User.FindFirst("http://schemas.microsoft.com/identity/claims/objectidentifier")?.Value;
        if (string.IsNullOrWhiteSpace(oid))
            return Unauthorized();

        var me = await _userService.GetByEntraObjectIdAsync(oid, cancellationToken);
        if (me == null)
            return Unauthorized();

        var activeIds = await _userService.GetActiveResourceIdsForUserAsync(me.Id, cancellationToken);
        if (!activeIds.Contains(id))
            return Forbid();

        var resource = await _resourceService.GetByIdAsync(id, cancellationToken);
        if (resource == null)
            return NotFound();

        return Ok(_mapper.Map<ResourceResponse>(resource));
    }

    // POST api/resources
    // creates a new resource
    [HttpPost]
    [Authorize(Policy = "AdminOnly")]
    public async Task<ActionResult<ResourceResponse>> Create(
        [FromBody] CreateResourceRequest request,
        CancellationToken cancellationToken)
    {
        var resource = _mapper.Map<Resource>(request);
        var created = await _resourceService.CreateResourceAsync(resource, cancellationToken);
        var response = _mapper.Map<ResourceResponse>(created);

        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }

    // PUT api/resources/5
    // updates an existing resource
    [HttpPut("{id}")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<ActionResult> Update(
        int id,
        [FromBody] UpdateResourceRequest request,
        CancellationToken cancellationToken)
    {
        var resource = _mapper.Map<Resource>(request);
        resource.Id = id;

        await _resourceService.UpdateResourceAsync(resource, cancellationToken);

        return NoContent();
    }

    // DELETE api/resources/5
    // deletes a resource
    [HttpDelete("{id}")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<ActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await _resourceService.DeleteResourceAsync(id, cancellationToken);
        return NoContent();
    }
}

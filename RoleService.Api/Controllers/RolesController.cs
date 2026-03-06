using MediatR;
using Microsoft.AspNetCore.Mvc;
using RoleService.Api.Handlers.Roles.Commands;
using RoleService.Api.Handlers.Roles.Queries;

namespace RoleService.Api.Controllers;

[ApiController]
[Route("api/roles")]
public class RolesController : ControllerBase
{
    private readonly IMediator _mediator;

    public RolesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("assign")]
    public async Task<IActionResult> Assign([FromBody] AssignRole.AssignRoleRequest request)
    {
        var result = await _mediator.Send(request);
        return Ok(result);
    }

    [HttpGet("check")]
    public async Task<IActionResult> Check([FromQuery] CheckRole.CheckRoleRequest request)
    {
        var result = await _mediator.Send(request);
        return Ok(result);
    }
}
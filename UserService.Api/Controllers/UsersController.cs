using MediatR;
using Microsoft.AspNetCore.Mvc;
using UserService.Api.Handlers.Users.Commands;
using UserService.Api.Handlers.Users.Queries;

namespace UserService.Api.Controllers;

[ApiController]
[Route("api/users")]
public class UsersController : ControllerBase
{
    private readonly IMediator _mediator;

    public UsersController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateUser.CreateUserRequest request)
    {
        var created = await _mediator.Send(request);

        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _mediator.Send(new GetUserById.GetUserByIdRequest
        {
            Id = id
        });

        if (result == null)
            return NotFound();

        return Ok(result);
    }

    [HttpGet]
    public async Task<IActionResult> List()
    {
        var result = await _mediator.Send(new GetUsers.GetUsersRequest());
        return Ok(result);
    }
}
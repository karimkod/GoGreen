using System.Text.Json.Serialization;
using GoGreen.Users.Core.UseCases;
using Microsoft.AspNetCore.Mvc;
using MediatR;

namespace GoGreen.Users.API;

[ApiController]
[Route("api/v1/users")]
public class UsersController : ControllerBase
{
    private ISender _sender;

    public UsersController(ISender sender)
    {
        _sender = sender;
    }

    [HttpPost]
    public async Task<IActionResult> CreateUser([FromBody] CreateUser command)
    {
        var userId = await _sender.Send(command);
        return Created("api/v1/users", new {userId});
    }
}
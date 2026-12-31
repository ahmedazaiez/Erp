using Erp.Users.Application.Dtos;
using Erp.Users.Application.Enums;
using Erp.Users.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Erp.Users.Api.Controllers;

[ApiController]
[Route("api/users")]
[Authorize(Roles = "admin")]
public sealed class UsersController(IUserService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<UserDto>>> List(CancellationToken ct) =>
        await service.ListAsync(ct);

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<UserDto>> Get(Guid id, CancellationToken ct) =>
        await service.GetAsync(id, ct) is { } user ? Ok(user) : NotFound();

    [HttpPost]
    public async Task<IActionResult> Create(UserInput input, CancellationToken ct)
    {
        var (user, error, outcome) = await service.CreateAsync(input, ct);
        return outcome switch
        {
            UserCreateOutcome.Created => Created($"/api/users/{user!.Id}", user),
            UserCreateOutcome.Duplicate => Conflict(new { error }),
            _ => BadRequest(new { error })
        };
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, UserUpdateInput input, CancellationToken ct)
    {
        var (user, error, outcome) = await service.UpdateAsync(id, input, ct);
        return outcome switch
        {
            UserUpdateOutcome.Updated => Ok(user),
            UserUpdateOutcome.NotFound => NotFound(),
            UserUpdateOutcome.Duplicate => Conflict(new { error }),
            _ => BadRequest(new { error })
        };
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct) =>
        await service.DeleteAsync(id, ct) ? NoContent() : NotFound();

    [HttpPut("{id:guid}/disable")]
    public async Task<IActionResult> Disable(Guid id, CancellationToken ct) =>
        await service.DisableAsync(id, ct) ? NoContent() : NotFound();
}
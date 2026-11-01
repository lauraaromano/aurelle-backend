using Aurelle.Model.DTOs.Users;
using Aurelle.Service.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aurelle.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;

    public UsersController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpPost("login")]
    public async Task<ActionResult<LoginResponse>> Login(
        [FromBody] LoginRequest request,
        CancellationToken cancellationToken
    )
    {
        var loginResponse = await _userService.LoginAsync(
            request,
            cancellationToken
        );

        if (loginResponse is null)
        {
            return Unauthorized(new
            {
                message = "E-mail ou senha inválidos.",
            });
        }

        return Ok(loginResponse);
    }

    [Authorize]
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<UserResponse>>> GetAll(
        CancellationToken cancellationToken
    )
    {
        var users = await _userService.GetAllAsync(
            cancellationToken
        );

        return Ok(users);
    }

    [Authorize]
    [HttpGet("{userId:int}")]
    public async Task<ActionResult<UserResponse>> GetById(
        int userId,
        CancellationToken cancellationToken
    )
    {
        var user = await _userService.GetByIdAsync(
            userId,
            cancellationToken
        );

        if (user is null)
        {
            return NotFound(new
            {
                message = "Usuário não encontrado.",
            });
        }

        return Ok(user);
    }

    [HttpPost]
    public async Task<ActionResult<UserResponse>> Create(
        [FromBody] CreateUserRequest request,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var user = await _userService.CreateAsync(
                request,
                cancellationToken
            );

            return CreatedAtAction(
                nameof(GetById),
                new { userId = user.UserId },
                user
            );
        }
        catch (InvalidOperationException exception)
        {
            return Conflict(new
            {
                message = exception.Message,
            });
        }
    }

    [Authorize]
    [HttpPut("{userId:int}")]
    public async Task<ActionResult<UserResponse>> Update(
        int userId,
        [FromBody] UpdateUserRequest request,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var user = await _userService.UpdateAsync(
                userId,
                request,
                cancellationToken
            );

            if (user is null)
            {
                return NotFound(new
                {
                    message = "Usuário não encontrado.",
                });
            }

            return Ok(user);
        }
        catch (InvalidOperationException exception)
        {
            return Conflict(new
            {
                message = exception.Message,
            });
        }
    }

    [Authorize]
    [HttpDelete("{userId:int}")]
    public async Task<IActionResult> Delete(
        int userId,
        CancellationToken cancellationToken
    )
    {
        var deleted = await _userService.DeleteAsync(
            userId,
            cancellationToken
        );

        if (!deleted)
        {
            return NotFound(new
            {
                message = "Usuário não encontrado.",
            });
        }

        return NoContent();
    }
}

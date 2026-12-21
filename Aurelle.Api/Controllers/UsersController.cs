using System.Security.Claims;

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

    // Público: qualquer pessoa pode fazer login.
    [AllowAnonymous]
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

    // Somente administradores podem listar todos os usuários.
    [Authorize(Roles = "Admin")]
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

    // Admin pode consultar qualquer usuário.
    // Client só pode consultar o próprio perfil.
    [Authorize]
    [HttpGet("{userId:int}")]
    public async Task<ActionResult<UserResponse>> GetById(
        int userId,
        CancellationToken cancellationToken
    )
    {
        if (!IsAdmin() && !IsCurrentUser(userId))
        {
            return Forbid();
        }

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

    // Público: todo novo cadastro começa como Client.
    [AllowAnonymous]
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

    // Admin pode editar qualquer usuário.
    // Client só pode editar o próprio perfil.
    [Authorize]
    [HttpPut("{userId:int}")]
    public async Task<ActionResult<UserResponse>> Update(
        int userId,
        [FromBody] UpdateUserRequest request,
        CancellationToken cancellationToken
    )
    {
        if (!IsAdmin() && !IsCurrentUser(userId))
        {
            return Forbid();
        }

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
            return BadRequest(new
            {
                message = exception.Message,
            });
        }
    }

    // Somente administradores podem excluir usuários.
    [Authorize(Roles = "Admin")]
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

    private bool IsAdmin()
    {
        return User.IsInRole("Admin");
    }

    private bool IsCurrentUser(int userId)
    {
        var currentUserIdValue = User.FindFirstValue(
            ClaimTypes.NameIdentifier
        );

        return int.TryParse(
            currentUserIdValue,
            out var currentUserId
        )
        && currentUserId == userId;
    }
}
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MonogateApp.Api.Services;
using MonogateApp.Shared.Dtos;

namespace MonogateApp.Api.Controllers;

[ApiController]
[Route("api/users")]
public class AppUserController(IAppUserService service) : ControllerBase
{
    private readonly IAppUserService _service = service;

    [AllowAnonymous]
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequestDto request, CancellationToken cancellationToken)
    {
        RegisterResult result = await _service.RegisterAsync(request, cancellationToken);

        return result.Status switch
        {
            RegisterStatus.Success => Ok(result.Response),
            RegisterStatus.UsernameTaken => Conflict(result.ErrorMessage),
            _ => BadRequest(result.ErrorMessage)
        };
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequestDto request, CancellationToken cancellationToken)
    {
        LoginResult result = await _service.LoginAsync(request, cancellationToken);

        return result.IsSuccess
            ? Ok(result.Response)
            : Unauthorized("Wrong username or password.");
    }
}
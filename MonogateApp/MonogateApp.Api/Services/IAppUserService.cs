using MonogateApp.Shared.Dtos;

namespace MonogateApp.Api.Services;

public interface IAppUserService
{
    Task<RegisterResult> RegisterAsync(RegisterRequestDto request, CancellationToken cancellationToken = default);
    Task<LoginResult> LoginAsync(LoginRequestDto request, CancellationToken cancellationToken = default);
}
using MonogateApp.Shared.Dtos;

namespace MonogateApp.Api.Services;

public class LoginResult
{
    public bool IsSuccess { get; private init; }
    public LoginResponseDto? Response { get; private init; }

    public static LoginResult Success(LoginResponseDto response) =>
        new() { IsSuccess = true, Response = response };

    public static LoginResult Failed() =>
        new() { IsSuccess = false };
}
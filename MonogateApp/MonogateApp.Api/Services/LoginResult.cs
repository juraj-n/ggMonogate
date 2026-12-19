using MonogateApp.Shared.Dtos;

namespace MonogateApp.Api.Services;

public class LoginResult
{
    public bool IsSuccess { get; private init; }
    public UserDto? User { get; private init; }

    public static LoginResult Success(UserDto user) =>
        new() { IsSuccess = true, User = user };

    public static LoginResult Failed() =>
        new() { IsSuccess = false };
}
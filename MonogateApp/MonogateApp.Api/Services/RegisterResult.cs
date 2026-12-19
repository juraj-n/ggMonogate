using MonogateApp.Shared.Dtos;

namespace MonogateApp.Api.Services;

public enum RegisterStatus
{
    Success,
    ValidationFailed,
    UsernameTaken
}

public class RegisterResult
{
    public RegisterStatus Status { get; private init; }
    public string? ErrorMessage { get; private init; }
    public LoginResponseDto? Response { get; private init; }

    public static RegisterResult Success(LoginResponseDto response) =>
        new() { Status = RegisterStatus.Success, Response = response };

    public static RegisterResult Invalid(string message) =>
        new() { Status = RegisterStatus.ValidationFailed, ErrorMessage = message };

    public static RegisterResult Taken(string message) =>
        new() { Status = RegisterStatus.UsernameTaken, ErrorMessage = message };
}
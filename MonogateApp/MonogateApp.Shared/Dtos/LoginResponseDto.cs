namespace MonogateApp.Shared.Dtos;

public class LoginResponseDto
{
    public required UserDto User { get; init; }
    public required string Token { get; init; }
}
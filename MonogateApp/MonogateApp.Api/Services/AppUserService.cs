using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MonogateApp.Api.Data.Entities;
using MonogateApp.Api.Repositories;
using MonogateApp.Shared.Dtos;
using MonogateApp.Shared.Validation;
using Npgsql;

namespace MonogateApp.Api.Services;

public class AppUserService(IAppUserRepository repository, IJwtTokenService tokenService) : IAppUserService
{
    private const string UsernameLengthMessage = "Username must have 3 to 50 characters.";
    private const string PasswordLengthMessage = "Password must have 8 to 100 characters.";
    private const string PasswordMismatchMessage = "Passwords do not match.";
    private const string UsernameTakenMessage = "This username is already taken.";

    private readonly IAppUserRepository _repository = repository;
    private readonly IJwtTokenService _tokenService = tokenService;
    private readonly PasswordHasher<AppUser> _hasher = new();

    public async Task<RegisterResult> RegisterAsync(RegisterRequestDto request, CancellationToken cancellationToken = default)
    {
        string username = (request.Username ?? string.Empty).Trim();

        string? error = Validate(username, request);
        if (error is not null)
        {
            return RegisterResult.Invalid(error);
        }

        if (await _repository.UsernameExistsAsync(username, cancellationToken))
        {
            return RegisterResult.Taken(UsernameTakenMessage);
        }

        AppUser user = new() { Username = username };
        user.Password = _hasher.HashPassword(user, request.Password);

        try
        {
            await _repository.AddAsync(user, cancellationToken);
        }
        catch (DbUpdateException ex) when (IsUniqueViolation(ex))
        {
            return RegisterResult.Taken(UsernameTakenMessage);
        }

        return RegisterResult.Success(CreateResponse(user));
    }

    public async Task<LoginResult> LoginAsync(LoginRequestDto request, CancellationToken cancellationToken = default)
    {
        string username = (request.Username ?? string.Empty).Trim();

        AppUser? user = await _repository.GetByUsernameAsync(username, cancellationToken);
        if (user is null)
        {
            return LoginResult.Failed();
        }

        PasswordVerificationResult verification =
            _hasher.VerifyHashedPassword(user, user.Password, request.Password ?? string.Empty);

        return verification == PasswordVerificationResult.Failed
            ? LoginResult.Failed()
            : LoginResult.Success(CreateResponse(user));
    }

    private static string? Validate(string username, RegisterRequestDto request)
    {
        string password = request.Password ?? string.Empty;

        if (username.Length < UserRules.UsernameMinLength || username.Length > UserRules.UsernameMaxLength)
        {
            return UsernameLengthMessage;
        }

        if (password.Length < UserRules.PasswordMinLength || password.Length > UserRules.PasswordMaxLength)
        {
            return PasswordLengthMessage;
        }

        return password == request.RepeatPassword ? null : PasswordMismatchMessage;
    }

    private static bool IsUniqueViolation(DbUpdateException ex) =>
        ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation };

    private LoginResponseDto CreateResponse(AppUser user) => new()
    {
        User = new UserDto { Id = user.Id, Username = user.Username },
        Token = _tokenService.CreateToken(user)
    };
}
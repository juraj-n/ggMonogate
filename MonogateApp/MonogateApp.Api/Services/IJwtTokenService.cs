using MonogateApp.Api.Data.Entities;

namespace MonogateApp.Api.Services;

public interface IJwtTokenService
{
    string CreateToken(AppUser user);
}
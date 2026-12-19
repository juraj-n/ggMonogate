using MonogateApp.Api.Data.Entities;

namespace MonogateApp.Api.Repositories;

public interface IAppUserRepository
{
    Task<bool> UsernameExistsAsync(string username, CancellationToken cancellationToken = default);

    Task<AppUser> AddAsync(AppUser user, CancellationToken cancellationToken = default);
    Task<AppUser?> GetByUsernameAsync(string username, CancellationToken cancellationToken = default);
}
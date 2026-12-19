using Microsoft.EntityFrameworkCore;
using MonogateApp.Api.Data;
using MonogateApp.Api.Data.Entities;

namespace MonogateApp.Api.Repositories;

public class AppUserRepository(MonogateDbContext context) : IAppUserRepository
{
    private readonly MonogateDbContext _context = context;

    [System.Diagnostics.CodeAnalysis.SuppressMessage("Performance", "CA1862", Justification = "EF Core cannot translate string.Equals with StringComparison to SQL.")]
    public async Task<bool> UsernameExistsAsync(string username, CancellationToken cancellationToken = default)
    {
        string normalized = username.ToLower();
        return await _context.AppUsers
            .AnyAsync(u => u.Username.ToLower() == normalized, cancellationToken);
    }

    public async Task<AppUser> AddAsync(AppUser user, CancellationToken cancellationToken = default)
    {
        _context.AppUsers.Add(user);
        await _context.SaveChangesAsync(cancellationToken);
        return user;
    }

    [System.Diagnostics.CodeAnalysis.SuppressMessage("Performance", "CA1862", Justification = "EF Core cannot translate string.Equals with StringComparison to SQL.")]
    public async Task<AppUser?> GetByUsernameAsync(string username, CancellationToken cancellationToken = default)
    {
        string normalized = username.ToLower();
        return await _context.AppUsers
            .FirstOrDefaultAsync(u => u.Username.ToLower() == normalized, cancellationToken);
    }
}
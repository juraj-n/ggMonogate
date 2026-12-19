using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using MonogateApp.Shared.Dtos;

namespace MonogateApp.Web.Services;

public class CurrentUserService(ProtectedLocalStorage storage)
{
    private const string StorageKey = "session";

    private LoginResponseDto? _session;

    public UserDto? User => _session?.User;

    public string? Token => _session?.Token;

    public bool IsLoggedIn => _session is not null;

    public async Task SignInAsync(LoginResponseDto session)
    {
        _session = session;
        await storage.SetAsync(StorageKey, session);
    }

    public async Task SignOutAsync()
    {
        _session = null;
        await storage.DeleteAsync(StorageKey);
    }

    public async Task LoadAsync()
    {
        try
        {
            ProtectedBrowserStorageResult<LoginResponseDto> result =
                await storage.GetAsync<LoginResponseDto>(StorageKey);
            _session = result.Success ? result.Value : null;
        }
        catch (InvalidOperationException)
        {
            _session = null;
        }
    }
}
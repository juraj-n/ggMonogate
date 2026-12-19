using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using MonogateApp.Shared.Dtos;

namespace MonogateApp.Web.Services;

public class CurrentUserService(ProtectedLocalStorage storage)
{
    private const string StorageKey = "current-user";

    public UserDto? User { get; private set; }

    public bool IsLoggedIn => User is not null;

    public async Task SignInAsync(UserDto user)
    {
        User = user;
        await storage.SetAsync(StorageKey, user);
    }

    public async Task SignOutAsync()
    {
        User = null;
        await storage.DeleteAsync(StorageKey);
    }

    public async Task LoadAsync()
    {
        try
        {
            ProtectedBrowserStorageResult<UserDto> result = await storage.GetAsync<UserDto>(StorageKey);
            User = result.Success ? result.Value : null;
        }
        catch (InvalidOperationException)
        {
            User = null;
        }
    }
}
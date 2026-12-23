namespace MonogateApp.Api.Services;

public interface IImageStorageService
{
    Task<string?> SaveAsync(IFormFile file, string folder);
}
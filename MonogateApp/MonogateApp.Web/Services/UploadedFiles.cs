using Microsoft.Extensions.FileProviders;

namespace MonogateApp.Web.Services;

public static class UploadedFiles
{
    private const string RootPathKey = "Uploads:RootPath";
    private const string DefaultRootPath = "uploads";
    private const string RequestPath = "/uploads";

    public static void UseUploadedFiles(this WebApplication app)
    {
        var rootPath = app.Configuration[RootPathKey] ?? DefaultRootPath;
        var directory = Path.GetFullPath(Path.Combine(app.Environment.ContentRootPath, rootPath));
        Directory.CreateDirectory(directory);

        app.UseStaticFiles(new StaticFileOptions
        {
            FileProvider = new PhysicalFileProvider(directory),
            RequestPath = RequestPath
        });
    }

    // Returns null for no picture, so the UI shows the default one.
    public static string? GetUrl(string? imagePath) =>
        imagePath is null ? null : $"{RequestPath}/{imagePath}";
}
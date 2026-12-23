using Microsoft.Extensions.Options;
using MonogateApp.Shared.Validation;

namespace MonogateApp.Api.Services;

public class ImageStorageService(IOptions<UploadSettings> settings, IWebHostEnvironment environment)
    : IImageStorageService
{
    private const string TimestampFormat = "yyyyMMdd_HHmmss";
    private const int MaxNameLength = 50;

    private static readonly byte[] PngSignature = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A];
    private static readonly byte[] JpegSignature = [0xFF, 0xD8, 0xFF];

    public async Task<string?> SaveAsync(IFormFile file, string folder)
    {
        if (file.Length is 0 or > ImageRules.MaxSizeBytes)
        {
            return null;
        }

        var extension = await GetExtensionAsync(file);
        if (extension is null)
        {
            return null;
        }

        var directory = Path.Combine(environment.ContentRootPath, settings.Value.RootPath, folder);
        Directory.CreateDirectory(directory);
        var fileName = GetFreeFileName(directory, file.FileName, extension);

        await using var target = new FileStream(Path.Combine(directory, fileName), FileMode.CreateNew);
        await file.CopyToAsync(target);

        return $"{folder}/{fileName}";
    }

    // Reads the first bytes, because the file name and content type can be faked.
    private static async Task<string?> GetExtensionAsync(IFormFile file)
    {
        var header = new byte[PngSignature.Length];
        await using var stream = file.OpenReadStream();
        var length = await stream.ReadAtLeastAsync(header, header.Length, throwOnEndOfStream: false);
        var start = header.AsSpan(0, length);

        if (start.StartsWith(PngSignature))
        {
            return ".png";
        }

        return start.StartsWith(JpegSignature) ? ".jpg" : null;
    }

    private static string GetFreeFileName(string directory, string originalName, string extension)
    {
        var name = string.Concat(Path.GetFileNameWithoutExtension(originalName)
            .Where(c => char.IsAsciiLetterOrDigit(c) || c is '-' or '_')
            .Take(MaxNameLength));
        var baseName = $"{DateTime.UtcNow.ToString(TimestampFormat)}_{name}";
        var fileName = baseName + extension;

        for (var number = 2; File.Exists(Path.Combine(directory, fileName)); number++)
        {
            fileName = $"{baseName}_{number}{extension}";
        }

        return fileName;
    }
}
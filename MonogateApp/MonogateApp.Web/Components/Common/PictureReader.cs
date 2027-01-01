using Microsoft.AspNetCore.Components.Forms;
using Microsoft.JSInterop;
using MonogateApp.Shared.Validation;
using MonogateApp.Web.Components.Characters;

namespace MonogateApp.Web.Components.Common;

public static class PictureReader
{
    private const string WrongTypeMessage = "Only PNG and JPG pictures are allowed.";
    private const string TooLargeMessage = "The picture can have at most 2 MB.";
    private const string ReadFailedMessage = "The picture could not be loaded.";

    public static async Task<(SelectedPicture? Picture, string? Error)> ReadAsync(IBrowserFile file)
    {
        if (!ImageRules.ContentTypes.Contains(file.ContentType))
        {
            return (null, WrongTypeMessage);
        }

        if (file.Size > ImageRules.MaxSizeBytes)
        {
            return (null, TooLargeMessage);
        }

        try
        {
            await using var stream = file.OpenReadStream(ImageRules.MaxSizeBytes);
            using var memory = new MemoryStream();
            await stream.CopyToAsync(memory);
            return (new SelectedPicture(file.Name, file.ContentType, memory.ToArray()), null);
        }
        catch (Exception ex) when (ex is IOException or JSException or OperationCanceledException)
        {
            return (null, ReadFailedMessage);
        }
    }
}
namespace MonogateApp.Web.Components.Characters;

public record SelectedPicture(string FileName, string ContentType, byte[] Content)
{
    public string PreviewUrl { get; } = $"data:{ContentType};base64,{Convert.ToBase64String(Content)}";
}
using System.Net.Http.Headers;
using MonogateApp.Web.Components.Characters;

namespace MonogateApp.Web.Components.Common;

public static class PictureUploader
{
    private const string FileFieldName = "file";

    public static async Task<bool> UploadAsync(HttpClient http, string url, SelectedPicture picture)
    {
        using var content = new MultipartFormDataContent();
        var file = new ByteArrayContent(picture.Content);
        file.Headers.ContentType = new MediaTypeHeaderValue(picture.ContentType);
        content.Add(file, FileFieldName, picture.FileName);

        using var response = await http.PostAsync(url, content);
        return response.IsSuccessStatusCode;
    }
}
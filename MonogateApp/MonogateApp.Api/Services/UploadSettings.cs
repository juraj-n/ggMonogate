namespace MonogateApp.Api.Services;

public class UploadSettings
{
    public const string SectionName = "Uploads";
    public const string CharactersFolder = "characters";

    public string RootPath { get; set; } = "uploads";
}
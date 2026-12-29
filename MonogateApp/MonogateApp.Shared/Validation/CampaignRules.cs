namespace MonogateApp.Shared.Validation;

public static class CampaignRules
{
    public const int NameMinLength = 3;
    public const int NameMaxLength = 50;

    public const int JoinCodeLength = 6;

    public const string JoinCodeCharacters = "ABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890";
}
namespace MonogateApp.Shared.Validation;

public static class MonsterRules
{
    // IDs below this are reserved for seeded monsters
    public const int CustomMonsterIdStart = 1000;

    public const int NameMaxLength = 30;

    public const int MinStatValue = 1;

    public const int MinAbilityScore = 0;
    public const int MaxAbilityScore = 20;
}
using MonogateApp.Shared.Enums;

namespace MonogateApp.Shared.Validation;

public static class CharacterRules
{
    public const int NameMaxLength = 100;
    public const int MinRolledScore = 3;
    public const int MaxRolledScore = 18;
    private const int BaseScore = 10;
    private const double PointsPerModifier = 2;
    public const int FreePickCount = 4;
    private const int BaseMana = 2;
    private const int ManaPerSpell = 2;

    public static int GetMaxMana(int spellCount) =>
        spellCount == 0 ? 0 : BaseMana + ManaPerSpell * spellCount;

    public static bool CanWear(ArmorType armor, ArmorType proficiency) => armor <= proficiency;

    public static bool IsFreePickType(CardType type) =>
        type is CardType.Weapon or CardType.Trait or CardType.Spell or CardType.Consumable;

    public static bool IsRolledScoreValid(int? score) =>
        score is >= MinRolledScore and <= MaxRolledScore;

    public static int GetModifier(int score) =>
        (int)Math.Floor((score - BaseScore) / PointsPerModifier);
}
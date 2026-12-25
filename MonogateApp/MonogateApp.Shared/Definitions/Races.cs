using MonogateApp.Shared.Constants;
using MonogateApp.Shared.Enums;

namespace MonogateApp.Shared.Definitions;

public static class Races
{
    public const int AbilityBonusValue = 1;
    private const int DefaultSpeedMeters = 6;

    private static readonly RaceDefinition Dwarf = new()
    {
        Race = Race.Dwarf,
        MeleeProficiency = WeaponType.Martial,
        RangedProficiency = WeaponType.Simple,
        ArmorProficiency = ArmorType.Heavy,
        HasShieldProficiency = true,
        Languages = [Language.Common, Language.Dwarvish],
        AbilityBonuses = [Ability.Strength],
        BaseMaxHp = 8,
        HitDieSize = 8,
        SpeedMeters = DefaultSpeedMeters,
        TraitCardId = CardIds.Darkvision
    };

    private static readonly RaceDefinition Elf = new()
    {
        Race = Race.Elf,
        MeleeProficiency = WeaponType.Advanced,
        RangedProficiency = WeaponType.Martial,
        ArmorProficiency = ArmorType.Light,
        HasShieldProficiency = false,
        Languages = [Language.Common, Language.Elvish],
        AbilityBonuses = [Ability.Wisdom, Ability.Agility],
        BaseMaxHp = 6,
        HitDieSize = 6,
        SpeedMeters = DefaultSpeedMeters,
        TraitCardId = CardIds.ClearMind
    };

    private static readonly RaceDefinition Human = new()
    {
        Race = Race.Human,
        MeleeProficiency = WeaponType.Advanced,
        RangedProficiency = WeaponType.Simple,
        ArmorProficiency = ArmorType.Medium,
        HasShieldProficiency = true,
        Languages = [Language.Common],
        LanguageChoices = [Language.Dwarvish, Language.Elvish, Language.Infernal],
        AbilityBonusChoices = [Ability.Strength, Ability.Agility, Ability.Charisma],
        BaseMaxHp = 6,
        HitDieSize = 6,
        SpeedMeters = DefaultSpeedMeters,
        TraitCardId = CardIds.SecondWind
    };

    public static IReadOnlyList<RaceDefinition> All { get; } = [Dwarf, Elf, Human];

    public static RaceDefinition Get(Race race) => All.Single(r => r.Race == race);
}
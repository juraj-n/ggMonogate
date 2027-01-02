using System.ComponentModel.DataAnnotations;
using MonogateApp.Shared.Enums;
using MonogateApp.Shared.Validation;

namespace MonogateApp.Shared.Dtos;

public class CreateMonsterRequestDto
{
    [Required, StringLength(MonsterRules.NameMaxLength)]
    public string Name { get; set; } = string.Empty;

    [EnumDataType(typeof(MonsterType))]
    public MonsterType Type { get; set; }

    [Range(MonsterRules.MinStatValue, int.MaxValue)]
    public int MaxHp { get; set; }

    [Range(MonsterRules.MinStatValue, int.MaxValue)]
    public int ArmorClass { get; set; }

    [Range(MonsterRules.MinStatValue, int.MaxValue)]
    public int Speed { get; set; }

    [Range(MonsterRules.MinAbilityScore, MonsterRules.MaxAbilityScore)]
    public int Strength { get; set; }

    [Range(MonsterRules.MinAbilityScore, MonsterRules.MaxAbilityScore)]
    public int Agility { get; set; }

    [Range(MonsterRules.MinAbilityScore, MonsterRules.MaxAbilityScore)]
    public int Wisdom { get; set; }

    [Range(MonsterRules.MinAbilityScore, MonsterRules.MaxAbilityScore)]
    public int Charisma { get; set; }

    public List<int> CardIds { get; set; } = [];
}
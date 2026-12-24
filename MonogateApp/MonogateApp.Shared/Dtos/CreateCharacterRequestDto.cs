using MonogateApp.Shared.Enums;

namespace MonogateApp.Shared.Dtos;

public record CreateCharacterRequestDto
{
    public required string Name { get; init; }
    public required Race Race { get; init; }
    public Ability? BonusAbility { get; init; }
    public Language? ChosenLanguage { get; init; }
    public required Dictionary<Ability, int> AbilityScores { get; init; } // without race bonus
    public int? WeaponCardId { get; init; }
    public required List<int> SpellCardIds { get; init; }
}
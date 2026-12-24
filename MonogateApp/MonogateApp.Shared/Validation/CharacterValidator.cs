using MonogateApp.Shared.Definitions;
using MonogateApp.Shared.Dtos;
using MonogateApp.Shared.Enums;
using MonogateApp.Shared.Constants;

namespace MonogateApp.Shared.Validation;

public static class CharacterValidator
{
    private const string InvalidName = "Name is missing or too long.";
    private const string InvalidRace = "Race choices are not valid.";
    private const string InvalidScores = "Ability scores are not valid.";
    private const string InvalidDeck = "Starting deck is not valid.";

    public static string? Validate(CreateCharacterRequestDto request)
    {
        if (string.IsNullOrWhiteSpace(request.Name) || request.Name.Length > CharacterRules.NameMaxLength)
        {
            return InvalidName;
        }

        if (!Enum.IsDefined(request.Race) || !AreRaceChoicesValid(request))
        {
            return InvalidRace;
        }

        if (!AreScoresValid(request.AbilityScores))
        {
            return InvalidScores;
        }

        return IsDeckValid(request) ? null : InvalidDeck;
    }

    private static bool AreRaceChoicesValid(CreateCharacterRequestDto request)
    {
        var race = Races.Get(request.Race);

        return IsChoiceValid(request.BonusAbility, race.AbilityBonusChoices)
            && IsChoiceValid(request.ChosenLanguage, race.LanguageChoices);
    }

    private static bool IsChoiceValid<T>(T? chosen, IReadOnlyList<T> choices) where T : struct =>
        choices.Count == 0 ? chosen is null : chosen is T value && choices.Contains(value);

    private static bool AreScoresValid(Dictionary<Ability, int> scores) =>
        Enum.GetValues<Ability>().All(ability =>
            scores.TryGetValue(ability, out var score) && CharacterRules.IsRolledScoreValid(score));

    private static bool IsDeckValid(CreateCharacterRequestDto request)
    {
        var spells = request.SpellCardIds;
        if (spells.Count == 0)
        {
            return request.WeaponCardId is int weaponId && StarterCards.WeaponIds.Contains(weaponId);
        }

        return request.WeaponCardId is null
            && spells.Count <= CharacterRules.MaxStartingSpells
            && spells.Distinct().Count() == spells.Count
            && spells.All(StarterCards.SpellIds.Contains);
    }
}
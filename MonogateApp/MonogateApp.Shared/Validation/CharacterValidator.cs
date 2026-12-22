using MonogateApp.Shared.Definitions;
using MonogateApp.Shared.Dtos;
using MonogateApp.Shared.Enums;

namespace MonogateApp.Shared.Validation;

public static class CharacterValidator
{
    private const string InvalidName = "Name is missing or too long.";
    private const string InvalidRace = "Race choices are not valid.";
    private const string InvalidScores = "Ability scores are not valid.";
    private const string InvalidDeck = "Starting deck is not valid.";

    // Returns an error message, or null when the request is valid.
    public static string? Validate(CreateCharacterRequestDto request, IReadOnlyCollection<CardDto> starterCards)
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

        return IsDeckValid(request, starterCards) ? null : InvalidDeck;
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

    private static bool IsDeckValid(CreateCharacterRequestDto request, IReadOnlyCollection<CardDto> starterCards)
    {
        var cards = starterCards.ToDictionary(c => c.Id);
        var proficiency = Races.Get(request.Race).ArmorProficiency;

        return cards.TryGetValue(request.ArmorCardId, out var armor)
            && armor.ArmorType is ArmorType armorType
            && CharacterRules.CanWear(armorType, proficiency)
            && cards.TryGetValue(request.WeaponCardId, out var weapon)
            && weapon.Type == CardType.Weapon
            && AreFreePicksValid(request.FreeCardIds, cards);
    }

    private static bool AreFreePicksValid(List<int> ids, Dictionary<int, CardDto> cards) =>
        ids.Count == CharacterRules.FreePickCount
        && ids.All(id => cards.TryGetValue(id, out var card) && CharacterRules.IsFreePickType(card.Type))
        && ids.Where(id => cards[id].Type == CardType.Trait).GroupBy(id => id).All(g => g.Count() == 1);
}
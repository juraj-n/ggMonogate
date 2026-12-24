using MonogateApp.Shared.Dtos;
using MonogateApp.Shared.Validation;

namespace MonogateApp.Web.Components.Characters;

public class DeckSelection
{
    public CardDto? Weapon { get; private set; }
    public List<CardDto> Spells { get; } = [];
    public bool IsComplete => Weapon is not null || Spells.Count > 0;

    public void SelectWeapon(CardDto card) => Weapon = card;

    public void ToggleSpell(CardDto card)
    {
        if (Spells.RemoveAll(s => s.Id == card.Id) > 0 || Spells.Count >= CharacterRules.MaxStartingSpells)
        {
            return;
        }

        Spells.Add(card);
        Weapon = null;
    }
}
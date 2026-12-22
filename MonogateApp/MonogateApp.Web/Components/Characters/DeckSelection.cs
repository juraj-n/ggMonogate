using MonogateApp.Shared.Dtos;

namespace MonogateApp.Web.Components.Characters;

public class DeckSelection
{
    public CardDto? Armor { get; set; }
    public CardDto? Weapon { get; set; }
    public List<CardDto> FreePicks { get; } = [];
}
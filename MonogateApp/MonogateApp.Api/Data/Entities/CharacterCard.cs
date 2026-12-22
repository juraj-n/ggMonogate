namespace MonogateApp.Api.Data.Entities;

public class CharacterCard
{
    public int Id { get; set; }
    public int CharacterId { get; set; }
    public int CardId { get; set; }
    public Card? Card { get; set; }
}
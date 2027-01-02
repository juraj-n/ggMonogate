namespace MonogateApp.Api.Data.Entities;

public class MonsterCard
{
    public int Id { get; set; }
    public int MonsterId { get; set; }
    public int CardId { get; set; }
    public Card? Card { get; set; }
}
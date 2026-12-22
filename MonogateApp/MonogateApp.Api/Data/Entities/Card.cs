using MonogateApp.Shared.Enums;

namespace MonogateApp.Api.Data.Entities;

public abstract class Card
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public string Description { get; set; } = string.Empty;
    public ActionCost ActionCost { get; set; }
    public UsageLimit UsageLimit { get; set; }
    public string? ImagePath { get; set; }
}
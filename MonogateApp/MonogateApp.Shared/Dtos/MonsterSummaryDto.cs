using MonogateApp.Shared.Enums;

namespace MonogateApp.Shared.Dtos;

public class MonsterSummaryDto
{
    public required int Id { get; set; }
    public required string Name { get; set; }
    public MonsterType Type { get; set; }
    public string? ImagePath { get; set; }
}
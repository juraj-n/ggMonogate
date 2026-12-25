using MonogateApp.Shared.Enums;

namespace MonogateApp.Shared.Dtos;

public class CharacterSummaryDto
{
    public required int Id { get; init; }
    public required string Name { get; init; }
    public required Race Race { get; init; }
    public string? ImagePath { get; init; }
}
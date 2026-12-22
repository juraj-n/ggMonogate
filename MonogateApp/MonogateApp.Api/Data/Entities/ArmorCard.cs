using MonogateApp.Api.Data.Entities;
using MonogateApp.Shared.Enums;

namespace MonogateApp.Api.Data.Entities;

public class ArmorCard : Card
{
    public ArmorType ArmorType { get; set; }
    public required string Material { get; set; }
    public int ArmorClassModifier { get; set; }
}
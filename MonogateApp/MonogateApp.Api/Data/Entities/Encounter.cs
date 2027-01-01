namespace MonogateApp.Api.Data.Entities;

public class Encounter
{
    public int Id { get; set; }

    public int CampaignId { get; set; }

    public Campaign? Campaign { get; set; }

    public required string Name { get; set; }

    public string? Description { get; set; }
}
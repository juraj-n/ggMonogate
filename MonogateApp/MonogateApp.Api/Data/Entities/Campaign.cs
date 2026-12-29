namespace MonogateApp.Api.Data.Entities;

public class Campaign
{
    public int Id { get; set; }

    public required string Name { get; set; }

    public required string JoinCode { get; set; }

    public int OwnerUserId { get; set; }

    public AppUser? Owner { get; set; }

    public DateTime CreatedAt { get; set; }
}
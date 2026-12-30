using System.ComponentModel.DataAnnotations;
using MonogateApp.Shared.Validation;

namespace MonogateApp.Shared.Dtos;

public class CreateCampaignRequestDto
{
    [Required]
    [StringLength(CampaignRules.NameMaxLength, MinimumLength = CampaignRules.NameMinLength)]
    public required string Name { get; set; }
}
using System.ComponentModel.DataAnnotations;
using MonogateApp.Shared.Validation;

namespace MonogateApp.Shared.Dtos;

public class CreateEncounterRequestDto
{
    [Required]
    [StringLength(EncounterRules.NameMaxLength, MinimumLength = EncounterRules.NameMinLength)]
    public required string Name { get; set; }

    [StringLength(EncounterRules.DescriptionMaxLength)]
    public string? Description { get; set; }
}
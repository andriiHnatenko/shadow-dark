namespace ShadowDark.Core.Domain.Models;

internal class Ancestry
{
    public Guid Id { get; set; }

    public required string Name { get; set; }

    public required string Description { get; set; }

    public ICollection<Language> Languages { get; set; } = Array.Empty<Language>();

    public required string AncestryAbility { get; set; }
}

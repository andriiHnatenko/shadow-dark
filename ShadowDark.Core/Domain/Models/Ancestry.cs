namespace ShadowDark.Core.Domain.Models;

public class Ancestry
{
    public required Guid Id { get; init; }

    public required string Name { get; init; }

    public required string Description { get; init; }

    public required ICollection<Language> Languages { get; init; }

    public required int AdditionalLanguageCount { get; init; }

    public required Dictionary<string, string> Properties { get; init; }
}

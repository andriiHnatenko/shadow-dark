namespace ShadowDark.Core.Domain.Models;

internal class Language
{
    public Guid Id { get; set; }

    public required string Name { get; set; }

    public bool IsRare { get; set; }
}

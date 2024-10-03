namespace ShadowDark.Core.Domain.Models;

public class Language
{
    public Guid Id { get; set; }

    public required string Name { get; set; }

    public bool IsRare { get; set; }

    public required string Description { get; set; }
}

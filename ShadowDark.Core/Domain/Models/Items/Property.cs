namespace ShadowDark.Core.Domain.Models.Items;

internal class Property
{
    public Guid Id { get; set; }

    public required string Name { get; set; }

    public required string Description { get; set; }
}

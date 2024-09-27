namespace ShadowDark.Core.Domain.Models.Items;

public class Property
{
    public Guid Id { get; set; }

    public required string Name { get; set; }

    public required string Description { get; set; }
}
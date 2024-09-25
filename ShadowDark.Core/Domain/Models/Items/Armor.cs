namespace ShadowDark.Core.Domain.Models.Items;

internal class Armor : Item
{
    public int ArmourClass { get; set; }

    public bool UseDexterity { get; set; }

    public ICollection<Property> Properties { get; set; } = Array.Empty<Property>();
}

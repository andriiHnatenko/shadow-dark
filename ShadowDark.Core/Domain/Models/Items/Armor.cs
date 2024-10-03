namespace ShadowDark.Core.Domain.Models.Items;

public class Armor : Item
{
    public int ArmourClass { get; set; }

    public bool UseDexterity { get; set; }

    public bool DisStealth {get; set; }

    public ArmorSwim Swim { get; set; } = ArmorSwim.Swim;

    public ICollection<Property> Properties { get; set; } = [];
}

public enum ArmorSwim
{
    Swim,
    DisSwim,
    NoSwim
}

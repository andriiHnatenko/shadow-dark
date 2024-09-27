namespace ShadowDark.Core.Domain.Models.Items;

internal class Item
{
    public Guid Id { get; set; }

    public required string Name { get; set; }

    public float Cost { get; set; }

    public Coin CostType { get; set; }

    public int Slots { get; set; }

    public int QuantityPerSlot { get; set; }
}

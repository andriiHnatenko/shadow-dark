namespace ShadowDark.Core.Domain.Models.Items;

public class Item
{
    public Guid Id { get; set; }

    public required string Name { get; set; }

    public int Cost { get; set; }

    public Coin CostType { get; set; }

    public int Slots { get; set; }

    public int QuantityPerSlot { get; set; }

    public int FreeSlotAmount { get; set; } = 0;
}

using ShadowDark.Core.Domain.Models;
using ShadowDark.Core.Domain.Models.Items;
using ShadowDark.DataMigrator.DataDamps.Abstract;

namespace ShadowDark.DataMigrator.DataDamps;

public class ItemDataDamp : BaseDataDamp<Item>
{
    public ItemDataDamp() : base([
            Backpack, FlintSteel, Torch, Rations3, IronSpikes10, GrapplingHook, Rope60, Rope120,
            Arrows20, CrossbowBolts20, Crowbar, Flask, Bottle,
            Gem10, Gem20, Gem50, Gem100, Lantern, Mirror, OilFlask, Pole])
    {
    }

    public static readonly Item Backpack = new()
    {
        Id = Guid.NewGuid(),
        Name = "Backpack",
        Slots = 0,
        QuantityPerSlot = 1,
        Cost = 2,
        CostType = Coin.Gold,
        FreeSlotAmount = 1
    };

    public static readonly Item FlintSteel = new()
    {
        Id = Guid.NewGuid(),
        Name = "Flint and steel",
        Slots = 1,
        QuantityPerSlot = 1,
        Cost = 5,
        CostType = Coin.Silver
    };

    public static readonly Item Torch = new()
    {
        Id = Guid.NewGuid(),
        Name = "Torch",
        Slots = 1,
        QuantityPerSlot = 1,
        Cost = 1,
        CostType = Coin.Gold
    };

    public static readonly Item Rations3 = new()
    {
        Id = Guid.NewGuid(),
        Name = "Rations (3)",
        Slots = 1,
        QuantityPerSlot = 3,
        Cost = 5,
        CostType = Coin.Silver
    };

    public static readonly Item IronSpikes10 = new ()
    {
        Id = Guid.NewGuid(),
        Name = "Iron spikes (10)",
        Slots = 1,
        QuantityPerSlot = 10,
        Cost = 1,
        CostType = Coin.Gold
    };

    public static readonly Item GrapplingHook = new ()
    {
        Id = Guid.NewGuid(),
        Name = "Grappling hook",
        Slots = 1,
        QuantityPerSlot = 1,
        Cost = 1,
        CostType = Coin.Gold
    };

    public static readonly Item Rope60 = new()
    {
        Id = Guid.NewGuid(),
        Name = "Rope, 60'",
        Slots = 1,
        QuantityPerSlot = 1,
        Cost = 1,
        CostType = Coin.Gold
    };

    public static readonly Item Rope120 = new()
    {
        Id = Guid.NewGuid(),
        Name = "Rope, 120'",
        Slots = 2,
        QuantityPerSlot = -1,
        Cost = 3,
        CostType = Coin.Gold
    };

    public static readonly Item Arrows20 = new()
    {
        Id = Guid.NewGuid(),
        Name = "Arrows (20)",
        Slots = 1,
        QuantityPerSlot = 20,
        Cost = 1,
        CostType = Coin.Gold
    };

    public static readonly Item CaltropsBag = new()
    {
        Id = Guid.NewGuid(),
        Name = "Caltrops (one bag)",
        Slots = 1,
        QuantityPerSlot = 1,
        Cost = 5,
        CostType = Coin.Silver
    };

    public static readonly Item CrossbowBolts20 = new()
    {
        Id = Guid.NewGuid(),
        Name = "Crossbow bolts (20)",
        Slots = 1,
        QuantityPerSlot = 20,
        Cost = 1,
        CostType = Coin.Gold
    };

    public static readonly Item Crowbar = new()
    {
        Id = Guid.NewGuid(),
        Name = "Crowbar",
        Slots = 1,
        QuantityPerSlot = 1,
        Cost = 5,
        CostType = Coin.Silver
    };

    public static readonly Item Flask = new()
    {
        Id = Guid.NewGuid(),
        Name = "Flask",
        Slots = 1,
        QuantityPerSlot = 1,
        Cost = 3,
        CostType = Coin.Silver
    };

    public static readonly Item Bottle = new()
    {
        Id = Guid.NewGuid(),
        Name = "Bottle",
        Slots = 1,
        QuantityPerSlot = 1,
        Cost = 3,
        CostType = Coin.Silver
    };

    public static readonly Item Gem10 = new()
    {
        Id = Guid.NewGuid(),
        Name = "Gem (10)",
        Slots = 1,
        QuantityPerSlot = 10,
        Cost = 10,
        CostType = Coin.Gold
    };

    public static readonly Item Gem20 = new()
    {
        Id = Guid.NewGuid(),
        Name = "Gem (20)",
        Slots = 1,
        QuantityPerSlot = 10,
        Cost = 20,
        CostType = Coin.Gold
    };

    public static readonly Item Gem50 = new()
    {
        Id = Guid.NewGuid(),
        Name = "Gem (50)",
        Slots = 1,
        QuantityPerSlot = 10,
        Cost = 50,
        CostType = Coin.Gold
    };

    public static readonly Item Gem100 = new()
    {
        Id = Guid.NewGuid(),
        Name = "Gem (100)",
        Slots = 1,
        QuantityPerSlot = 10,
        Cost = 100,
        CostType = Coin.Gold
    };

    public static readonly Item Lantern = new()
    {
        Id = Guid.NewGuid(),
        Name = "Lantern",
        Slots = 1,
        QuantityPerSlot = 1,
        Cost = 5,
        CostType = Coin.Gold
    };

    public static readonly Item Mirror = new()
    {
        Id = Guid.NewGuid(),
        Name = "Mirror",
        Slots = 1,
        QuantityPerSlot = 1,
        Cost = 10,
        CostType = Coin.Gold
    };

    public static readonly Item OilFlask = new()
    {
        Id = Guid.NewGuid(),
        Name = "Oil, flask",
        Slots = 1,
        QuantityPerSlot = 1,
        Cost = 5,
        CostType = Coin.Silver
    };

    public static readonly Item Pole = new()
    {
        Id = Guid.NewGuid(),
        Name = "Pole",
        Slots = 1,
        QuantityPerSlot = 1,
        Cost = 5,
        CostType = Coin.Silver
    };
}

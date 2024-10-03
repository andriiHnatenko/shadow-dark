using ShadowDark.Core.Domain.Models;
using ShadowDark.Core.Domain.Models.Items;
using ShadowDark.DataMigrator.DataDamps.Abstract;

namespace ShadowDark.DataMigrator.DataDamps;

public class ArmorDataDamp : BaseDataDamp<Armor>
{
    public ArmorDataDamp() : base([LeatherArmor, Chainmail, PlateMail, MithralChainmail, MithralPlateMail, Shield])
    {
    }

    public static readonly Armor LeatherArmor = new()
    {
        Id = Guid.NewGuid(),
        Name = "Leather armor",
        Cost = 10,
        CostType = Coin.Gold,
        Slots = 1,
        QuantityPerSlot = 1,
        ArmourClass = 11,
        UseDexterity = true,
        DisStealth = false,
        Swim = ArmorSwim.Swim,
    };

    public static readonly Armor Chainmail = new()
    {
        Id = Guid.NewGuid(),
        Name = "Chainmail",
        Cost = 60,
        CostType = Coin.Gold,
        Slots = 2,
        QuantityPerSlot = -1,
        ArmourClass = 13,
        UseDexterity = true,
        DisStealth = true,
        Swim = ArmorSwim.DisSwim,
    };

    public static readonly Armor PlateMail = new ()
    {
        Id = Guid.NewGuid(),
        Name = "Plate mail",
        Cost = 130,
        CostType = Coin.Gold,
        Slots = 3,
        QuantityPerSlot = -1,
        ArmourClass = 15,
        UseDexterity = false,
        DisStealth = true,
        Swim = ArmorSwim.NoSwim,
    };

    public static readonly Armor MithralChainmail = new()
    {
        Id = Guid.NewGuid(),
        Name = "Mithral chainmail",
        Cost = 240,
        CostType = Coin.Gold,
        Slots = 1,
        QuantityPerSlot = -1,
        ArmourClass = 13,
        UseDexterity = true,
        DisStealth = false,
        Swim = ArmorSwim.Swim,
    };

    public static readonly Armor MithralPlateMail = new()
    {
        Id = Guid.NewGuid(),
        Name = "Mithral plate mail",
        Cost = 520,
        CostType = Coin.Gold,
        Slots = 2,
        QuantityPerSlot = -1,
        ArmourClass = 15,
        UseDexterity = false,
        DisStealth = false,
        Swim = ArmorSwim.Swim,
    };
    
    public static readonly Armor Shield = new()
    {
        Id = Guid.NewGuid(),
        Name = "Shield",
        ArmourClass = 2,
        Cost = 10,
        CostType = Coin.Gold,
        Slots = 1,
        QuantityPerSlot = 1,
        Properties = [
            new Property
            {
                Id = Guid.NewGuid(),
                Name = "Occupies one hand",
                Description = "Occupies one hand"
            }]
    };
}


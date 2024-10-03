using ShadowDark.Core.Domain.Models.Items;
using ShadowDark.Core.Domain.Models.Spells;

namespace ShadowDark.Core.Domain.Models;

public class Class
{
    public required Guid Id { get; set; }

    public required string Name { get; set; }

    public required string Description { get; set; }

    public required ICollection<Weapon> Weapons { get; set; }

    public required ICollection<Armor> Armor { get; set; }

    public required Dice[] HitPoints { get; set; }

    public required Dictionary<string, string> Properties { get; set; }

    public required RandomTable<string> Talents { get; set; }

    public RandomTable<string>? OptionalFeaturs { get; set; }

    public ClassSpellcasting? Spellcasting { get; set; }

    public ICollection<Language>? Languages { get; set; }
}

public class ClassSpellcasting
{
    public required SpellType SpellcastingType { get; set; }

    public required string SpellcastingStat { get; set; }

    public required ICollection<int[]> SpellsKnown { get; set; }

}

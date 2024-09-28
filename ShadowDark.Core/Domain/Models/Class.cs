namespace ShadowDark.Core.Domain.Models;

public class Class
{
    public required Guid Id { get; set; }

    public required string Name { get; set; }

    public required string Description { get; set; }

    public required Guid[] WeaponIds { get; set; }

    public required Guid[] ArmorIds { get; set; }

    public required Dice[] HitPoints { get; set; }

    public required Dictionary<string, string> Properties { get; set; }

    public required Dice[] TalentDices { get; set; }

    public required (int[] Values, string Talent) Talents {  get; set; }
}

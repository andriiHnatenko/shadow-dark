namespace ShadowDark.Core.Domain.Models;

public class StatBlock
{
    public StatBlock() { }

    public StatBlock(int str, int dex, int con, int intel, int wis, int cha)
    {
        Stregth = str;
        Dexterity = dex;
        Constitution = con;
        Intelligence = intel;
        Wisdom = wis;
        Charisma = cha;
    }

    public int Stregth { get; set; } = 10;

    public int Dexterity { get; set; } = 10;

    public int Constitution { get; set; } = 10;

    public int Intelligence { get; set; } = 10;

    public int Wisdom { get; set; } = 10;

    public int Charisma { get; set; } = 10;
}

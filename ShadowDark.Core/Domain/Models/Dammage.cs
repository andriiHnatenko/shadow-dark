using static ShadowDark.Core.Domain.Models.DammageRoll;

namespace ShadowDark.Core.Domain.Models;

public class Dammage
{
    public IReadOnlyCollection<DammageRoll> Rolls { get; private set; }

    private Dammage(IReadOnlyCollection<DammageRoll> rolls)
    {
        Rolls = rolls;
    }

    public static DammageBuilder GetBuilder()
    {
        return DammageBuilder.Create();
    }

    public class DammageBuilder
    {
        private List<DammageRoll> rolls = new();

        private DammageBuilder()
        {
        }

        public static DammageBuilder Create()
        {
            return new DammageBuilder();
        }

        public Dammage BuildDammage()
        {
            return new Dammage(rolls.AsReadOnly());
        }

        public DammageRollBuilder AddRoll()
        {
            return DammageRollBuilder.Create(this);
        }

        public DammageBuilder AddRoll(DammageRoll dammageRoll)
        {
            rolls.Add(dammageRoll);

            return this;
        }
    }
}

public class DammageRoll
{
    public IReadOnlyCollection<Dice> Dices { get; private set; }

    private DammageRoll(IReadOnlyCollection<Dice> dices)
    {
        Dices = dices;
    }

    public class DammageRollBuilder
    {
        private readonly Dammage.DammageBuilder dammageBuilder;
        private List<Dice> dices = new();

        private DammageRollBuilder(Dammage.DammageBuilder dammageBuilder)
        {
            this.dammageBuilder = dammageBuilder;
        }

        public static DammageRollBuilder Create(Dammage.DammageBuilder dammageBuilder)
        {
            return new DammageRollBuilder(dammageBuilder);
        }

        public Dammage.DammageBuilder ToDammageBuilder()
        {
            dammageBuilder.AddRoll(new DammageRoll(dices.AsReadOnly()));

            return dammageBuilder;
        }

        public DammageRollBuilder AddDice(Dice dice)
        {
            dices.Add(dice);
            return this;
        }
    }
}

/// <summary>
/// Just Example to use.
/// </summary>
public static class Example
{
    public static void Main()
    {
        var bastardSword = Dammage
            .GetBuilder()
            .AddRoll()
            .AddDice(Dice.D10)
            .ToDammageBuilder()
            .AddRoll()
            .AddDice(Dice.D8)
            .ToDammageBuilder()
            .BuildDammage();


    }
}
namespace ShadowDark.Core.Domain.Models;
public class RandomTable<TResult>
{
    public required Dice[] Dices { get; set; }

    public required ICollection<RandomTableRow<TResult>> Results { get; set; }
}

public record RandomTableRow<TResult>(int[] Roll, TResult Result)
{
}
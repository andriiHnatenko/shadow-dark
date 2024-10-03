namespace ShadowDark.Core.Domain.Models;

public record Alignment(AlignmentLaw AlignmentLaw, AligmentGood AligmentGood)
{
    public override string ToString()
    {
        return $"{AlignmentLaw} {AligmentGood}";
    }

    public readonly static Alignment TrueNeutral = new(AlignmentLaw.Neutral, AligmentGood.Neutral);
    public readonly static Alignment NeutralGood = new(AlignmentLaw.Neutral, AligmentGood.Neutral);
    public readonly static Alignment NeutralEvil = new(AlignmentLaw.Neutral, AligmentGood.Neutral);

    public readonly static Alignment LawfullGood = new(AlignmentLaw.Neutral, AligmentGood.Neutral);
    public readonly static Alignment LawfullNeutral = new(AlignmentLaw.Neutral, AligmentGood.Neutral);
    public readonly static Alignment LawfullEvil = new(AlignmentLaw.Neutral, AligmentGood.Neutral);

    public readonly static Alignment ChaoticGood = new(AlignmentLaw.Neutral, AligmentGood.Neutral);
    public readonly static Alignment ChaoticNeutral = new(AlignmentLaw.Neutral, AligmentGood.Neutral);
    public readonly static Alignment ChaoticEvil = new(AlignmentLaw.Neutral, AligmentGood.Neutral);
}

public enum AlignmentLaw
{
    Lawful = 1,
    Neutral = 2,
    Chaotic = 3
}

public enum AligmentGood
{
    Good = 1,
    Neutral = 2,
    Evil = 3
}

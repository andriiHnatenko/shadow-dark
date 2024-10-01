namespace ShadowDark.Core.Domain.Models.Abstact;

public class Identifier : IEquatable<Identifier>, IComparable<Identifier>
{
    private readonly string identifier;

    public Identifier()
    {
        identifier = Guid.NewGuid().ToString().ToLower();
    }

    public Identifier(Guid Id)
    {
        identifier = Id.ToString().ToLower();
    }

    public Identifier(string Id)
    {
        if (string.IsNullOrEmpty(Id))
        {
            throw new ArgumentNullException(nameof(Id));
        }

        identifier = Id;
    }

    public int CompareTo(Identifier? other)
    {
        if (other is null)
        {
            return -1;
        }

        if (other.Equals(this))
        {
            return 0;
        }

        return identifier.CompareTo(other.identifier);
    }

    public bool Equals(Identifier? other)
    {
        if (other is null)
        {
            return false;
        }

        return identifier.ToLower() == other.identifier.ToLower();
    }

    public override string ToString() => identifier;
}

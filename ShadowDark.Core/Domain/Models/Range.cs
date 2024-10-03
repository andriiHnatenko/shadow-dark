namespace ShadowDark.Core.Domain.Models;

public record Range
{
    public bool Near { get; set; } = false;

    public bool Close { get; set; } = false;

    public bool Far { get; set; } = false;

    public static Range CloseRange => new() { Close = true };
    public static Range NearRange => new() { Near = true };
    public static Range FarRange => new() { Far = true };
}

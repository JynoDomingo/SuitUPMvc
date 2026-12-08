namespace SuitUPMvc.Models;

public sealed record Suit(
    string Slug, string Name, string Category, int Price, string Image,
    string Color, string Description, (int Small, int Medium, int Large) Stock)
{
    public int Available => Stock.Small + Stock.Medium + Stock.Large;
}

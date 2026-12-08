using System.Globalization;

namespace SuitUPMvc.Models;

public sealed class SuitUpViewModel
{
    private static readonly CultureInfo DisplayCulture = CultureInfo.GetCultureInfo("en-GB");

    public static IReadOnlyList<Suit> Suits { get; } =
    [
        new("modern-classic", "The Modern Classic", "Classic", 1200, "a3ee5.png", "Deep navy",
            "A sharply tailored three-piece suit with a confident windowpane check. Built for weddings, milestones, and the moments that deserve your best.", (2, 3, 2)),
        new("midnight-in-manila", "Midnight in Manila", "Midnight", 1450, "5bb3c.png", "Midnight blue",
            "A clean, modern blue suit made for city evenings. Polished enough for the room, comfortable enough to stay until the last toast.", (1, 2, 2)),
        new("golden-hour", "The Golden Hour", "Occasion", 1350, "8c7d1.png", "Warm sand",
            "An easy, lighter-toned suit that feels right from afternoon vows through golden-hour portraits. Tailored to make the occasion feel like yours.", (1, 1, 0)),
        new("after-hours-tux", "After-Hours Tux", "Black tie", 1800, "fec5f.png", "Midnight plaid",
            "A refined dinner jacket with just enough character after dark. Formal, assured, and ready for a proper entrance.", (1, 1, 1)),
        new("charcoal-executive", "The Charcoal Executive", "Business", 1500, "charcoal-executive.jpg", "Charcoal gray",
            "A charcoal two-piece with notch lapels and clean lines for presentations, interviews, and formal meetings.", (1, 2, 1)),
        new("garden-wedding", "The Garden Wedding", "Wedding", 1600, "garden-wedding.jpg", "Sand beige",
            "A light beige linen suit with an easy drape for outdoor ceremonies and warm afternoons.", (1, 1, 1)),
        new("emerald-evening", "The Emerald Evening", "Black tie", 1950, "emerald-evening.jpg", "Deep emerald",
            "An emerald velvet dinner jacket with black satin lapels and tailored black trousers for evening occasions.", (1, 1, 1))
    ];

    public static string[] Sizes { get; } = ["S", "M", "L", "XL"];
    public string Screen { get; internal set; } = "home";
    public string? Detail { get; internal set; }
    public Suit Product { get; internal set; } = Suits[0];
    public Rental Selection { get; internal set; } = new(Suits[0].Slug, "S", new(2026, 6, 12), new(2026, 6, 15));
    public bool HasPreviousBooking { get; internal set; }

    public string TabTitle => Screen switch
    {
        "product" => "Suit details",
        "size-guide" => "Size guide",
        "checkout" when Detail == "complete" => "Booking",
        "checkout" => "Checkout",
        "signin" => "Sign in",
        "signup" => "Create account",
        _ => "My SuitUP"
    };

    public decimal Total => Product.Price * (Selection.To.DayNumber - Selection.From.DayNumber + 1m);
    public decimal Deposit => Math.Round(Total * 0.30m, MidpointRounding.AwayFromZero);
    public string RentalDates
    {
        get
        {
            var from = Selection.From;
            var to = Selection.To;

            if (from == to)
                return from.ToString("d MMMM yyyy", DisplayCulture);

            if (from.Month == to.Month && from.Year == to.Year)
                return $"{from.Day}–{to.ToString("d MMMM yyyy", DisplayCulture)}";

            return $"{from.ToString("d MMM yyyy", DisplayCulture)} – {to.ToString("d MMM yyyy", DisplayCulture)}";
        }
    }

    public static string Money(decimal amount) => $"₱{amount.ToString("N0", DisplayCulture)}";
}

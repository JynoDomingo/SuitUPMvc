using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using SuitUPMvc.Models;

namespace SuitUPMvc.Controllers;

[AutoValidateAntiforgeryToken]
public sealed class HomeController : Controller
{
    private const string CartKey = "Rental";
    private const string BookingKey = "Booking";
    private readonly SuitUpViewModel _view = new();

    [HttpGet("{screen?}/{detail?}")]
    public IActionResult Index(string? screen, string? detail)
    {
        _view.Screen = screen ?? "home";
        _view.Detail = detail;

        return _view.Screen switch
        {
            "home" => View("Index", _view),
            "product" => ShowSuit(detail, "Product"),
            "size-guide" => ShowSuit(detail, "SizeGuide"),
            "checkout" => ShowCheckout(detail),
            "account" => ShowAccount(),
            "signin" or "signup" => View("Auth", _view),
            "admin" => View("Admin", _view),
            _ => NotFound()
        };
    }

    [HttpPost("product/{detail}", Name = "Reserve")]
    public IActionResult Reserve(string? detail, string? size, DateOnly? from, DateOnly? to)
    {
        if (FindSuit(detail) is not { } suit)
            return NotFound();

        var hasValidSize = size is not null && SuitUpViewModel.Sizes.Contains(size);
        if (!ModelState.IsValid || !hasValidSize || from is null || to is null || to < from)
        {
            ModelState.AddModelError(string.Empty, "Choose a size and an end date on or after the start date.");
            _view.Screen = "product";
            _view.Product = suit;
            _view.Selection = _view.Selection with
            {
                Slug = suit.Slug,
                Size = hasValidSize ? size! : "S",
                From = from ?? _view.Selection.From,
                To = to ?? _view.Selection.To
            };
            return View("Product", _view);
        }

        WriteRental(CartKey, new(suit.Slug, size!, from.Value, to.Value));
        return Redirect("/checkout/details");
    }

    [HttpPost("checkout/details", Name = "Delivery")]
    public IActionResult Delivery() =>
        ReadRental(CartKey) is null ? Redirect("/#collection") : Redirect("/checkout/payment");

    [HttpPost("checkout/payment", Name = "Pay")]
    public IActionResult Pay()
    {
        if (ReadRental(CartKey) is not { } rental)
            return Redirect("/#collection");

        WriteRental(BookingKey, rental);
        HttpContext.Session.Remove(CartKey);
        return Redirect("/checkout/complete");
    }

    [HttpPost("signin", Name = "SignInDemoAccount")]
    [HttpPost("signup", Name = "SignUpDemoAccount")]
    public IActionResult DemoAccount() => Redirect("/account");

    private IActionResult ShowSuit(string? slug, string viewName)
    {
        if (FindSuit(slug) is not { } suit)
            return NotFound();

        _view.Product = suit;
        var cart = ReadRental(CartKey);
        _view.Selection = cart?.Slug == suit.Slug ? cart : _view.Selection with { Slug = suit.Slug };
        return View(viewName, _view);
    }

    private IActionResult ShowCheckout(string? step)
    {
        if (step is not (null or "details" or "payment" or "complete"))
            return NotFound();

        var rental = ReadRental(step == "complete" ? BookingKey : CartKey);
        if (rental is null)
            return Redirect("/#collection");

        LoadRental(rental);
        return View("Checkout", _view);
    }

    private IActionResult ShowAccount()
    {
        var booking = ReadRental(BookingKey);
        _view.HasPreviousBooking = booking is not null;
        LoadRental(booking ?? new(SuitUpViewModel.Suits[1].Slug, "M", new(2026, 6, 12), new(2026, 6, 15)));
        return View("Account", _view);
    }

    private static Suit? FindSuit(string? slug) =>
        SuitUpViewModel.Suits.FirstOrDefault(suit => suit.Slug == slug);

    private Rental? ReadRental(string key) =>
        HttpContext.Session.GetString(key) is { } json ? JsonSerializer.Deserialize<Rental>(json) : null;

    private void WriteRental(string key, Rental rental) =>
        HttpContext.Session.SetString(key, JsonSerializer.Serialize(rental));

    private void LoadRental(Rental rental)
    {
        _view.Selection = rental;
        _view.Product = FindSuit(rental.Slug)!;
    }
}

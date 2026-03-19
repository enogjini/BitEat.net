using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RestaurantAPI.Data;
using RestaurantAPI.Models;
using System.Text.Json;

namespace RestaurantAPI.Pages;

public class RezervimeModel : PageModel
{
    public CurrentUser? CurrentUser { get; private set; }

    public List<Reservation> Reservations { get; private set; } = new();

    [BindProperty]
    public Reservation NewReservation { get; set; } = new Reservation { Date = DateTime.Today };

    public IActionResult OnGet()
    {
        if (!LoadCurrentUser())
        {
            return RedirectToPage("/Index");
        }

        LoadReservations();
        return Page();
    }

    public IActionResult OnPost()
    {
        if (!LoadCurrentUser())
        {
            return RedirectToPage("/Index");
        }

        if (!ModelState.IsValid)
        {
            LoadReservations();
            return Page();
        }

        NewReservation.Id = DummyData.Reservations.Any() ? DummyData.Reservations.Max(r => r.Id) + 1 : 1;
        DummyData.Reservations.Add(NewReservation);

        NewReservation = new Reservation { Date = DateTime.Today };

        LoadReservations();
        return Page();
    }

    private bool LoadCurrentUser()
    {
        var json = HttpContext.Session.GetString("CurrentUser");
        if (string.IsNullOrEmpty(json))
        {
            return false;
        }

        CurrentUser = JsonSerializer.Deserialize<CurrentUser>(json);
        return CurrentUser != null;
    }

    private void LoadReservations()
    {
        Reservations = DummyData.Reservations.OrderBy(r => r.Date).ToList();
    }
}

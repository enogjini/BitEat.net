using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RestaurantAPI.Data;
using RestaurantAPI.Models;
using System.Text.Json;

namespace RestaurantAPI.Pages;

public class TablesModel : PageModel
{
    public List<Table> Tables { get; private set; } = new();

    public IActionResult OnGet()
    {
        if (!IsAdmin())
        {
            return RedirectToPage("/Index");
        }

        DummyData.SyncTableOccupancy();
        Tables = DummyData.Tables.OrderBy(t => t.Number).ToList();
        return Page();
    }

    private bool IsAdmin()
    {
        var json = HttpContext.Session.GetString("CurrentUser");
        if (string.IsNullOrEmpty(json)) return false;
        var user = JsonSerializer.Deserialize<CurrentUser>(json);
        return user?.Role == "admin";
    }
}

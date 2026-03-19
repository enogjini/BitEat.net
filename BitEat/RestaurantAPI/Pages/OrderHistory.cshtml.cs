using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RestaurantAPI.Data;
using RestaurantAPI.Models;
using System.Text.Json;

namespace RestaurantAPI.Pages;

public class OrderHistoryModel : PageModel
{
    [BindProperty]
    public int OrderId { get; set; }

    [BindProperty]
    public string? Action { get; set; }

    public List<Order> Orders { get; private set; } = new();

    public IActionResult OnGet()
    {
        if (!IsAuthorized())
        {
            return RedirectToPage("/Index");
        }

        Orders = DummyData.Orders.OrderByDescending(o => o.CreatedAt).ToList();
        return Page();
    }

    public IActionResult OnPost()
    {
        if (!IsAuthorized())
        {
            return RedirectToPage("/Index");
        }

        if (Action == "markPaid")
        {
            var order = DummyData.Orders.FirstOrDefault(o => o.Id == OrderId);
            if (order != null && order.Status != "Paid")
            {
                order.Status = "Paid";
                order.PaidAt = DateTime.Now;
                MarkTableFree(order.TableNumber);
                DummyData.SyncTableOccupancy();
            }
        }

        Orders = DummyData.Orders.OrderByDescending(o => o.CreatedAt).ToList();
        return Page();
    }

    private bool IsAuthorized()
    {
        var json = HttpContext.Session.GetString("CurrentUser");
        if (string.IsNullOrEmpty(json)) return false;
        var user = JsonSerializer.Deserialize<CurrentUser>(json);
        return user?.Role is "admin" or "menaxher";
    }

    private void MarkTableFree(int tableNumber)
    {
        var table = DummyData.Tables.FirstOrDefault(t => t.Number == tableNumber);
        if (table != null)
        {
            table.IsOccupied = false;
        }
    }
}

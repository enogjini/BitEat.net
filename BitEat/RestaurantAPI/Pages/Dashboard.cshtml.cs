using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RestaurantAPI.Data;
using RestaurantAPI.Models;
using System.Text.Json;

namespace RestaurantAPI.Pages;

public class DashboardModel : PageModel
{
    public CurrentUser? CurrentUser { get; private set; }

    public int TotalOrders { get; private set; }
    public decimal TotalRevenue { get; private set; }
    public int TotalReservations { get; private set; }
    public int OpenTables { get; private set; }

    public List<string> ChartLabels { get; private set; } = new();
    public List<decimal> RevenueSeries { get; private set; } = new();
    public List<int> OrdersSeries { get; private set; } = new();
    public List<TopItem> TopItems { get; private set; } = new();

    public bool IsManager => CurrentUser?.Role == "menaxher";

    public IActionResult OnGet()
    {
        var user = GetLoggedInUser();
        if (user == null)
        {
            return RedirectToPage("/Index");
        }

        CurrentUser = user;

        DummyData.SyncTableOccupancy();

        TotalOrders = DummyData.Orders.Count;
        TotalRevenue = DummyData.Orders.Sum(o => o.Total);
        TotalReservations = DummyData.Reservations.Count;
        OpenTables = DummyData.Tables.Count(t => !t.IsOccupied);

        if (IsManager)
        {
            BuildManagerStats();
        }

        return Page();
    }

    private void BuildManagerStats()
    {
        var now = DateTime.Today;
        var last7Days = Enumerable.Range(0, 7).Select(days => now.AddDays(-days)).ToList();

        var paidOrders = DummyData.Orders.Where(o => o.Status == "Paid").ToList();

        ChartLabels = last7Days.Select(d => d.ToString("MM/dd")).Reverse().ToList();
        RevenueSeries = last7Days.Select(date => paidOrders
            .Where(o => o.PaidAt.HasValue && o.PaidAt.Value.Date == date)
            .Sum(o => o.Total))
            .Reverse()
            .ToList();

        OrdersSeries = last7Days.Select(date => paidOrders
            .Count(o => o.PaidAt.HasValue && o.PaidAt.Value.Date == date))
            .Reverse()
            .ToList();

        TopItems = paidOrders
            .SelectMany(o => o.Items)
            .GroupBy(i => i.MenuItemName)
            .Select(g => new TopItem { Name = g.Key, Quantity = g.Sum(i => i.Quantity) })
            .OrderByDescending(i => i.Quantity)
            .Take(5)
            .ToList();
    }

    private CurrentUser? GetLoggedInUser()
    {
        var json = HttpContext.Session.GetString("CurrentUser");
        return string.IsNullOrEmpty(json) ? null : JsonSerializer.Deserialize<CurrentUser>(json);
    }

    public class TopItem
    {
        public string Name { get; set; } = string.Empty;
        public int Quantity { get; set; }
    }
}

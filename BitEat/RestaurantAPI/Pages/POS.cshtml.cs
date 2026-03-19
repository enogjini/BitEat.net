using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RestaurantAPI.Data;
using RestaurantAPI.Models;
using System.Text.Json;

namespace RestaurantAPI.Pages;

public class POSModel : PageModel
{
    private const string CartSessionKey = "Cart";

    public CurrentUser? CurrentUser { get; private set; }

    public List<MenuItem> Menu { get; private set; } = new();

    public List<Table> Tables { get; private set; } = new();

    public List<(MenuItem Item, int Count)> CartItems { get; private set; } = new();

    public decimal CartTotal { get; private set; }

    [BindProperty]
    public int ItemId { get; set; }

    [BindProperty]
    public string? Action { get; set; }

    [BindProperty]
    public int SelectedTableNumber { get; set; }

    public IActionResult OnGet()
    {
        if (!LoadCurrentUser())
        {
            return RedirectToPage("/Index");
        }

        DummyData.SyncTableOccupancy();

        Menu = DummyData.Menu;
        Tables = DummyData.Tables;

        if (SelectedTableNumber == 0 && Tables.Any())
        {
            SelectedTableNumber = Tables.First().Number;
        }

        UpdateTableOccupancy();
        LoadCart();
        return Page();
    }

    public IActionResult OnPost()
    {
        if (!LoadCurrentUser())
        {
            return RedirectToPage("/Index");
        }

        DummyData.SyncTableOccupancy();

        Menu = DummyData.Menu;
        Tables = DummyData.Tables;

        var cart = GetCart();

        if (Action == "add")
        {
            if (Menu.FirstOrDefault(m => m.Id == ItemId) is { } item)
            {
                cart.Add(item.Id);
            }
        }
        else if (Action == "clear")
        {
            cart.Clear();
        }
        else if (Action == "checkout")
        {
            if (cart.Any())
            {
                CreateOrder(cart);
                cart.Clear();
            }
        }

        SaveCart(cart);
        UpdateTableOccupancy();
        LoadCart();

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

    private void CreateOrder(List<int> cart)
    {
        var orderItems = cart
            .GroupBy(id => id)
            .Select(g =>
            {
                var menuItem = Menu.FirstOrDefault(m => m.Id == g.Key)!;
                return new OrderItem
                {
                    MenuItemId = menuItem.Id,
                    MenuItemName = menuItem.Name,
                    UnitPrice = menuItem.Price,
                    Quantity = g.Count()
                };
            })
            .ToList();

        var order = new Order
        {
            Id = DummyData.Orders.Any() ? DummyData.Orders.Max(o => o.Id) + 1 : 1,
            CreatedBy = CurrentUser?.Name ?? "Unknown",
            TableNumber = SelectedTableNumber,
            CreatedAt = DateTime.Now,
            PaidAt = null,
            Items = orderItems,
            Status = "Open"
        };

        DummyData.Orders.Add(order);
        MarkTableOccupied(SelectedTableNumber, true);
    }

    private List<int> GetCart()
    {
        var json = HttpContext.Session.GetString(CartSessionKey);
        return string.IsNullOrEmpty(json)
            ? new List<int>()
            : JsonSerializer.Deserialize<List<int>>(json) ?? new List<int>();
    }

    private void SaveCart(List<int> cart)
    {
        HttpContext.Session.SetString(CartSessionKey, JsonSerializer.Serialize(cart));
    }

    private void LoadCart()
    {
        var cart = GetCart();
        CartItems = Menu
            .Where(m => cart.Contains(m.Id))
            .Select(m => (Item: m, Count: cart.Count(id => id == m.Id)))
            .ToList();
        CartTotal = CartItems.Sum(c => c.Item.Price * c.Count);
    }

    private void UpdateTableOccupancy()
    {
        var occupiedTables = DummyData.Orders
            .Where(o => o.Status == "Paid")
            .Select(o => o.TableNumber)
            .Distinct()
            .ToHashSet();

        foreach (var table in Tables)
        {
            table.IsOccupied = occupiedTables.Contains(table.Number);
        }
    }

    private void MarkTableOccupied(int tableNumber, bool occupied)
    {
        var table = Tables.FirstOrDefault(t => t.Number == tableNumber);
        if (table != null)
        {
            table.IsOccupied = occupied;
        }
    }
}

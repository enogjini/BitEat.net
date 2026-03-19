using System.Collections.Generic;
using RestaurantAPI.Models;

namespace RestaurantAPI.Data;

public static class DummyData
{
    public static readonly List<User> Users = new()
    {
        new User { Id = 1, Username = "admin", Password = "admin123", Role = "admin", DisplayName = "Administrator" },
        new User { Id = 2, Username = "menaxher", Password = "menaxher123", Role = "menaxher", DisplayName = "Menaxher" }
    };

    public static readonly List<Employee> Employees = new()
    {
        new Employee { Id = 1, Name = "Arjan Kola", Role = "kamarier", Password = "123" },
        new Employee { Id = 2, Name = "Blerta Rama", Role = "kamarier", Password = "123" },
        new Employee { Id = 3, Name = "Klajdi Dushi", Role = "kamarier", Password = "123" }
    };

    public static readonly List<MenuItem> Menu = new()
    {
        new MenuItem { Id = 1, Name = "Pasta", Price = 12.50m },
        new MenuItem { Id = 2, Name = "Burger", Price = 9.99m },
        new MenuItem { Id = 3, Name = "Salad", Price = 8.50m }
    };

    public static readonly List<Table> Tables = new()
    {
        new Table { Number = 1, Capacity = 4, IsOccupied = false },
        new Table { Number = 2, Capacity = 4, IsOccupied = false },
        new Table { Number = 3, Capacity = 6, IsOccupied = false }
    };

    public static readonly List<Order> Orders = new()
    {
        new Order
        {
            Id = 1,
            CreatedBy = "Arjan Kola",
            TableNumber = 1,
            CreatedAt = DateTime.Today.AddHours(-2),
            Status = "Paid",
            PaidAt = DateTime.Today.AddHours(-1),
            Items = new List<OrderItem>
            {
                new OrderItem { MenuItemId = 1, MenuItemName = "Pasta", UnitPrice = 12.50m, Quantity = 2 },
                new OrderItem { MenuItemId = 3, MenuItemName = "Salad", UnitPrice = 8.50m, Quantity = 1 }
            }
        },
        new Order
        {
            Id = 2,
            CreatedBy = "Blerta Rama",
            TableNumber = 2,
            CreatedAt = DateTime.Today.AddHours(-1),
            Status = "Open",
            Items = new List<OrderItem>
            {
                new OrderItem { MenuItemId = 2, MenuItemName = "Burger", UnitPrice = 9.99m, Quantity = 2 }
            }
        }
    };

    public static readonly List<Reservation> Reservations = new()
    {
        new Reservation { Id = 1, CustomerName = "Arben", Date = DateTime.Today.AddDays(1), PartySize = 4 },
        new Reservation { Id = 2, CustomerName = "Elira", Date = DateTime.Today.AddDays(2), PartySize = 2 }
    };

    public static void SyncTableOccupancy()
    {
        var occupied = Orders
            .Where(o => o.Status == "Open")
            .Select(o => o.TableNumber)
            .ToHashSet();

        foreach (var table in Tables)
        {
            table.IsOccupied = occupied.Contains(table.Number);
        }
    }
}

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RestaurantAPI.Data;
using RestaurantAPI.Infrastructure;
using RestaurantAPI.Models;

namespace RestaurantAPI.Pages;

public class IndexModel : PageModel
{
    [BindProperty]
    public string Role { get; set; } = "admin";

    [BindProperty]
    public string Username { get; set; } = string.Empty;

    [BindProperty]
    public string Password { get; set; } = string.Empty;

    [BindProperty]
    public int SelectedEmployeeId { get; set; }

    public List<SelectListItem> Roles { get; } = new()
    {
        new SelectListItem("Administrator", "admin"),
        new SelectListItem("Menaxher", "menaxher"),
        new SelectListItem("Kamarier", "kamarier")
    };

    public List<Employee> Employees { get; private set; } = new();

    public string? ErrorMessage { get; private set; }

    public void OnGet()
    {
        LoadEmployees();
    }

    public IActionResult OnPost()
    {
        LoadEmployees();

        if (Role == "kamarier")
        {
            var emp = DummyData.Employees.FirstOrDefault(e => e.Id == SelectedEmployeeId && e.Password == Password);
            if (emp == null)
            {
                ErrorMessage = "Emri i përdoruesit ose fjalëkalimi është i gabuar.";
                return Page();
            }

            HttpContext.Session.SetCurrentUser(new { Id = emp.Id, Name = emp.Name, Role = emp.Role });
            return RedirectToPage("/POS");
        }

        var user = DummyData.Users.FirstOrDefault(u => u.Username == Username && u.Password == Password && u.Role == Role);
        if (user == null)
        {
            ErrorMessage = "Emri i përdoruesit ose fjalëkalimi është i gabuar.";
            return Page();
        }

        HttpContext.Session.SetCurrentUser(new { Id = user.Id, Name = user.DisplayName, Role = user.Role });
        return RedirectToPage("/Dashboard");
    }

    private void LoadEmployees()
    {
        Employees = DummyData.Employees
            .Where(e => e.Role == "kamarier")
            .ToList();
    }
}

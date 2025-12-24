using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using razor_pizza.Models;
using razor_pizza.Services;

namespace razor_pizza.Pages.Pizzas;

public class CreateModel : PageModel
{
    private readonly PizzaService _service;
    [BindProperty]
    public Pizza Pizza { get; set; } = new();

    public CreateModel(PizzaService service)
    {
        _service = service;
    }

    public void OnGet()
    {
    }

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid) return Page();
        _service.Add(Pizza);
        return RedirectToPage("Index");
    }
}

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using razor_pizza.Models;
using razor_pizza.Services;

namespace razor_pizza.Pages.Pizzas;

public class EditModel : PageModel
{
    private readonly PizzaService _service;

    [BindProperty]
    public Pizza Pizza { get; set; } = new();

    public EditModel(PizzaService service)
    {
        _service = service;
    }

    public IActionResult OnGet(int id)
    {
        var pizza = _service.GetById(id);
        if (pizza == null) return NotFound();
        Pizza = pizza;
        return Page();
    }

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid) return Page();
        var updated = _service.Update(Pizza);
        if (!updated) return NotFound();
        return RedirectToPage("Index");
    }
}

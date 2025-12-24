using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using razor_pizza.Models;
using razor_pizza.Services;

namespace razor_pizza.Pages.Pizzas;

public class IndexModel : PageModel
{
    private readonly PizzaService _service;
    public IEnumerable<Pizza> Pizzas { get; set; } = Enumerable.Empty<Pizza>();

    public IndexModel(PizzaService service)
    {
        _service = service;
    }

    public void OnGet()
    {
        Pizzas = _service.GetAll();
    }

    public IActionResult OnPostDelete(int id)
    {
        _service.Delete(id);
        return RedirectToPage();
    }
}

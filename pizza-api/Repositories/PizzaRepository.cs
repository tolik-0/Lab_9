using pizza_api.Models;

namespace pizza_api.Repositories
{
    public class PizzaRepository
    {
        private readonly List<Pizza> _pizzas = new()
        {
            new Pizza { Id = 1, Name = "Margherita", Price = 150, IsAvailable = true },
            new Pizza { Id = 2, Name = "Pepperoni", Price = 180, IsAvailable = true }
        };

        public IEnumerable<Pizza> GetAll() => _pizzas;
        public Pizza? Get(int id) => _pizzas.FirstOrDefault(p => p.Id == id);

        public Pizza Add(Pizza pizza)
        {
            pizza.Id = _pizzas.Any() ? _pizzas.Max(p => p.Id) + 1 : 1;
            _pizzas.Add(pizza);
            return pizza;
        }

        public bool Update(int id, Pizza pizza)
        {
            var existing = Get(id);
            if (existing == null) return false;
            existing.Name = pizza.Name;
            existing.Price = pizza.Price;
            existing.IsAvailable = pizza.IsAvailable;
            return true;
        }

        public bool Delete(int id)
        {
            var existing = Get(id);
            if (existing == null) return false;
            _pizzas.Remove(existing);
            return true;
        }
    }
}

using razor_pizza.Models;

namespace razor_pizza.Services
{
    public class PizzaService
    {
        private readonly List<Pizza> _pizzas = new()
        {
            new Pizza { Id = 1, Name = "Маргарита", Price = 150, IsAvailable = true },
            new Pizza { Id = 2, Name = "Пепероні", Price = 180, IsAvailable = true },
            new Pizza { Id = 3, Name = "Вегетаріанська", Price = 170, IsAvailable = false }
        };

        public IEnumerable<Pizza> GetAll() => _pizzas;

        public Pizza? GetById(int id) => _pizzas.FirstOrDefault(p => p.Id == id);

        public void Add(Pizza pizza)
        {
            pizza.Id = _pizzas.Any() ? _pizzas.Max(p => p.Id) + 1 : 1;
            _pizzas.Add(pizza);
        }

        public bool Update(Pizza pizza)
        {
            var existing = GetById(pizza.Id);
            if (existing == null) return false;
            existing.Name = pizza.Name;
            existing.Price = pizza.Price;
            existing.IsAvailable = pizza.IsAvailable;
            return true;
        }

        public bool Delete(int id)
        {
            var existing = GetById(id);
            if (existing == null) return false;
            _pizzas.Remove(existing);
            return true;
        }
    }
}

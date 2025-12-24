# Lab 9 – ASP.NET Core (Razor Pages + Web API)

Потрібен .NET SDK 8.0+. Перед запуском проєкту виконайте `dotnet restore` у відповідній теці.

## 1) razor-pizza (Razor Pages)
- Файли: `razor-pizza.csproj`, `Program.cs`, `Models/Pizza.cs`, `Services/PizzaService.cs`, сторінки в `Pages/`.
- Сторінки:
  - `/` — привітання і лінк на список
  - `/Pizzas/Index` — список піц
  - `/Pizzas/Create` — форма додавання
- Запуск:
  ```bash
  cd Lab_9/razor-pizza
  dotnet restore
  dotnet run
  ```
- Перегляд: http://localhost:5000 (або показаний у консолі порт).

## 2) pizza-api (Web API)
- Файли: `pizza-api.csproj`, `Program.cs`, `Models/Pizza.cs`, `Repositories/PizzaRepository.cs`, `Controllers/PizzasController.cs`.
- CRUD ендпоінти:
  - `GET /api/pizzas`
  - `GET /api/pizzas/{id}`
  - `POST /api/pizzas`
  - `PUT /api/pizzas/{id}`
  - `DELETE /api/pizzas/{id}`
- Запуск:
  ```bash
  cd Lab_9/pizza-api
  dotnet restore
  dotnet run
  ```
- Тест: curl/Postman/браузер (Swagger не додано).

## Команди
- Встановити пакети: `dotnet restore`
- Запустити: `dotnet run`
- Збірка: `dotnet build`
- Зупинка: `Ctrl+C`

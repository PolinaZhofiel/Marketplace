# Marketplace

Навчальний проєкт з дисципліни «Розробка клієнт-серверних програм».

Варіант 3 — Платформа оголошень (marketplace).

## Технології

- C#
- ASP.NET Core Web API
- .NET 10
- Entity Framework Core
- SQLite

## Структура проєкту

- Controllers — контролери Web API.
- Services — сервісний шар.
- Repositories — шар доступу до даних.
- Models — моделі даних.
- Data — контекст бази даних.
- Migrations — міграції бази даних.

## Запуск проєкту

Перейти до папки Marketplace.Api:

```powershell
cd Marketplace.Api
dotnet restore
```

Встановити dotnet-ef, якщо він ще не встановлений:

```powershell
dotnet tool install --global dotnet-ef --version 10.0.16
```

Створити базу даних та запустити застосунок:

```powershell
dotnet ef database update
dotnet run --launch-profile http
```

## Доступні endpoints

- GET /health — перевірка стану застосунку.
- GET /api/listings — отримання списку оголошень.

## ER-діаграма

```mermaid
erDiagram
    Users ||--o{ Listings : publishes
    Categories ||--o{ Listings : contains

    Users {
        int Id PK
        string Name
        string Email
        string Role
    }

    Categories {
        int Id PK
        string Name
    }

    Listings {
        int Id PK
        string Title
        string Description
        decimal Price
        string Status
        int UserId FK
        int CategoryId FK
    }
```
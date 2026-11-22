# OlomShop MVC (`olomshop-mvc`)

A server-rendered e-commerce storefront and product management web application built with **.NET 11.0 (`net11.0`)**, **C# 15**, **ASP.NET Core MVC**, **Entity Framework Core**, and **SQLite**.

## Overview

**OlomShop MVC** demonstrates clean **Model-View-Controller (MVC)** architecture on .NET 11.0 with full **CRUD (Create, Read, Update, Delete)** persistence backed by SQLite and Entity Framework Core migrations.

## Tech Stack

- **Target Framework:** .NET 11.0 (`net11.0`) / C# 15
- **Web Framework:** ASP.NET Core MVC
- **ORM & Database:** Entity Framework Core + SQLite
- **Frontend:** Razor Views (`.cshtml`), Bootstrap, Client/Server-Side Data Annotations Validation

## Features

- **Product Management (Full CRUD):**
  - **Create:** Add new products with model validation and anti-forgery token protection.
  - **Read:** Browse all products (`Index`) and inspect product details (`Details`) using `AsNoTracking()` queries.
  - **Update:** Edit existing product records (`Edit`) with concurrency handling.
  - **Delete:** Two-step confirmation workflow (`Delete` / `DeleteConfirmed`) to safely remove records.
- **EF Core Migrations:** Code-first schema management for SQLite (`olomshop.db`).
- **Security Best Practices:** Uses `[ValidateAntiForgeryToken]` on `POST` actions and `[Bind]` attributes to guard against over-posting.

## Project Structure

```text
olomshop-mvc/
├── Controllers/
│   └── ProductsController.cs   # Handles HTTP requests and CRUD actions
├── Data/
│   └── OlomShopDbContext.cs    # EF Core DbContext configuration
├── Migrations/                 # EF Core database schema migrations
├── Models/
│   └── Product.cs              # Product entity and validation rules
├── Views/
│   └── Products/               # Razor views (Index, Details, Create, Edit, Delete)
├── appsettings.json            # SQLite connection string configuration
└── Program.cs                  # Service registration and middleware pipeline
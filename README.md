# HorrorOnline

A web platform for reading and publishing horror short stories, built with **ASP.NET Core MVC (.NET 9)**, **Entity Framework Core** and **SQL Server**.

**Live demo:** [horroronline-e4dadscyhggwf2g3.spaincentral-01.azurewebsites.net](https://horroronline-e4dadscyhggwf2g3.spaincentral-01.azurewebsites.net/) — hosted on Azure; it may take ~60 seconds to wake up on the first visit.

Personal project built to consolidate the ASP.NET Core stack, clean separation of concerns and automated testing after 14 years working mainly with C# and Unity.

## Features

- Browse and read stories, with detail pages for each story and its author.
- Search stories by title.
- Publish new stories with tags (authenticated users); server-side validation and antiforgery protection.
- Browse the tag list and stories filtered by tag.
- User registration and login with ASP.NET Core Identity and role management.
- Layered solution with repository and service abstractions.

## Architecture

```text
HorrorOnlineSolution.sln
├── HorrorOnline.Core            Domain entities, DTOs, repository/service contracts and service implementations
├── HorrorOnline.Infrastructure  EF Core DbContext, repositories, migrations and SQL Server configuration
├── HorrorOnline.UI              ASP.NET Core MVC controllers, Razor views, Identity and DI composition root
├── HorrorOnline.ServiceTest     Unit tests (xUnit, Moq, AutoFixture, FluentAssertions)
└── IntegrationTests             WebApplicationFactory + in-memory EF Core + HTML assertions
```

## Tech stack

- .NET 9 / C# 13
- ASP.NET Core MVC, Razor views
- ASP.NET Core Identity (users, roles, authorization)
- Entity Framework Core 9 + SQL Server (migrations included)
- xUnit, Moq, AutoFixture, FluentAssertions
- Microsoft.AspNetCore.Mvc.Testing, EF Core InMemory, HtmlAgilityPack + Fizzler

## Getting started

### Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/download)
- SQL Server (LocalDB, Express, Developer, or any accessible SQL Server / Azure SQL instance)
- `dotnet-ef` tool: `dotnet tool install --global dotnet-ef`

### Run locally

```bash
git clone https://github.com/ArturoFBC/HorrorOnlineSolution.git
cd HorrorOnlineSolution

# Set your connection string in HorrorOnline.UI/appsettings.json
# (or use dotnet user-secrets) under ConnectionStrings:DefaultConnection.

dotnet restore
dotnet ef database update --project HorrorOnline.Infrastructure --startup-project HorrorOnline.UI
dotnet run --project HorrorOnline.UI
```

Then open the URL shown in the console.

### Run the tests

```bash
dotnet test
```

## Notes

- The connection string in `appsettings.json` expects an accessible SQL Server database; replace it with your own before running the migrations.
- No license has been added to this repository; all rights reserved.

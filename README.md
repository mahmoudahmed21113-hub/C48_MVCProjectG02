# C48_MVCProjectG02 — Route Academy Session 2 (MVC)

ASP.NET Core MVC Gym Management System demo built following **Session 2 – MVC** (Models, DbContext, Fluent API Configurations, Razor Views, Plan Module Index, `_Layout`, `_ViewStart`, and `_ViewImports`).

## Project Structure

- `Entities/` — `BaseEntity`, `Address`, `GymUser`, `Member`, `Trainer`, `Plan`, `Membership`, `Session`
- `Entities/Enums/` — `Gender`, `Specialties`
- `Contexts/` — `GymDbContext` (`GymDbG02` SQL Server database)
- `Configurations/` — `GymUserConfigurations<T>`, `MemberConfigurations`, `TrainerConfigurations`, `PlanConfigurations`, `SessionConfigurations`, `MembershipConfigurations`
- `Controllers/` — `HomeController`, `PlanController` (`Index`, `IndexTest`)
- `Views/` — `_ViewImports.cshtml`, `_ViewStart.cshtml`, `Shared/_Layout.cshtml`, `Home/Index.cshtml`, `Plan/Index.cshtml`, `Plan/IndexTest.cshtml`
- `wwwroot/css/route.css` — Route Gym Management layout styles

## How to Run Locally (Visual Studio / VS Code)

1. Restore packages & build:
   ```bash
   dotnet restore
   dotnet build
   ```
2. Create & apply the initial EF Core migration (requires local SQL Server):
   - **Visual Studio (Package Manager Console):**
     ```powershell
     Add-Migration "InitialCreate"
     Update-Database
     ```
   - **VS Code / CLI:**
     ```bash
     dotnet ef migrations add InitialCreate
     dotnet ef database update
     ```
3. Run the application:
   ```bash
   dotnet run --project C48_MVCProjectG02
   ```
   Then open `/Plan` to view the Plans page or `/Plan/IndexTest` for the Razor syntax test view.

> Note: The CSS in `wwwroot/css/route.css` is recreated to match the layout classes shown in Session 2. You can replace `wwwroot/` assets directly with the official front-end repo if desired:
> https://github.com/ranahatem24/C48GYM-System-FrontRepo.git

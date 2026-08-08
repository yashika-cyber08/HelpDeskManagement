# HelpDeskManagement

Help Desk Ticket Management System built using ASP.NET Core Web API, ASP.NET Core MVC,
Entity Framework Core, SQL Server, xUnit, Moq and GitHub.

## Projects
- **HelpDesk.Api** — REST API with Repository Pattern and EF Core
- **HelpDesk.Mvc** — MVC front-end consuming the API
- **HelpDesk.Tests** — xUnit + Moq unit tests

## Setup
1. Update the connection string in `HelpDesk.Api/appsettings.json`
2. Run `Update-Database` from Package Manager Console (default project: HelpDesk.Api)
3. Set both HelpDesk.Api and HelpDesk.Mvc as startup projects
4. Press F5

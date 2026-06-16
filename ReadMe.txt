Brewery API Project

Features:
- ASP.NET Core Web API
- JWT Authentication
- API Versioning
- External API integration (OpenBreweryDB)
- SQLite Database using EF Core
- Caching & Logging
- Search, Sort & Autocomplete

How to Run:
1. Open project in Visual Studio / VS Code
2. Run:
   dotnet restore
   dotnet ef database update
   dotnet run

3. Open Swagger:
   http://localhost:5122/swagger

Login:
POST /api/Auth/login
username: admin
password: password
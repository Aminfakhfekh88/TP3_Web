# TP3_Web — LocationVoitures API

ASP.NET Core Web API (.NET 10) with Entity Framework Core, SQL Server LocalDB, Repository Pattern, Swagger/OpenAPI, Postman Collection, and a React frontend (`ReactApp`).

## Prerequisites
- .NET 10 SDK
- SQL Server LocalDB (`(localdb)\mssqllocaldb`)
- Node.js & npm (for `ReactApp`)

## Database Setup
Apply EF Core migrations to create/update the LocalDB database (`TP3_WebDb`):
```powershell
dotnet ef database update
```

## Running the API
```powershell
dotnet run
```
- **API Base URL**: `http://localhost:5156`
- **Swagger UI**: `http://localhost:5156/swagger`

## Postman Collection
Import `LocationVoitures_API.postman_collection.json` into Postman. The collection uses `{{baseUrl}}` set to `http://localhost:5156` and includes `01 Categories` and `02 Voitures` folders with automated `pm.test` assertions.

## Running the React App
```powershell
cd ReactApp
npm install
npm run dev
```

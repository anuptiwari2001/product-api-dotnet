# Mango Restaurant

Mango Restaurant is a .NET 10 solution containing an ASP.NET Core MVC web application, identity service, and product management API.

## Projects

- **Mango.Web** — MVC frontend. Runs at `https://localhost:7063` (or `http://localhost:5083`).
- **Mango.Services.Identity** — Duende IdentityServer and ASP.NET Identity account service. Runs at `https://localhost:7187` (or `http://localhost:5193`).
- **Mango.Services.ProductAPI** — REST API backed by SQL Server. Runs at `https://localhost:7132` (or `http://localhost:5095`). Swagger UI is available at `https://localhost:7132/swagger` in Development.
- **Mango.Services.ShoppingCartApi** — Cart API backed by SQL Server. Runs at `https://localhost:7246` (or `http://localhost:5233`). Swagger UI is available at `https://localhost:7246/swagger` in Development.

## Requirements

- .NET 10 SDK
- SQL Server

## Configuration

Set each database-backed service's `ConnectionStrings:DefaultConnection` to a SQL Server connection string for your environment. Identity, Product API, and Shopping Cart API have local development defaults. Override a setting with the `ConnectionStrings__DefaultConnection` environment variable rather than committing credentials. The identity service creates its ASP.NET Identity schema on first run.

The web project reads the `ProductAPI`, `ShoppingCartAPI`, and `IdentityAPI` URLs from `Mango.Web/appsettings.json`. The Shopping Cart API reads `ServiceUrls:ProductAPI` and `IdentityServer:Authority`. Set `IdentityServer:Clients:ServiceSecret` through user secrets or an environment variable to enable the client-credentials client; it is required outside Development. For production, configure `IdentityServer:SigningCertificate:Path` and `IdentityServer:SigningCertificate:Password` using environment variables or a secret store; the developer signing credential is used only in Development.

## Build

From the solution root:

```powershell
dotnet restore MangoRestaurant.slnx
dotnet build MangoRestaurant.slnx
```

## Run locally

### Visual Studio

Select the **Mango Full Stack** launch profile from the solution's startup-profile dropdown, then press **F5**. This starts the identity service, Product API, Shopping Cart API, and web application. If the profile isn't available, enable multi-project launch profiles in Visual Studio's Preview Features settings and reopen the solution.

### Command line

Start the identity service, API, and web application in separate terminals:

```powershell
dotnet run --project Mango.Services.Identity/Mango.Services.Identity.csproj --launch-profile https
dotnet run --project Mango.Web/Mango.Web.csproj --launch-profile https
dotnet run --project Mango.Services.ProductAPI/Mango.Services.ProductAPI.csproj --launch-profile https
dotnet run --project Mango.Services.ShoppingCartApi/Mango.Services.ShoppingCartApi.csproj --launch-profile https
```

Open the identity service at [https://localhost:7187](https://localhost:7187), the web application at [https://localhost:7063](https://localhost:7063), Product API Swagger at [https://localhost:7132/swagger](https://localhost:7132/swagger), and Shopping Cart API Swagger at [https://localhost:7246/swagger](https://localhost:7246/swagger). Trust the ASP.NET Core HTTPS development certificate if your browser reports that it is not trusted.

## Product API endpoints

| Method | Endpoint | Description |
| --- | --- | --- |
| `GET` | `/api/products` | List products. |
| `GET` | `/api/products/{id}` | Get a product by ID. |
| `POST` | `/api/products` | Create a product. |
| `PUT` | `/api/products` | Update a product. |
| `DELETE` | `/api/products/{id}` | Delete a product. |

## Shopping Cart API endpoints

All cart endpoints require an authenticated bearer token with the `mango` scope.

| Method | Endpoint | Description |
| --- | --- | --- |
| `GET` | `/api/cart/GetCart/{userId}` | Load the signed-in user's cart. |
| `POST` | `/api/cart/AddCart` | Add products to the signed-in user's cart. |
| `POST` | `/api/cart/UpdateCart` | Add/update cart products. |
| `DELETE` | `/api/cart/RemoveCart/{cartDetailsId}` | Decrement or remove a cart item. |
| `DELETE` | `/api/cart/ClearCart/{userId}` | Clear the signed-in user's cart. |

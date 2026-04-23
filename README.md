# Product Management API - Clean Architecture

A scalable, production-ready RESTful API for Product management built with .NET 10 (compatible with .NET 8) following Clean Architecture principles.

## Tech Stack
- **Framework:** .NET 10 (ASP.NET Core Web API)
- **Persistence:** Entity Framework Core (SQL Server)
- **Auth:** JWT (Access + Refresh Tokens), ASP.NET Core Identity
- **Validation:** FluentValidation
- **Mapping:** AutoMapper
- **Logging:** Serilog
- **Documentation:** Swagger (OpenAPI) with Versioning
- **Testing:** xUnit, Moq, WebApplicationFactory
- **Containerization:** Docker & Docker Compose

## Architecture Layers
- **Domain:** Entities, Enums, Exceptions, and Common models.
- **Application:** Interfaces, DTOs, Services, Mappings, and Validators.
- **Infrastructure:** DbContext, Repository implementations, Unit of Work, Identity, and JWT services.
- **API:** Controllers, Middleware, Filters, and Startup configuration.

## Setup & Running Locally

### Prerequisites
- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [SQL Server](https://www.microsoft.com/en-us/sql-server/sql-server-downloads) (or use Docker)
- [Docker Desktop](https://www.docker.com/products/docker-desktop) (Optional)

### Step 1: Clone the Project
```bash
git clone <your-repo-url>
cd Clean_Architecture_Product_API
```

### Step 2: Configure Database
Update the connection string in `src/ProductAPI.API/appsettings.json` if necessary.

### Step 3: Run with Docker Compose (Recommended)
This will spin up both the API and SQL Server automatically.
```bash
docker-compose up --build
```
The API will be available at `http://localhost:5000`.

### Step 4: Run Locally (Alternative)
1. Ensure SQL Server is running.
2. Apply Migrations:
   ```bash
   dotnet ef migrations add InitialCreate --project src/ProductAPI.Infrastructure --startup-project src/ProductAPI.API
   dotnet ef database update --project src/ProductAPI.Infrastructure --startup-project src/ProductAPI.API
   ```
3. Run the API:
   ```bash
   dotnet run --project src/ProductAPI.API
   ```

## Authentication
- **Default Admin:** `admin@productapi.com` / `Admin@1234`
- Use the `/api/v1/auth/login` endpoint to get your JWT Token.
- Authorize in Swagger by clicking "Authorize" and pasting the `accessToken`.

## Running Tests
```bash
dotnet test
```

## Postman Collection
A sample Postman collection is available in the `docs` folder or can be imported via the `/swagger/v1/swagger.json` endpoint.

## Steps to push to GitHub

1. **Initialize Git Repository:**
   ```bash
   git init
   ```
2. **Add Files:**
   ```bash
   git add .
   ```
3. **Commit Changes:**
   ```bash
   git commit -m "Initial commit: Scalable .NET 8 API with Clean Architecture"
   ```
4. **Create a Repository on GitHub.**
5. **Link Local Repo to GitHub:**
   ```bash
   git remote add origin https://github.com/yourusername/Clean_Architecture_Product_API.git
   ```
6. **Push to GitHub:**
   ```bash
   git branch -M main
   git push -u origin main
   ```

---
Developed as a Technical Assessment for Scalable .NET Backend Development.

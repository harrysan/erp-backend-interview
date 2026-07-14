# ERP Backend Interview Test

Starter repository untuk technical test kandidat Backend Developer.

## Tech Stack

- ASP.NET Core Web API
- PostgreSQL
- Entity Framework Core
- Swagger
- Git

# 1. Prerequisites

Pastikan sudah terinstall di local machine:

- .NET SDK 9
- Git
- PostgreSQL
- Visual Studio / Visual Studio Code / Rider
- Postman, Insomnia, atau tools sejenis untuk testing API

Cek versi .NET:

```bash
dotnet --version
```

# 2. Clone Repository

# 3. Create New Branch

Buat branch baru dengan nama : feature/inventory-test-nama-kandidat

# 4. Setup New Database

Buat database dengan nama erp_interview_db
Sesuaikan connection string di file: ErpInterview.Api/appsettings.json

# 5. Run Project

- Buka swagger http://localhost:5233/swagger atau https://localhost:7004/swagger
- Hit Endpoint API 
	GET http://localhost:5233/api/health



Note : 

Jika belum ada command dotnet ef, install : 
```bash
dotnet tool install --global dotnet-ef
```
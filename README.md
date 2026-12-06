# Enhanzer POS - Point of Sale Application

A full-stack Point of Sale (POS) application developed using ASP.NET Core Web API, Angular, Entity Framework Core, and Microsoft SQL Server.

## Technologies Used

### Backend
- C#
- ASP.NET Core Web API (.NET 10)
- Entity Framework Core
- Microsoft SQL Server
- Clean Architecture

### Frontend
- Angular 19.2.25
- Angular CLI 19.2.27
- TypeScript 5.7.3
- RxJS 7.8.2
- HTML
- CSS

### Development Environment
- .NET SDK 10.0.402
- Node.js 22.13.0
- npm 10.9.2

## Project Structure

```text
Enhanzer.POS/
|-- backend/
|   |-- Enhanzer.POS/
|       |-- src/
|           |-- Enhanzer.POS.API/
|           |-- Enhanzer.POS.Application/
|           |-- Enhanzer.POS.Domain/
|           |-- Enhanzer.POS.Infrastructure/
|
|-- frontend/
|   |-- enhanzer-pos-ui/
|
|-- .gitignore
|-- README.md
```

## Prerequisites

Install the following before running the application:

- .NET SDK 10
- Node.js 22
- npm
- Angular CLI 19
- Microsoft SQL Server
- SQL Server Management Studio (SSMS)

## Database Setup

The application uses Microsoft SQL Server with Entity Framework Core Code First migrations.

### 1. Create the database

Open SQL Server Management Studio and execute:

```sql
CREATE DATABASE EnhanzerPOS;
```

### 2. Configure the connection string

Create or update:

`backend/Enhanzer.POS/src/Enhanzer.POS.API/appsettings.Development.json`

Add your local SQL Server connection string:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER_NAME;Database=EnhanzerPOS;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

Replace `YOUR_SERVER_NAME` with your SQL Server instance name.

For SQL Server authentication, configure the connection string with your own local credentials.

Do not commit `appsettings.Development.json` or publish database credentials.

### 3. Apply Entity Framework Core migrations

Open a terminal at the repository root and navigate to the backend:

```powershell
cd backend/Enhanzer.POS
```

Apply the existing migration:

```powershell
dotnet ef database update --project src/Enhanzer.POS.Infrastructure --startup-project src/Enhanzer.POS.API
```

This applies the existing EF Core migrations and creates the required database tables.

If the EF Core command is unavailable, install the EF Core CLI tool:

```powershell
dotnet tool install --global dotnet-ef
```

### 4. Run the backend

From the backend solution directory:

```powershell
dotnet restore
dotnet build
dotnet run --project src/Enhanzer.POS.API
```

The API will start using the configured ASP.NET Core launch settings.

## Frontend Setup

Open another terminal and navigate to the Angular application:

```powershell
cd frontend/enhanzer-pos-ui
```

Install dependencies:

```powershell
npm install
```

Start the Angular development server:

```powershell
ng serve
```

Open the local URL displayed in the terminal, typically:

`http://localhost:4200`

## GitHub Repository

https://github.com/nuwanrasanjana/Enhanzer.POS

## Author

Developed as part of the Software Engineer technical assignment.
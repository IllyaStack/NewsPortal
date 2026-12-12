# NewsPortal

A news publishing web application developed independently as part of my IT STEP coursework in 2025. The project combines an ASP.NET Core MVC application, a relational database, user authentication and cloud-based image storage.

## Features

- Public news feed with article titles, descriptions and images
- Authenticated news submission with image uploads
- User registration and authentication using ASP.NET Core Identity
- SQL Server persistence via Entity Framework Core
- Azure Blob Storage integration for uploaded images
- Asynchronous database and storage operations

The interface is in Ukrainian.

## Stack

C# · .NET 8 · ASP.NET Core MVC · Razor · Entity Framework Core · SQL Server · ASP.NET Core Identity · Azure Blob Storage · Bootstrap

## Architecture

`HomeController` handles news listing and submission. `ApplicationDbContext` stores news records and identity data in SQL Server. Uploaded images are sent to Azure Blob Storage and their URLs are saved with the news records.

## Local development

Requirements: .NET 8 SDK, a SQL Server instance, and an Azure Storage account or a compatible local storage emulator.

From the solution directory:

```bash
dotnet restore NewsPortal.sln
```

Configure the application with local .NET User Secrets rather than committing credentials. Run these commands from the directory containing `NewsPortal.csproj`, substituting your own local configuration:

```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "<SQL_SERVER_CONNECTION_STRING>"
dotnet user-secrets set "ConnectionStrings:AzureStorageConnectionString" "<STORAGE_CONNECTION_STRING>"
dotnet user-secrets set "AzureStorage:ConnectionString" "<STORAGE_CONNECTION_STRING>"
dotnet user-secrets set "AzureStorage:ContainerName" "<CONTAINER_NAME>"
```

Install a compatible EF Core 8 CLI tool if needed, then apply the existing migrations and start the application:

```bash
dotnet ef database update
dotnet run
```

Open the URL printed by the application. Check the storage container's image access configuration and the Identity account confirmation settings before testing uploads.

## Status

Original individual coursework. The current snapshot has not been built or run again. The main flow is news listing and submission; editing and deletion are not implemented. Further improvements include image validation, unique blob names, safer configuration, completing the news detail route and adding tests.

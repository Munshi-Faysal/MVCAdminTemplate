# MVC Admin Template

A simple .NET Core 8 MVC application with Entity Framework Core, Identity, and role-based authorization policies.

## Features

- **Authentication & Authorization**: ASP.NET Core Identity with role-based policies
- **User Management**: Create, edit, delete, and manage users
- **Role Management**: Create and manage roles with policy-based permissions
- **Modern UI**: Bootstrap 5 with responsive top bar, sidebar, and footer layout
- **Simple Architecture**: Direct EF Core usage without repository pattern or mappers

## Prerequisites

- .NET 8 SDK
- SQL Server (LocalDB or SQL Server Express)
- Visual Studio 2022 or VS Code

## Getting Started

1. **Restore packages**:
   ```bash
   dotnet restore
   ```

2. **Update connection string** in `appsettings.json`:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=MVCAdminTemplateDb;Trusted_Connection=True;MultipleActiveResultSets=true"
   }
   ```

3. **Create database and run migrations**:
   ```bash
   dotnet ef migrations add InitialCreate
   dotnet ef database update
   ```

4. **Run the application**:
   ```bash
   dotnet run
   ```

5. **Login with default admin account**:
   - Email: `admin@admin.com`
   - Password: `Admin@123`

## Default Roles

- **Admin**: Full access to all features including role management
- **UserManager**: Can manage users but not roles
- **User**: Standard user role

## Authorization Policies

- `AdminOnly`: Requires Admin role
- `UserManagement`: Requires Admin or UserManager role
- `RoleManagement`: Requires Admin role

## Project Structure

```
MVCAdminTemplate/
├── Controllers/
│   ├── AccountController.cs    # Login/Logout
│   ├── HomeController.cs        # Dashboard
│   ├── UsersController.cs       # User management
│   └── RolesController.cs       # Role management
├── Data/
│   ├── ApplicationDbContext.cs  # EF Core DbContext
│   └── SeedData.cs              # Initial data seeding
├── Models/
│   └── ApplicationUser.cs        # Extended Identity user
├── Views/
│   ├── Account/                 # Login views
│   ├── Home/                    # Dashboard views
│   ├── Users/                   # User management views
│   ├── Roles/                   # Role management views
│   └── Shared/                  # Layout and partials
└── wwwroot/                     # Static files
```

## License

This project is provided as-is for educational and development purposes.


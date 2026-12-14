# User Management Portal

A web-based User Management Portal built using ASP.NET Core MVC, Entity Framework Core and SQL Server.

## Features

- User Registration and Login
- Cookie-based Authentication
- Role-Based Authorization (Admin/User)
- User Dashboard and Management
- Profile Management and Profile Picture Upload
- Search and View Registered Users
- Edit and Delete User Accounts
- Password Reset functionality
- Random User API Integration

## Tech Stack

- **Backend:** C#, ASP.NET Core MVC
- **Frontend:** HTML, CSS, Bootstrap, JavaScript
- **Database:** Microsoft SQL Server
- **ORM:** Entity Framework Core
- **API Integration:** RandomUser API
- **Version Control:** Git and GitHub

## Getting Started

1. Clone this repository.
2. Open `LoginPage.slnx` in Visual Studio.
3. Ensure the required .NET SDK and SQL Server LocalDB are installed.
4. Restore NuGet packages.
5. Apply Entity Framework migrations to create the database:

   `dotnet ef database update`

6. Run the application using Visual Studio or `dotnet run`.

## Database Configuration

The application uses SQL Server LocalDB by default. Update the connection string in `appsettings.json` if required.

## Author

Yuval Jaware

# Internship-6-Mailbox

Console .NET + EF Core application simulating a mailbox with a PostgreSQL database.

## Build & run instructions

### Installing dependencies

- Git
- .NET 10 SDK
- PostgreSQL
- EF Core tools: `dotnet tool install --global dotnet-ef`
- NuGet packages in `Mailbox.Data` project:
    - Microsoft.EntityFrameworkCore.Design (v10.0.16)
    - Microsoft.EntityFrameworkCore.Relational (v10.0.16)
    - Microsoft.EntityFrameworkCore.Tools (v10.0.16)
    - Microsoft.Extensions.Configuration.FileExtensions (v10.0.16)
    - Microsoft.Extensions.Configuration.Json (v10.0.16)
    - Npgsql.EntityFrameworkCore.PostgreSQL (v10.0.4)

### Cloning

| Number | Step                 | Command                                                             |
| ------ | -------------------- | ------------------------------------------------------------------- |
| 1      | Clone the repository | `git clone https://github.com/Andrej123456789/Internship-6-Mailbox` |
| 2      | Enter the directory  | `cd Internship-6-Mailbox`                                           |

### Database setup

| Number | Step                                                                    | Command                                            |
| ------ | ----------------------------------------------------------------------- | -------------------------------------------------- |
| 3      | Create `appsettings.json` file in `Mailbox.Presentation`                |                                                    |
| 4      | Copy contents of `appsettings.example.json` to `appsettings.json`       |                                                    |
| 5      | Replace `HOST`, `PORT`, `USERNAME` and `PASSWORD` in `appsettings.json` |                                                    |
| 6      | Setup a database (applies all migrations and inserts the seed data)     | `dotnet ef database update --project Mailbox.Data` |

### Run

| Number | Step                           | Command                                     |
| ------ | ------------------------------ | ------------------------------------------- |
| 7      | Run the `Mailbox.Presentation` | `dotnet run --project Mailbox.Presentation` |

## Migrations and seed

| Purpose                                   | Command                                                  |
| ----------------------------------------- | -------------------------------------------------------- |
| Apply migrations and insert the seed data | `dotnet ef database update --project Mailbox.Data`       |
| Create a new migration                    | `dotnet ef migrations add <Name> --project Mailbox.Data` |

Run these commands from the root folder.

The seed is defined in `Mailbox.Data/Seed/DataSeed.cs` and is part of the migrations.

## Seed accounts

| Email              | Password  | Role  |
| ------------------ | --------- | ----- |
| admin@mailbox.com  | admin123  | Admin |
| ana@mailbox.com    | ana12345  | User  |
| ivan@mailbox.com   | ivan1234  | User  |
| marija@mailbox.com | marija123 | User  |
| petar@mailbox.com  | petar123  | User  |

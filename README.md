# Weekly and daily standup
## -> [Sprint meeting](https://github.com/hevolx/OOSU2-VT25-Grupp-09/wiki/Sprint-meeting)

# Sportmanagement System
Laboration in 
[Objectoriented Programming 2](https://hb.instructure.com/courses/9315)
at [Högskolan i Borås](https://www.hb.se/)

## Purpose
The purpose of the lab is to demonstrate the ability to apply an iterative process for object-oriented analysis and design in software development, specifically following the Agile Unified Process (one of many).

## Assignment
This system is used by sports clubs to manage equipment, members, and training sessions. The system helps club administrators and coaches keep track of inventory and plan training sessions. Users log in with a username and password to access the system.

The system will consist of two parts: a staff application and a visitor application. Primarily, the interfaces and classes in the business layer of the staff application should be designed and partially implemented.

The visitor application is not included in this lab but will be introduced in later labs.

## Installation
The WPF applications (`CoachPresentation` and `MemberPresentation`) run on Windows and connect to SQL Server. The connection string is read from the environment variable `SPORTSYSTEM_CONNECTIONSTRING`, for example:

```powershell
setx SPORTSYSTEM_CONNECTIONSTRING "Server=(localdb)\MSSQLLocalDB;Database=Sportsystem;Trusted_Connection=True;TrustServerCertificate=True;"
```

Restart Visual Studio after setting the variable.

We have used migrations to create entities that are represented in the database. Therefore, it may be necessary to enter this command in the NuGet Package Console

```csharp
Update-Database
```

> [!TIP]
> NuGet Packages that needs to be installed on the Datalayer.proj:
> 1. Microsoft.EntityFrameworkCore
> 2. Microsoft.EntityFrameworkCore.SqlServer
> 3. Microsoft.EntityFrameworkCore.Tools<br>

> [!TIP]
> NuGet Packages that needs to be installed on the Presentationlayer.proj:
> 1. Microsoft.EntityFramework.Design

## Web version (WebGUI)
The project was built as the two WPF applications above. Afterwards, AI was used to translate them into **WebGUI**, a Blazor WebAssembly version that runs in the browser so that the project can be shown in a portfolio. WebGUI was therefore **not** part of the assignment.

- `Entities`, `Datalayer` and `Businesslayer` are reused without changes. The WPF ViewModels and services are compiled into WebGUI as linked files, so the web version runs the same presentation logic. Only `NavigationService` and `FileDialogService`, which open WPF windows and dialogs, have web versions in `WebGUI/Services`. Small stand-ins for `MessageBox` and `BitmapImage` live in `WebGUI/Shims`.
- Each WPF window is a Razor page. The Member pages recreate the XAML layout, colours and images. The Coach pages and the start page were redesigned in the same mobile style as the Member app.
- Differences from the WPF version: coach registration works (the WPF button had an empty handler), message boxes only appear for errors, passwords are not shown in Manage Members, and all text and test data is in English.
- Instead of SQL Server, the database is SQLite running inside the browser (`WebGUI/Data/WebDatabase.cs`). It is created from the same `SportsystemContext` and filled with demo data each time the page loads. Changes are kept until the page is reloaded.

| Application | Username | Password |
|---|---|---|
| Coach | `dcarter` | `coach123` |
| Member | `ebrooks` | `member123` |

### Running locally
Requires the .NET 8 SDK (or newer) and the `wasm-tools` workload, because SQLite is compiled to WebAssembly:

```bash
dotnet workload install wasm-tools      # with the .NET 10 SDK: wasm-tools-net8
dotnet run --project WebGUI
```

### Deploying
`netlify.toml` builds the site with `netlify-build.sh` and publishes `out/wwwroot`. The web version lives on the `main` branch; the original lab is on `master`.


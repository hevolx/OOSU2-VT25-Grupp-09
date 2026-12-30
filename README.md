# Sportmanagement System

A sports club management system made of two desktop applications that share the same layers. In the **staff application** (CoachPresentation), coaches manage members, equipment, training sessions and participants. In the **member application** (MemberPresentation), members register, book and unbook training sessions, borrow equipment and follow their training history, calories and points. The system is built in C# with WPF following MVVM, a business layer of controllers, an entity layer, and a data layer that uses Entity Framework Core with the Unit of Work and Generic Repository patterns. A browser version (WebGUI) was added afterwards so the project can be shown in a portfolio.

## Motivation

The project was made by group 9 (Sam Airey, Love Holmgren and Charlie Löfving) in the course *Objektorienterad systemutveckling 2* (Object-Oriented Systems Development 2), spring 2025, at the University of Borås. Over three labs, the course asked us to apply an iterative process for object-oriented analysis, design and implementation, following the Agile Unified Process:

1. **Lab 1:** use cases, a domain model, system sequence diagrams, operation contracts, design sequence diagrams, a design class diagram, and a four-layer Visual Studio solution with a SQL Server database (EF Core Code First, LINQ, Unit of Work and Generic Repository).
2. **Lab 2:** a complete, working staff application, developed with GitHub Projects: a Kanban board, user stories, estimates, priorities and one-week sprints.
3. **Lab 3:** a presentation layer following MVVM (CommunityToolkit.Mvvm, data binding, `ICommand`, no event handlers in code-behind) that follows SOLID and GRASP, plus a separate member application with booking, training history, calorie estimates and gamification points.

> [!NOTE]
> **About the web version (WebGUI):** The browser version was converted afterwards with AI assistance, only so the project can be shown in a portfolio. It was **not** part of the lab assignments. The complete lab code, written without AI, is kept unchanged on the [`master`](https://github.com/hevolx/OOSU2-VT25-Grupp-09/tree/master) branch. The `main` branch contains the portfolio version.

The sprint meeting notes are in the [project wiki](https://github.com/hevolx/OOSU2-VT25-Grupp-09/wiki/Sprint-meeting). The analysis and design documents are in [Rapport.pdf](Rapport.pdf), and the assignments are in [Laboration-1.pdf](Laboration-1.pdf), [Laboration-2.pdf](Laboration-2.pdf) and [Laboration-3.pdf](Laboration-3.pdf).


## Features

**Staff application (Coach)**
- Log in as a coach
- Add, update and remove members, and filter them by active or inactive membership (payment status)
- Add, update and remove equipment, and filter by condition to get reports on new, used, broken or missing equipment
- Create, update and remove training sessions with an activity, intensity (MET value), date, time, location, coach and description, and filter them by day, week or month
- Add and remove participants in a session and mark attendance. Each attended session gives the member 10 points
- Add a random coach or member fetched from an external API (randomapi.com)

**Member application (Member)**
- Register an account with a profile picture, log in and log out
- See this month's calories, points and past training sessions
- List all training sessions, your own bookings or sessions that still have free spots
- Open a session to see its coach, description, other participants and the calories you are estimated to burn, then book or unbook it
- Borrow and return equipment for a date range
- A scoreboard of all members and their points
- View and edit your own profile

**Calorie estimate:** MET value × body weight (kg) × duration (hours), calculated in `Entities/Model/Participation.cs`.

## Tech/framework used

**Built with:**
- C# with .NET 8 (`net8.0` for the shared layers, `net8.0-windows` for the WPF apps)
- WPF following MVVM, with CommunityToolkit.Mvvm 8.4.0
- Entity Framework Core 9.0.3 (Code First, migrations, LINQ)
- SQL Server (`Microsoft.EntityFrameworkCore.SqlServer` 9.0.3)
- System.Net.Http.Json 9.0.3 for the random coach/member API
- WebGUI (portfolio version only): Blazor WebAssembly 8.0.11 and SQLite in the browser (`Microsoft.EntityFrameworkCore.Sqlite` 9.0.3)

**Tested with:**
- The project has no automated tests. The applications were tested by hand.

### Architecture

```
CoachPresentationLayer / MemberPresentationLayer / WebGUI   (presentation, MVVM)
        │
Businesslayer      (controllers: LogIn, Member, Coach, Equipment, EquipmentLoan, TrainingSession, Participation)
        │
Datalayer          (SportsystemContext, UnitOfWork, generic Repository<T> + specific repositories)
        │
Entities           (User → Member/Coach, Equipment, EquipmentLoan, TrainingSession, Participation)
```

The presentation layers only reference `Businesslayer` and `Entities`, never `Datalayer`.

## Use Case
![Use case diagram](Use-Case-Diagram.jpg)


## Sequence diagram

Logging in as a member:
```mermaid
sequenceDiagram
    actor Member
    participant View as LogInView
    participant VM as LogInViewModel
    participant LC as LogInController
    participant UoW as UnitOfWork
    participant DB as SportsystemContext

    Member->>View: Enter username and password, click LOGIN
    View->>VM: LogInCommand
    VM->>LC: AuthenticateUser(username, password)
    LC->>UoW: Coaches.GetAll() / Members.GetAll()
    UoW->>DB: LINQ query
    DB-->>UoW: Users
    UoW-->>LC: Users
    LC-->>VM: Member (or null)
    alt Valid member
        VM->>VM: SessionManagerService.CurrentUser = member
        VM->>View: NavigationService.NavigateToMemberMeny()
    else Invalid credentials
        VM-->>Member: Error message
    end
```

## Class Diagram
![Class diagram](Klassdiagram.png)

## Code style

- `.editorconfig` sets the severity of a nullable warning (CS8600) to *suggestion*. No other linter or formatter is configured.
- Every class and interface lives in its own file, and names follow the usual .NET conventions (PascalCase for types and members, `_camelCase` for private fields).
- The ViewModels use CommunityToolkit.Mvvm source generators (`[ObservableProperty]`, `[RelayCommand]`).
- Code comments are mostly in Swedish.

## Installation

### WPF applications (Windows)

1. Clone the repository and check out `master` (the original lab):
   ```bash
   git clone https://github.com/hevolx/OOSU2-VT25-Grupp-09.git
   cd OOSU2-VT25-Grupp-09
   git checkout master
   ```
2. Install Visual Studio 2022 with the **.NET desktop development** workload (includes the .NET 8 SDK).
3. On `main`, the connection string is read from an environment variable instead of being hard-coded (on `master` it is still in `Datalayer/SportsystemContext.cs`). Point it at a SQL Server, for example LocalDB:
   ```powershell
   setx SPORTSYSTEM_CONNECTIONSTRING "Server=(localdb)\MSSQLLocalDB;Database=Sportsystem;Trusted_Connection=True;TrustServerCertificate=True;"
   ```
   Restart Visual Studio after setting it.
4. Create the database. Open the **Package Manager Console**, select `Datalayer` as the default project, and run:
   ```powershell
   Update-Database
   ```
5. Start the applications. Right-click **CoachPresentation** or **MemberPresentation** and choose **Debug → Start New Instance**. Both can run at the same time.

### Web version (any OS)

The web version is on the `main` branch. It needs the .NET 8 SDK (or newer) and the `wasm-tools` workload, because SQLite is compiled to WebAssembly:

```bash
git checkout main
dotnet workload install wasm-tools      # with the .NET 10 SDK: wasm-tools-net8
dotnet run --project WebGUI
```

The database runs in the browser and is filled with demo data each time the page loads. To deploy, `netlify.toml` builds the site with `netlify-build.sh` and publishes `out/wwwroot`.


## Usage examples

Test accounts in the web version:

| Application | Username | Password |
|---|---|---|
| Coach | `dcarter` | `coach123` |
| Member | `ebrooks` | `member123` |

**A typical coach flow:** log in, open **Training sessions**, create a session, select it, then **Participants**. Add a member and tick *Attended* after the session.

**A typical member flow:** log in. The menu shows calories, points and training history. Use the training session icon to filter by **Available bookings**, open a session with **View details**, and click **BOOK**. The booking appears under **My bookings** and on the coach's participant list.

**Equipment reports:** in **Equipment**, choose the filter *Broken* or *Missing*.

## API reference

The system has no HTTP API. The applications call the business layer controllers directly. The web version has these routes:

| Method | Path | Auth | Description |
|---|---|---|---|
| GET | `/` | No | Start page: choose Coach or Member |
| GET | `/coach` | No | Coach login and registration |
| GET | `/coach/menu` | Coach | Coach menu |
| GET | `/coach/equipment` | Coach | Manage equipment and reports |
| GET | `/coach/members` | Coach | Manage members |
| GET | `/coach/trainingsessions` | Coach | Manage training sessions |
| GET | `/coach/participation` | Coach | Participants and attendance for the selected session |
| GET | `/member` | No | Member welcome screen, login and registration |
| GET | `/member/menu` | Member | Calories, points and training history |
| GET | `/member/trainingsessions` | Member | List and filter training sessions |
| GET | `/member/participation` | Member | Session details, book and unbook |
| GET | `/member/equipmentloan` | Member | Borrow and return equipment |
| GET | `/member/members` | Member | Scoreboard |
| GET | `/member/profile` | Member | View and edit profile, log out |

Pages that require a login send you back to the login page if nobody is logged in, for example after a page reload.

## Environment variables

| Name | Required | Description |
|---|---|---|
| `SPORTSYSTEM_CONNECTIONSTRING` | Yes, for the WPF apps and `Update-Database` on `main` | SQL Server connection string used by `SportsystemContext`. The web version does not use it. |

## License

No license has been specified for this project.

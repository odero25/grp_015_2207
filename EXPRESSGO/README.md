# ExpressGo — Application Programming Project Lab

**Stack:** VB.NET Windows Forms, MySQL (`MySql.Data`), and local `.env` configuration (`dotenv.net`).

This project adapts the project structure, database connection, and splash-screen walkthrough to `variables.txt`. The app identity is **ExpressGo** and the example database is **`transport_db`**, used by the restricted local account **`transport_app`**. The Windows Forms screens are runnable UI previews; authentication, persistence, and database tables beyond the connection check are not implemented yet.

## Aligning the walkthrough with `variables.txt`

Use the transport app's names and data types throughout the forms and database examples:

| Area | Variables to use | Guidance |
| --- | --- | --- |
| Rider | `riderName As String`, `riderPhone As String`, `riderEmail As String`, `riderRating As Double`, `walletBalance As Decimal`, `riderId As Long`, `createdAt As DateTime` | Keep phone numbers as text (the `+` is meaningful); use `Decimal` for KES amounts. |
| Login | `username`, `passwordInput`, `passwordHash`, `isLoggedIn`, `loginAttempts`, `loginStatusMessage` | Never save or log the entered password. Store a password hash; limit failed attempts using `MAX_LOGIN_ATTEMPTS`. |
| App constants | `MAX_SEATS`, `BASE_FARE_KES`, `DISCOUNT_RATE`, `MAX_LOGIN_ATTEMPTS`, `APP_NAME` | Set `APP_NAME` to `"ExpressGo"`; use `Decimal` for fare and discount values. |
| Transport | `routeId`, `vehicleId`, `tripId`, `bookingId` as `Long`; counts and capacities as `Integer`; dates as `DateTime` | Keep route, vehicle, trip, and booking fields consistent with their corresponding database IDs. |
| Fare and payment | `fareAmount`, `discountAmount`, `totalAmount As Decimal`; phone numbers and transaction codes as `String` | Do not use floating-point types for money. |
| Database | `dbHost`, `dbName`, `dbUser`, `dbPassword As String`; `dbPort As Integer`; `_connectionString As String`; `isConnected As Boolean` | Read credentials from `.env`; parse and validate `DB_PORT` before building the connection string. |
| Splash | `loadingStatus As String`, `dotCount As Integer`, `spinnerAngle As Integer`, `isLoadingComplete As Boolean` | Use these names for the status label, timer animation, and completion state. |

Use `Option Explicit On` and `Option Strict On` in VB files. When reading environment variables, handle missing values explicitly rather than silently substituting credentials.

## Project structure

The repository contains a VB.NET Windows Forms solution named `ExpressGo`. Each screen has its own `.vb` source file and is included in `ExpressGo.vbproj`. Controls are currently created in code rather than in Visual Studio-generated `.Designer.vb` files; the screens share a small theme and navigation shell.

```text
ExpressGo/
├── .env                         # Local only; ignored by Git
├── .env.example                 # Safe configuration template
├── .gitignore
├── README.md
├── ExpressGo.sln
├── database/
│   └── create_database.sql
└── ExpressGo/
    ├── ExpressGo.vbproj
    ├── Program.vb               # Starts frmSplash
    ├── AppConstants.vb
    ├── AppTheme.vb
    ├── AppNavigation.vb
    ├── Database.vb              # Loads settings and checks MySQL
    ├── frmSplash.vb
    ├── frmSplash.Designer.vb
    ├── frmLogin.vb
    ├── frmLogin.Designer.vb
    ├── frmHome.vb
    ├── frmHome.Designer.vb
    ├── frmRoutes.vb
    ├── frmRoutes.Designer.vb
    ├── frmVehicles.vb
    ├── frmVehicles.Designer.vb
    ├── frmTrips.vb
    ├── frmTrips.Designer.vb
    ├── frmBooking.vb
    └── frmBooking.Designer.vb
```

Open **`ExpressGo.sln`** in Visual Studio to see the solution and its project files in Solution Explorer. Each form now has a code-behind `.vb` file and a matching `.Designer.vb` file; open a form and choose **View Designer** to edit its controls visually. The project references **`MySql.Data`** and **`dotenv.net`**. `frmSplash` is the startup form. The app searches upward from its executable for the solution root, so keep `.env` beside `ExpressGo.sln`. Build with `dotnet build ExpressGo.sln`; launch with `dotnet run --project ExpressGo\ExpressGo.vbproj`.

## MySQL database and local settings

The walkthrough and `variables.txt` both specify MySQL. Do not substitute SQL Server connection code; its provider and connection-string format are different. Start a local MySQL server, then run this once using an administrator account. Replace the password placeholder locally before running it; never commit a real password.

```sql
CREATE DATABASE transport_db
  CHARACTER SET utf8mb4
  COLLATE utf8mb4_unicode_ci;

CREATE USER 'transport_app'@'localhost'
  IDENTIFIED BY 'replace_with_a_strong_local_password';

GRANT SELECT, INSERT, UPDATE, DELETE
  ON transport_db.* TO 'transport_app'@'localhost';

FLUSH PRIVILEGES;
```

Create `.env` in the solution root for your machine. Use `.env.example` as the safe template, and keep the real password only in `.env`:

```dotenv
DB_HOST=localhost
DB_PORT=3306
DB_NAME=transport_db
DB_USER=transport_app
DB_PASS=replace_with_your_local_password
```

Check that `.env` is ignored before staging or committing. Do not connect the application as MySQL `root`; grant additional permissions only if a feature requires them.

### `Database.vb` connection check

Keep database configuration in `ExpressGo\Database.vb`, not in a form. The implementation follows the variables file: `DB_PORT` is parsed as an `Integer`, the connection string is held in the private `_connectionString` field, and `IsConnected` becomes true only after `OpenAsync()` succeeds. Exceptions are allowed to reach the splash form so the UI can report a friendly failure; do not turn a failed connection into a success-shaped result.

```vbnet
Option Explicit On
Option Strict On

Imports System
Imports System.Threading.Tasks
Imports dotenv.net
Imports MySql.Data.MySqlClient

Public Module Database
    Private _connectionString As String = String.Empty
    Private _isConnected As Boolean

    Public ReadOnly Property IsConnected As Boolean
        Get
            Return _isConnected
        End Get
    End Property

    Private Function BuildConnectionString() As String
        Dim envPath As String = IO.Path.Combine(Environment.CurrentDirectory, ".env")
        Dim options As dotenv.net.DotEnvOptions = dotenv.net.DotEnv.Fluent().WithEnvFiles(New String() {envPath}).WithExceptions()
        dotenv.net.DotEnv.Load(options)

        Dim dbHost As String = Environment.GetEnvironmentVariable("DB_HOST")
        Dim dbName As String = Environment.GetEnvironmentVariable("DB_NAME")
        Dim dbUser As String = Environment.GetEnvironmentVariable("DB_USER")
        Dim dbPassword As String = Environment.GetEnvironmentVariable("DB_PASS")
        Dim dbPortText As String = Environment.GetEnvironmentVariable("DB_PORT")
        Dim dbPort As Integer

        If String.IsNullOrWhiteSpace(dbHost) OrElse
           String.IsNullOrWhiteSpace(dbName) OrElse
           String.IsNullOrWhiteSpace(dbUser) OrElse
           String.IsNullOrWhiteSpace(dbPassword) Then
            Throw New InvalidOperationException("Database settings are missing. Check the local .env file.")
        End If

        If Not Integer.TryParse(dbPortText, dbPort) OrElse dbPort < 1 OrElse dbPort > 65535 Then
            Throw New InvalidOperationException("DB_PORT must be a valid port number from 1 to 65535.")
        End If

        Dim builder As New MySqlConnectionStringBuilder With {
            .Server = dbHost,
            .Port = CUInt(dbPort),
            .Database = dbName,
            .UserID = dbUser,
            .Password = dbPassword
        }

        Return builder.ConnectionString
    End Function

    Public Async Function TestConnectionAsync() As Task
        _isConnected = False
        _connectionString = BuildConnectionString()

        Using connection As New MySqlConnection(_connectionString)
            Await connection.OpenAsync()
        End Using

        _isConnected = True
    End Function
End Module
```

The connection check verifies that the application can open the configured database. It does not create tables or validate login credentials. Add and test schema operations separately when the riders, routes, vehicles, trips, and bookings tables are designed.

## `frmSplash` demo and transition

The included `frmSplash.vb` builds the ExpressGo splash screen in code: app name and tagline, a painted spinner, animated dots, and a status message. It uses `loadingStatus`, `dotCount`, `spinnerAngle`, and `isLoadingComplete` from `variables.txt`. The timer only animates the display; `Database.TestConnectionAsync()` makes the real MySQL connection check.

Startup calls `Database.ConfigureEnvironment()` and opens `frmSplash`. The helper locates the solution root so `dotenv.net` can load `.env` from beside `ExpressGo.sln`. When the database opens successfully, the splash shows `frmLogin`. When configuration or connection fails, a friendly warning appears and a **Preview forms (no database)** button becomes available. Use it to browse the UI without MySQL; it does not sign in, connect to the database, or save data. Diagnostics go to Visual Studio's Output window; no credentials or raw connection details are shown to the user.

The other screens (`frmHome`, `frmRoutes`, `frmVehicles`, `frmTrips`, and `frmBooking`) are navigable UI previews. They are not yet backed by database tables or save operations. The login screen masks the password field, but its **Preview dashboard** button deliberately does not authenticate or mark a user as signed in; real login must wait until a users table and password-hashing rules are implemented.

## Next screens and checks

- **`frmLogin`:** the password input is masked. Sign-in is not implemented; do not treat preview mode as authentication or persist entered passwords.
- **`frmHome`:** currently displays clearly marked empty preview values. Add the rider account and trip queries when the schema is defined.
- **Routes, vehicles, trips, and bookings:** the forms are UI scaffolds only. Use the fields and types in `variables.txt`; keep IDs as `Long`, counts as `Integer`, timestamps as `DateTime`, and money as `Decimal` when implementing persistence.

Before sharing the project, build it and test both startup outcomes: valid local MySQL settings reach the login screen, and a stopped server or invalid settings show the friendly error without exposing credentials. The preview button opens the dashboard without authenticating. Confirm `.env` is not staged and that `.env.example`, SQL scripts, and documentation contain placeholders only.
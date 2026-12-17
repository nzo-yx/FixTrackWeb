# FixTrack Automated Tests

Microsoft Playwright + NUnit functional tests for the five FixTrack feature groups (25 test cases).

## Prerequisites
- .NET 10 SDK
- FixTrack web application running locally
- Seeded demo accounts and active report categories
- Chromium installed for the Playwright version restored by this project

## Configure PowerShell environment
Set these in the same PowerShell process that launches Visual Studio or runs `dotnet test`:

```powershell
$env:FIXTRACK_BASE_URL = "https://localhost:7122"
$env:FIXTRACK_RESIDENT_EMAIL = "resident1@fixtrack.local"
$env:FIXTRACK_RESIDENT_PASSWORD = "<your demo password>"
$env:FIXTRACK_OFFICIAL_EMAIL = "official1@fixtrack.local"
$env:FIXTRACK_OFFICIAL_PASSWORD = "<your demo password>"
$env:FIXTRACK_MAINTENANCE_EMAIL = "maintenance1@fixtrack.local"
$env:FIXTRACK_MAINTENANCE_PASSWORD = "<your demo password>"
$env:FIXTRACK_ADMIN_EMAIL = "admin@fixtrack.local"
$env:FIXTRACK_ADMIN_PASSWORD = "<your demo password>"
```

Do not commit real passwords or secrets to GitHub.

## Restore and install browser

```powershell
dotnet restore
dotnet build
.\bin\Debug\net10.0\playwright.ps1 install chromium
```

## Run

```powershell
dotnet test
```

Run from the project folder. To have Visual Studio Test Explorer inherit the environment variables, launch Visual Studio from this same PowerShell session.

## Test data behavior
- Report submission uses a deterministic Cebu map coordinate pair for repeatable location data and writes the hidden coordinate inputs that the map selection handler normally populates.
- Maintenance workflow tests create their own resident report, sign out, move the report into Under Review, assign it to the first seeded maintenance worker (Personnel One), and then perform verification/official confirmation as required.
- These tests create records in the configured development database. Use a test database and clear generated test reports when appropriate.

## Notes
The project source has been revised against the uploaded FixTrack MVC controllers and Razor views. It has not been compiled or executed in this environment; run the commands above and use the resulting Test Explorer/TRX output as the authoritative execution result. A test is PASS only when its assertions succeed against the running application.

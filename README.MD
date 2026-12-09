# Campus Events Management System (CEMS)

ASP.NET Core MVC / Razor, C#, EF Core + SQL Server, Identity, custom CSS, xUnit. One application implementing the supplied CEMS lessons and Capstone requirements. Uses .NET 10 to preserve Lessons 1–9; Lesson 10 explicitly allows adaptation to the actual repository target.

**Deployment URL:** http://campusevents-comp2053.runasp.net/

**GitHub:** https://github.com/PedroXCode/CampusEvents

**Hosting:** MonsterASP.NET Free Plan, using Microsoft SQL Server and ASP.NET Core .NET 10.

**Validation:** Local build succeeded. All 81 automated tests passed, with zero failures and zero skipped tests. GitHub Actions CI completed successfully. Manual cloud deployment succeeded. Public Home and Events endpoints returned HTTP 200.

**Known limitations:** HTTPS is not currently available on the selected hosting configuration. Authenticated cloud workflows remain unverified. Automatic deployment is not enabled. These limitations require instructor approval.

See [RTM](RTM.MD) and [production readiness](docs/Production-Readiness.md).

## 1. Prerequisites (Windows)

Install the .NET 10 SDK, Git, SQL Server Express LocalDB (or instructor-approved SQL Server), and VS Code + C# Dev Kit or compatible Visual Studio. Open a PowerShell terminal in the solution root.

```powershell
dotnet --info
sqllocaldb info
sqllocaldb start MSSQLLocalDB
dotnet dev-certs https --trust
dotnet tool restore
dotnet restore .\CampusEvents.slnx
dotnet build .\CampusEvents.slnx
dotnet test .\CampusEvents.slnx
```

Tests create and drop individually GUID-named databases; do not point them at a live database. For another instructor-approved test instance, privately set `CEMS_TEST_SQLSERVER` to a connection to `master` with permission to create disposable databases. Never use Azure production SQL as test server. The included migration chain uses explicit SQL Server DDL; the model snapshot was synchronized; pending model changes require separate verification. Do not add another initial migration to an applied database.

## 2. Development database and initial users

Optional Windows shortcut: run `.\scripts\Start-Local.ps1` in PowerShell. It prompts for private credentials and confirms the Development migration target. The manual procedure below is equivalent.

Default local database is `CampusEventsDev` on LocalDB. For a different SQL Server, configure `ConnectionStrings:DefaultConnection` using development user secrets, not committed credentials. To use the fictional seed dataset and the two classroom role accounts, set your own private strong passwords using user secrets (the placeholders below are not actual passwords). Choose unique example.test emails.

```powershell
dotnet user-secrets set 'SeedAccounts:Enabled' 'true' --project .\src\CampusEvents
dotnet user-secrets set 'SeedAccounts:Organizer:Email' 'organizer@example.test' --project .\src\CampusEvents
dotnet user-secrets set 'SeedAccounts:Organizer:Password' '<your private strong password>' --project .\src\CampusEvents
dotnet user-secrets set 'SeedAccounts:Administrator:Email' 'admin@example.test' --project .\src\CampusEvents
dotnet user-secrets set 'SeedAccounts:Administrator:Password' '<different private strong password>' --project .\src\CampusEvents

dotnet ef migrations list --project .\src\CampusEvents --startup-project .\src\CampusEvents -- --environment Development
dotnet ef database update --project .\src\CampusEvents --startup-project .\src\CampusEvents -- --environment Development
dotnet run --project .\src\CampusEvents
```

Open the HTTPS URL printed by the application (`https://localhost:7240/Events` with the included launch profile). Register a Participant using the UI. Use Administrator to create Categories and promote another fictional account to Organizer. In Development seed is opt-in, never used in Production. The seed creates two future Published, one Draft, one Cancelled, and one past Event. Create and publish additional fictional Events to demonstrate paging. The application uses UTC−04:00 campus-local date/time regardless of hosting system timezone.

## 3. Application routes

| Actor | Route |
|---|---|
| Public | `/Events`, `/Events/Details/{id}`, `/Account/Register`, `/Account/Login` |
| Authenticated | `/Participant`, `/Registrations/Mine`; registration and cancellation via POST |
| Organizer | `/Events/Manage`, `/Events/Create`, `/Events/Edit/{id}`, `/Events/OwnedDetails/{id}`, `/Events/Registrations/{id}`, lifecycle forms |
| Administrator | `/Admin`, `/Admin/Events`, `/AdminUsers`, `/AdminCategories` |

No frontend frameworks. Role visibility is convenience only; controller authorization and persisted owner predicates are authoritative. Public Details excludes Draft; private OwnedDetails requires Organizer and owner (or both elevated roles). Registration locks the Event row, checks status/start/duplicate/count and persists within a SQL transaction. A unique UserId/EventId index provides defense in depth. Cancellation removes a current association, not the Event. Category names have explicit case-insensitive uniqueness and restricted FKs.

## 4. GitHub and cloud deployment

The project was deployed to MonsterASP.NET as an instructor-approved alternative hosting provider after Azure student verification was unsuccessful.

### Deployment configuration

- Runtime: ASP.NET Core MVC / .NET 10.
- Hosting: MonsterASP.NET Free Plan.
- Database: Microsoft SQL Server.
- Cloud database: 11 tables and 5 recorded EF Core migrations.
- Configuration: private hosting environment variables.
- Environment: Production.
- Development seed accounts: disabled.
- Source branch: main.
- Deployment: manual Git pull, build and publish.
- Observed hosting cost: ## 4. GitHub and Azure

Follow [Operations SOP](docs/Operations-SOP.md) to provision the approved Azure free-tier resources, migrate the schema separately, configure runtime-only SQL access and GitHub OIDC. Use the hybrid CI/CD workflow; the IaC provisioning file is an optional candidate and must not be executed without approval. No production passwords in GitHub. Verify the exact CI artifact SHA-256 and CD run.

Offline production bootstrap: after reviewed migrations on the authorized target, set `ASPNETCORE_ENVIRONMENT=Production`, `ConnectionStrings__DefaultConnection`, `Bootstrap__Enabled=true`, `Bootstrap__Email`, `Bootstrap__Password` **in a private local operator process**, then run `dotnet run --no-launch-profile --project src/CampusEvents`. The program creates the new Administrator and exits without starting HTTP. Do not use the public host to bootstrap; never commit or display credentials. Clear all temporary settings afterwards. Confirm bootstrap succeeded and test on the approved environment. Do not reuse development passwords. Normal public host must have only Production/runtime settings and no bootstrap flags.

.00.

Azure infrastructure and workflow files are retained as course reference artifacts. Azure provisioning and deployment were not executed.

GitHub Actions successfully completed its CI build, test and publish job. The Azure deployment job was skipped. MonsterASP.NET deployment was performed manually from GitHub source.

HTTPS remains unavailable in the current hosting configuration. Secure cookie settings and HTTPS-related application protections have been retained. Do not submit credentials over public HTTP.

Production administrator bootstrap and authenticated cloud acceptance testing remain pending.

No production passwords or database credentials are committed to GitHub.

## 5. Final verification and submission

- Local: `dotnet restore`, `dotnet build`, `dotnet test`, `dotnet publish src/CampusEvents -c Release -o artifacts/Release`.
- GitHub: public repo, passed CI, successful manual deployment, and documented HTTPS/CD limitations. Use `git log --oneline` to inspect actual history.
- Test all eight use cases on the approved hosted environment when secure access is available, record actual evidence in RTM.MD, review [capstone video outline](docs/Capstone-Checklist.md), record your own videos with captions, and verify links in incognito.
- Never commit local databases, credentials, participant data, generated artifacts or tokens. See `.gitignore`.

## Repository layout

`src/CampusEvents` MVC app; `tests/CampusEvents.Tests` SQL/HTTP tests; `.github/workflows` CI/CD; `infrastructure` optional Bicep; `docs` operations and acceptance evidence; `RTM.MD` individual requirement matrix. The course lesson examples were integrated and adapted; intermediate snapshots have not been executed or certified.




# Operations SOP - CEMS Cloud Deployment

## Current deployment

- Provider: MonsterASP.NET Free Plan.
- Application: Campus Events Management System.
- Runtime: ASP.NET Core .NET 10.
- Database: Microsoft SQL Server.
- Repository: https://github.com/PedroXCode/CampusEvents
- Branch: main.
- Public URL: http://campusevents-comp2053.runasp.net/
- Deployed application commit: df53693.
- Observed cost: $0.00.

## Operational responsibilities

| Identity | Responsibility |
|---|---|
| Hosting operator | Website configuration and deployment |
| SQL administrator | Reviewed migrations and database maintenance |
| Application runtime | Database access; least privilege verification pending |
| GitHub Actions | Automated build, tests and release artifacts |
| CEMS Administrator | Application roles, categories and event oversight |

## Deployment procedure

1. Confirm the hosting plan remains free and supports .NET 10.
2. Review the repository revision and successful CI results.
3. Review database migrations before applying schema changes.
4. Configure database credentials privately in hosting environment variables.
5. Set ASPNETCORE_ENVIRONMENT to Production.
6. Disable development seed accounts.
7. Never expose production credentials or bootstrap flags.
8. Pull the tested revision through the hosting Git deployment panel.
9. Execute Build and Publish.
10. Confirm successful promotion and inspect deployment logs.
11. Verify public Home and Events endpoints.
12. Verify that private configuration and application files are not publicly accessible.
13. Record deployment evidence and preserve service availability during grading.

## Security requirements

- Do not commit passwords, database credentials or deployment tokens.
- Do not expose local computers through tunnels or port forwarding.
- Keep secure authentication cookie settings.
- Keep SQL connections encrypted with certificate validation.
- Do not submit credentials over public HTTP.
- HTTPS is required before authenticated cloud acceptance testing.
- Enforce read-only public access until secure authentication is available; enforcement remains pending.
- Do not enable paid services without explicit approval.
- Preserve the database and deployment until grading is complete.

## CI/CD procedure

GitHub Actions performs automated compilation, testing and release packaging.

The existing Azure deployment workflow was retained for academic reference.
Its Azure deployment job was skipped.

MonsterASP.NET deployment currently uses a manual Git pull, build and publish process after CI succeeds.

Automatic continuous deployment is not configured.

## Recorded evidence

| Verification | Result |
|---|---|
| Local build | Successful |
| Automated local tests | 81 passed, 0 failed, 0 skipped |
| GitHub Actions CI | Successful |
| Azure deployment job | Skipped |
| MonsterASP.NET build | Successful |
| Cloud publication | Successful |
| Home endpoint | HTTP 200 |
| Events endpoint | HTTP 200 |
| Private-file checks | Six HTTP 404 responses |
| Database tables | 11 |
| Recorded migrations | 5 |
| Hosting cost | $0.00 |

## Outstanding limitations

- HTTPS is not currently available.
- Authenticated cloud workflows remain unverified.
- HTTP authentication routes must be restricted until HTTPS is available.
- Automatic CD remains pending.
- Runtime database least privilege remains unverified.
- Full cloud restart and persistence checks remain pending.
- Full deployed acceptance requires secure access and instructor approval.

The following Azure procedure is retained solely as an academic reference.
It does not represent the actual deployed environment.

---

## Appendix A - Original Azure deployment reference (not executed)

## Authorities

| Identity | Allowed responsibility |
|---|---|
| Azure resource operator | Approved RG, F1, Azure SQL free-offer provisioning |
| SQL administrator / migrator | Reviewed EF DDL, create limited database user, backup/recovery |
| cems_runtime | Only database reader/writer DML; no db_owner or DDL |
| GitHub OIDC deployment identity | Deploy ZIP to the single Web App; no schema or SQL credentials |
| CEMS Administrator | Application roles, categories and oversight only |

## Sequence

1. Confirm authorized student subscription, region, budget, runtime support and true free offers. Create one resource group, Windows Free F1 App Service, and free Azure SQL serverless database with AutoPause upon free-limit exhaustion. Stop if no free offer. Enable HTTPS Only; avoid paid add-ons.
2. Restrict SQL to current operator IP and current Web App outbound IP addresses; never enable all Azure services or broad Internet access. Use encrypted connections with TrustServerCertificate=False.
3. Verify backup/recovery and target database. From a reviewed tested revision run `dotnet tool restore`, then `dotnet ef migrations script --idempotent --project src/CampusEvents --startup-project src/CampusEvents --output artifacts/cems-idempotent.sql -- --environment Production`. Set the migration connection privately in the process environment. Review script and execute as authorized migrator, not application. Inspect `__EFMigrationsHistory`, counts, constraints, then clear the temporary migration connection.
4. In the verified database, with the SQL administrator, create a unique contained runtime login privately (`CREATE USER [cems_runtime] WITH PASSWORD = '<private password>'; ALTER ROLE db_datareader ADD MEMBER [cems_runtime]; ALTER ROLE db_datawriter ADD MEMBER [cems_runtime];`). Keep password outside Git. Verify DML and no schema authority.
5. Run the explicit offline production bootstrap described in README against the confirmed Azure SQL target with a new private administrator email/password; remove settings immediately. Never set Bootstrap:Enabled or SeedAccounts:Enabled on the public host.
6. In App Service settings set `ASPNETCORE_ENVIRONMENT=Production` and `ConnectionStrings__DefaultConnection` to the runtime connection. Confirm runtime support and App Service key persistence. Remove temporary operator IP when no longer required.
7. In Azure Deployment Center select GitHub + user-assigned identity (OIDC), exact public repo/main. Scope access to the single Web App. Verify federated subject (use actual issued claim); remove any autogenerated ungated workflow. In GitHub Actions set secrets `AZURE_CLIENT_ID`, `AZURE_TENANT_ID`, `AZURE_SUBSCRIPTION_ID`; variable `AZURE_WEBAPP_NAME`. No Azure client password, publish profile or SQL connection secret in CI/CD.
8. Trigger CEMS CI on a PR or manually; inspect real LocalDB tests and artifact SHA256. Merge only after success. Main invokes gated CD; it downloads the same commit ZIP, verifies hash, obtains OIDC and uploads. If CI fails do not deploy. Inspect live HTTPS `/Events` and perform all UC-001–008 checks.
9. Confirm restart/redeploy persistence, no secrets in logs, and all required evidence. Keep the URL accessible through grading. Do not delete resources until approved.

## Evidence (pending)

Commit: pending | CI URL: pending | TRX result: pending | Release digest: pending | CD URL: pending | HTTPS URL: pending | Schema history: pending | Approved cost: pending | Runtime and role test: pending.

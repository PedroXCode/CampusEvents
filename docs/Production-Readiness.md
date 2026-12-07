# Production readiness

## Open controls

- [ ] Reconcile SRS v1.3.3 versus Lesson 10 v1.4.0/CR-005 with instructor.
- [ ] Restore .NET 10 SDK and verify packages, build Razor and execute full SQL Server regression suite.
- [ ] Review generated idempotent SQL and test migration chain on an empty disposable SQL Server database; inspect schema history, indexes, foreign keys and check constraints. Hand-authored migrations lack an SDK-generated model snapshot. Generate and review a snapshot before future schema evolution; do not generate an unreviewed second initial migration against an existing database.
- [ ] Obtain full Azure for Students subscription, free SQL offer with AutoPause and Windows Free F1, supported runtime, region and cost approval. No paid fallback without approval.
- [ ] Review migration privileges separately from app runtime and GitHub OIDC identity.
- [ ] Verify TLS, IP-scoped SQL firewall, production bootstrap, App Service persistent Data Protection keys, generic 500 and logs.
- [ ] Record CI test count, source commit, ZIP digest, live CD URL and deployed smoke test.
- [ ] Verify all eight use cases on HTTPS, persistence after redeploy, last-seat scenario, two desktop browsers, mobile width and representative performance.

The provisioning Bicep/workflow is a candidate Lesson 10 example, not executed. Use hybrid deployment for the rubric; full infrastructure automation is optional and incomplete until network/schema/principal orchestration is reviewed and verified.

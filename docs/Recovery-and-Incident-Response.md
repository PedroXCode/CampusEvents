# Recovery and incident response

1. Stop promotion if build, migration, deployment, integrity, or security checks fail. Preserve restricted logs, workflow IDs, commit, hash and schema history. Do not print secrets or participant data.
2. Diagnose target, runtime compatibility, configuration, network and schema. Never reset a database to repair the application. Correct in a reviewed branch and rerun tests.
3. Recover the prior known-good release ZIP only after verifying its SHA-256 and compatibility with the current schema. Application rollback does not reverse migrations.
4. Before production migrations confirm approved backups, recovery permissions and restore target. Rehearse restore in isolation; check record counts, referential integrity, authorization and capacity. Never restore over a live database without authorization.
5. For credential exposure revoke/rotate affected credentials and invalidate sessions as appropriate; check Git history and logs. For incidents limit access, report to instructor and record outcome.
6. After grading and explicit approval, retain allowed evidence and backups, revoke unused OIDC grants and remove only the approved CEMS RG. Deletion destroys hosted data absent recovery.

Status: procedure authored; recovery rehearsal NOT EXECUTED.

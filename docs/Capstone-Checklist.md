# Capstone — submission checklist

## 25 points: repository
- [ ] Public GitHub URL opens in incognito; clone, restore, build, test work.
- [ ] Solution, migrations, source, xUnit tests, RTM.MD, CI/CD, README with live URL.
- [ ] Review lesson history, secrets, fictional data, and actual evidence.

## 50 points: demo (5–7 minutes, all UCs on live Azure URL)

| Segment | Show |
|---|---|
| 0:00–0:30 | Git clone, restore/build/test; actual output |
| 0:30–1:00 | CI trigger, successful run |
| 1:00–1:30 | Gated CD, remote release |
| 1:30–2:00 | UC-001 browse, search, Category, paging, details |
| 2:00–2:30 | UC-002 register/login/protected page/logout |
| 2:30–3:00 | UC-003 register; availability change |
| 3:00–3:30 | UC-004 Mine, cancel, capacity freed |
| 3:30–4:15 | UC-005 draft/create/edit/publish/cancel/delete eligible draft |
| 4:15–4:45 | UC-006 roster and current/remaining counts |
| 4:45–5:30 | UC-007 grant/remove Organizer; create/edit/delete unused Category |
| 5:30–6:00 | UC-008 all Events/paging/cancel foreign future Published Event |

## 25 points: continuous walkthrough (10–15 minutes; webcam picture-in-picture)
- Successful registration (5–8 min): inspect POST and token, routing, middleware, Identity, controller, `RegistrationService.TryRegisterAsync`, locked Event row, status/time/duplicate/count, SaveChanges, commit, redirect, count.
- Duplicate (3–4 min): open same Event in two tabs before first successful registration; submit stale second form, explain service duplicate guard and DB unique index, show unchanged count.
- Foreign Organizer Draft (2–3 min): Organizer A opens owned detail, replaces ID with Organizer B's Draft in `/Events/OwnedDetails/{id}`, explain `[Authorize]` and owner query; show 404 and no title or description.

Bonus: last seat with two separately authenticated browsers; explain row lock serialization and database duplicate conflict handling. Observe actual outcome (the last-seat loser normally gets Full, not a SQL exception). For safe unexpected error use a disposable local Production-mode run, temporarily introduce a fault and remove it after verifying generic HTTP 500. Never introduce fault into graded Azure host. Record safe redacted logs.

No reading a script; use this outline only. Both videos need clear audio/video and reviewed selectable CC, Public or Unlisted YouTube links. Test in incognito. Record your own face for walkthrough. Submit public repo, demo video, walkthrough video links.

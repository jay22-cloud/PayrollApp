# BD-005 - Drizzle schema and migration audit (deliverable folder)

Everything for BD-005 is in this folder. Copy it to the **root of the BlazeDiagnosis repo** on a new branch.

## What is in here
| Path | What |
|---|---|
| `docs/01-schema-audit-report.md` | The audit: 12 findings, evidence, decisions for the lead |
| `docs/02-migration-risk-table.md` | Risk table (required evidence) |
| `docs/03-remediation-plan.md` | Reviewed-plan draft (never resets a shared DB) |
| `docs/04-pr-description-and-issue-comment.md` | Paste-ready issue comment + PR text |
| `docs/05-migration-reset-plan-patch.md` | Replacement text for `docs/active/migration-reset-plan.md` |
| `scripts/audit_schema.py` | Static audit (no DB). Output saved in `evidence/audit-output.md` |
| `scripts/rehearse.sh` | Docker disposable-Postgres rehearsal (clean, upgrade, cross-tenant) |
| `sql/` | Fixture, probes, and **proposed** (not applied) safe 0001 / 0003 |
| `tests/` | Two Vitest files to copy into `apps/web/src/db/__tests__/` |
| `evidence/` | Audit output + verification-log template |
| `logbook/` | 200-hour logbook, 2-27 Nov 2026 (xlsx + md) |

## Headline findings
1. No `drizzle/meta/_journal.json`; three `0000_*` migrations (two identical, one stale).
2. `permission_audits`, `tenant_members`, `parts` are not in any migration (the app inserts into `permission_audits`).
3. `0001` fails on any non-empty `users` table and drops 5 tables.
4. 52 cross-tenant references are not enforced by the database; `users.tenant_id` has no FK.
5. Missing per-tenant unique keys (job/invoice/quote numbers, VIN) and 48 unindexed FK columns.

## What I did NOT do (you must do these)
My sandbox has no PostgreSQL, no Docker, no network and no `node_modules`, so I could not run SQL, `pnpm lint/typecheck/test/build`, or the new tests. The static audit is real output; everything marked `PROPOSED` or `[runtime check]` is **untested**.

## Your steps (in order)
1. `git checkout main && git pull && git checkout -b feature/BD-005-schema-migration-audit`.
2. Confirm your copy matches the live issue #97 and current `main` (my analysis used the zip you uploaded). If `main` changed the schema/migrations, re-run the audit script and update the report.
3. Copy this folder to the repo root. Copy `tests/*.ts` to `apps/web/src/db/__tests__/`.
4. Baseline: `pnpm install && pnpm lint && pnpm typecheck && pnpm test && pnpm build`. Write each real result into `evidence/verification-log.md` (copy the template). If the new tests fail to compile, fix imports/types - they were only syntax-checked.
5. Re-run `python3 BD-005-audit/scripts/audit_schema.py apps/web > BD-005-audit/evidence/audit-output.md` (should match mine).
6. Run `bash BD-005-audit/scripts/rehearse.sh` (needs Docker; uses its own throwaway container only). Compare with the expectations table in the log template. If any SQL errors, fix the SQL and record it - that is the point of a rehearsal. Do not point anything at a shared database.
7. Optional DB test: `docker run -d --rm --name bd005-t -e POSTGRES_PASSWORD=bd005 -p 55432:5432 postgres:16`, load the rehearsal scenario C + 0003 into it, then `TEST_DATABASE_URL=postgres://postgres:bd005@localhost:55432/upg2 pnpm test` (the DB test file only runs when that variable is set).
8. Replace `docs/active/migration-reset-plan.md` with `docs/05-...patch.md`. Optionally move `BD-005-audit/docs/` to `docs/active/bd-005/` (repo convention) and fix links.
9. Add screenshots of the rehearsal logs / test runs to the PR. Remove any secret or `.env` content (none is included).
10. Post the issue comment, push, open the PR from `docs/04`. Request review from the BlazeWebWorks technical lead. **Do not self-approve and do not copy the PROPOSED SQL into `apps/web/drizzle/`** - that needs lead sign-off.
11. Logbook: see below.

## Logbook (read this)
`logbook/BD-005-logbook.xlsx` covers Mon 2 Nov - Fri 27 Nov 2026: Mon-Sat in weeks 1-3, Mon-Fri in week 4 = 23 days, 200.0 hours (Mon-Thu 9h, Fri 8h, Sat 8h; week 4 has no Saturday). That is about 50 hours a week, which is heavy; it is the lightest split that reaches 200 h in the window. It is a **draft**: change hours and entries so they match what you actually did, and only sign what is true. Days after today (25-27 Nov) are planned, not done. Your supervisor signs, not you.

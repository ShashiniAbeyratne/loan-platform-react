# Project Context

## What this is
Loan Platform — a full-stack loan application processing system with React frontend and C# microservices backend.

## Tech stack
- **Frontend:** React (Vite + TypeScript + TailwindCSS + React Router + Zustand)
- **Backend:** C# Microservice (.NET Aspire + YARP + MassTransit)
- **Auth:** ASP.NET Core Identity + Duende IdentityServer
- **Database:** SQL Server
- **Deployment:** CDN + Separate API
- **Services:**
  - LoanApplication (Clean Architecture)
  - Risk Scoring (Clean Architecture)
  - Notifications (Vertical Slice)
  - DocumentManagement (Vertical Slice)

## Active feature
[Updated by /sdd-specify — current branch and spec path]

## Non-negotiables
- No shared DB between services — ever
- No direct project references across service projects
- No sync HTTP for cross-service commands — MassTransit events only
- Outbox pattern on all event-publishing services
- Free tier only — no paid infrastructure
- Any scope/requirement change requires human approval before work begins
- Human approval required before committing

## SDD Workflow

Always follow this sequence. **Never write implementation code before tasks.md is approved.**

### Feature workflow (default)
```
specify → clarify → plan → analyze → tasks → implement → standards → security → review → commit → push
```

### Epic workflow (large, cross-cutting features)
```
specify → clarify → plan → analyze → test → tasks → implement (parallel agents) → standards → security → review → commit → push
```

### Trivial workflow (small single-file changes)
```
specify → implement → standards → commit
```

### Bug fix workflow
```
/sdd-fix (Report → Analyze → Fix → Verify) → commit
```

### Brownfield onboarding (existing projects)
```
/sdd-audit → /sdd-constitution → then feature workflow
```

| Phase | Skill | Output |
|---|---|---|
| 0a | `/sdd-init` | Project scaffold + `.sdd/memory/project.md` |
| 0b | `/sdd-audit` | Brownfield project.md + constitution draft |
| 1 | `/sdd-constitution` | `.sdd/memory/constitution.md` |
| 2 | `/sdd-specify <idea>` | `.sdd/specs/<NNN>-<slug>/spec.md` (with complexity) |
| 3 | `/sdd-clarify` | `.sdd/specs/<NNN>-<slug>/clarifications.md` + changelog |
| 4 | `/sdd-plan <notes>` | `.sdd/specs/<NNN>-<slug>/plan.md` + `research.md` |
| 5 | `/sdd-analyze` | `.sdd/specs/<NNN>-<slug>/analysis.md` |
| 6 | `/sdd-test` | `.sdd/specs/<NNN>-<slug>/test-strategy.md` (Epics) |
| 7 | `/sdd-tasks` | `.sdd/specs/<NNN>-<slug>/tasks.md` (sprint plan for Epics) |
| 8 | `/sdd-implement` | Implementation code (parallel agents for Epics) |
| 9 | `/sdd-fix` | `.sdd/fixes/<NNN>-<slug>/` (bug fix track) |
| 10 | `/sdd-standards` | `.sdd/specs/<NNN>-<slug>/standards-review.md` |
| 11 | `/sdd-security` | `.sdd/specs/<NNN>-<slug>/security-review.md` |
| 12 | `/sdd-review` | `.sdd/specs/<NNN>-<slug>/review.md` |
| 13 | `/sdd-commit` | Commit + PR description |
| 14 | `/sdd-push` | Branch push + PR (worktree-aware) |

## Current status
Constitution configured 2026-06-12. Ready for feature work — run `/sdd-specify <idea>` to start.

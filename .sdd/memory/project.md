# Project Stack

## Project
**Name:** loan-platform-react
**Location:** C:\Users\shash\Projects\loan-platform-react

## Frontend
React (Vite + TypeScript + TailwindCSS + React Router + Zustand)

## Backend
C# Microservice (.NET Aspire + YARP + MassTransit)

## Services
| Service | Internal Architecture | Reason |
|---|---|---|
| LoanApplication | Clean Architecture | |
| Risk Scoring | Clean Architecture | |
| Notifications | Vertical Slice | |
| DocumentManagement | Vertical Slice | |

## Database
SQL Server

## Auth
ASP.NET Core Identity + Duende IdentityServer (custom OAuth2/OIDC auth service)

## Deployment pattern
CDN + Separate API (FE on CDN, API on app server)

## Architecture references
- templates/react/architecture.md
- templates/csharp-microservice/architecture.md
- templates/deployment/cdn-separate-api.md
- templates/constitutions/react.md
- templates/constitutions/csharp-microservice.md

## Hosting
- Frontend: Azure Static Web Apps
- API: Azure Container Apps

## Initialised
2026-06-11

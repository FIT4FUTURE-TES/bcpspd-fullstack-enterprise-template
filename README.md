# EnterpriseApp Full-Stack Enterprise Template

Production-ready enterprise starter: **.NET 8 Clean Architecture** + **Angular 21**

## Stack
| Layer | Technology |
|---|---|
| API | .NET 8, ASP.NET Core, Clean Architecture |
| Frontend | Angular 21, Tailwind CSS |
| Database | PostgreSQL (EF Core) |
| Cache | Redis |
| Object Storage | MinIO |
| Auth | JWT + MFA (TOTP) |
| Observability | Serilog, OpenTelemetry, Jaeger, Prometheus, Grafana |
| Email (dev) | MailHog |
| CI/CD | GitHub Actions |
| Container | Docker Compose |

## Quick Start
1. Run `docker-compose up -d` from `infra/`
2. Run `dotnet ef database update` from `services/api/`
3. Run `npm install && npm start` from `web/`

## Rename for your project
Find-replace `EnterpriseApp` / `enterpriseapp` throughout, or run `scripts/New-EnterpriseTemplate.ps1`.

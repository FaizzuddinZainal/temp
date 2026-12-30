# ECert Service — Program Documentation

Project: `projects/ECert` · Platform: .NET (ASP.NET Core) · Solution: `ECert.sln`

---

## 1. Purpose

ECert is a **.NET service that generates e-certificates (PDF) and emails them**
to customers. It produces a certificate document and sends it out, and also runs
a scheduled cron for recurring/batch certificate dispatch.

## 2. Architecture

ASP.NET Core Web API project (`ECert/ECert/`):

```
ECert/
 ├── Controllers/   — ECertController (route: /ecert)
 ├── Services/      — EmailService, PdfService, DbService, LogService
 ├── Crons/         — CronJob (scheduled batch)
 ├── Helpers/       — request validation / helpers
 ├── Models/        — request/response models (e.g. ECertSendRequest)
 ├── Assets/, Templates — certificate/email templates & static assets
 ├── appsettings.json / appsettings.Development.json — configuration
 └── Program.cs     — app host / DI wiring
```

Dependency-injected services: `EmailService` (SMTP send), `PdfService` (PDF
generation), `DbService` (data access), `LogService` (file logging, toggled by
`LogSettings:Log`).

### Service architecture (Mermaid)

```mermaid
flowchart LR
    client["Caller"]
    cron["CronJob (scheduled)"]
    subgraph app["ECert (.NET ASP.NET Core)"]
      ctrl["ECertController /ecert/send, /ecert/pdf"]
      pdf["PdfService"]
      email["EmailService"]
      db["DbService (Dapper)"]
    end
    smtp["SMTP server"]
    sql[("SQL Server<br/>(via stored procedures)")]

    client --> ctrl
    cron --> db
    ctrl --> pdf
    ctrl --> email --> smtp
    ctrl --> db
    db -- "EXEC stored procedures" --> sql
```

### Data source

ECert talks to **SQL Server via stored procedures** using Dapper
(`DbService.Query` / `QueryFirstOrDefault` with `CommandType.StoredProcedure`,
connection string `SQLString`). The table/column schema lives **in the database**
(behind the stored procedures), not in this repository, so no ER table diagram
can be derived from the code. Outbound email goes via SMTP (`EmailService`).

## 3. Endpoints

Base route: `/ecert`

| Method | Path | Purpose |
|---|---|---|
| POST | `/ecert/send` | Generate the e-cert and email it to the customer |
| POST | `/ecert/pdf` | Generate/return the e-cert PDF |

Request model example: `ECertSendRequest` (includes `EmailAddress`). Requests are
validated (`ValidateRequest`) before processing; invalid input returns 400 Bad
Request with a message.

## 4. Logic

- **`/ecert/send`** — validates the request, generates the certificate PDF via
  `PdfService`, and sends it via `EmailService`; logs the request/outcome via
  `LogService` when logging is enabled.
- **`/ecert/pdf`** — generates and returns the PDF document.
- **CronJob** — scheduled task for automated/batch certificate generation and
  dispatch (reads due records via `DbService`).

## 5. Build & run

.NET project — build/run with the .NET SDK:
```
dotnet build projects/ECert/ECert.sln
dotnet run   --project projects/ECert/ECert/ECert.csproj
```
Configuration is in `appsettings.json` (SMTP/email, database, logging,
certificate settings). Deployed as an ASP.NET Core service.

> Note: routes captured from `ECertController`; request/response fields are in the
> `ECert/Models` classes. This is a .NET service, not part of the Java rate-api
> stack.

---

# API Contract — Development Specification

> Build-level contract, verified against source. ASP.NET Core; base route
> `/ecert`. Generates a certificate PDF and emails it (or returns the PDF).

## 1. POST /ecert/send

Generates the e-cert and emails it to `EmailAddress`.

### Request body (`ECertSendRequest` : `ECertRequest`) — all String (nullable)

| Field | Mandatory | Notes |
|---|---|---|
| `EmailAddress` | Y | valid email format (else 400) |
| `ShortName` | Y | customer short name |
| `IdNumber` | Y | |
| `ProductCategory` | Y | |
| `Tenure` | Y | must parse to a valid duration (else 400) |
| `EmailType` | N | |
| `PlacementDate`, `RenewalDate`, `MaturityDate` | N | |
| `CertificateNumber` | N | |
| `CustomerName1Primary`, `CustomerName2Joint`, `CustomerName3Joint`, `CustomerName4Joint` | N | |
| `AccountNumber`, `AccountGroup` | N | |
| `PrincipalAmount`, `ProfitAmount`, `ProfitRate`, `ProfitDisposition`, `CreditToAccount` | N | |
| `ExtractDate`, `ExtractTime`, `UserId` | N | CBS extraction metadata |

### Responses
- `200 OK` → `{ "message": "Email sent to <EmailAddress>" }`
- `400 Bad Request` → `{ "message": "<validation error>" }` (invalid email / missing
  ShortName / IdNumber / ProductCategory / invalid Tenure)
- `500` → `{ "message": "SendEcert exception: <detail>" }`

## 2. POST /ecert/pdf

Generates and returns the certificate PDF (base64).

### Request body (`ECertRequest`)
Same fields as above **except** `EmailAddress` (not required; this is PDF-only).
Mandatory: `ShortName`, `IdNumber`, `ProductCategory`, `Tenure`.

### Responses
- `200 OK` → `{ "FileName": "<file>.pdf", "Base64": "<base64 pdf>" }`
- `400 Bad Request` → `{ "message": "<validation error>" }`
- `500` → `{ "message": "GeneratePDF exception: <detail>" }`

## Validation rules (`ValidateRequest`)
- EMAIL action: `EmailAddress` must be a valid email.
- `ShortName`, `IdNumber`, `ProductCategory` required.
- `Tenure` must map to a valid duration (not "N/A").

## Backend / config
- `EmailService` (SMTP), `PdfService` (PDF render from templates/assets),
  `DbService` (SQL Server **stored procedures** via Dapper, connection string
  `SQLString`), `LogService` (file logging gated by `LogSettings:Log = "Y"`).
- A `CronJob` performs scheduled/batch certificate dispatch.
- Table schema lives in the database (behind the SPs), not in the repo.

---

# Non-Functional Requirements (NFR) & Open Items

> Placeholders for build/sign-off. **TBD** = needs business/ops input;
> **(as-built)** = reflects current code/config.

## Security & access
- Authentication / authorization: **TBD** (no auth visible in the controller — confirm gateway/mTLS).
- Transport (HTTPS/TLS): **TBD — confirm hosting config**
- Secrets (SQL connection string, SMTP creds in `appsettings.json`): **TBD — move to secret store**
- Data sensitivity: generates certificates with customer name/ID/amounts — **PII/sensitive**.

## Performance & capacity
- Throughput / concurrency, response-time SLA: **TBD**
- PDF generation cost per request: **TBD — benchmark**

## Availability & resilience
- Target availability: **TBD**
- SQL Server / SMTP unavailable handling: **(as-built)** returns 500 + logs; support email on error.
- Retry policy for email/DB: **TBD**

## Observability
- Logging: **(as-built)** file logging via `LogService` (gated by `LogSettings:Log`).
- **Ensure PII is not logged** (requests are serialized to log when enabled): **TBD — review**
- Log retention, metrics, health, alerting: **TBD**

## Data
- Data source: **(as-built)** SQL Server via **stored procedures** (Dapper, `SQLString`).
- Table/SP schema: **external to repo — TBD document**
- Retention of generated certificates/logs: **TBD**

## Environments & deployment
- `appsettings.json` / `appsettings.Development.json`; CI/CD: **TBD**
- Hosting (IIS/Kestrel/service) & scaling: **TBD**
- CronJob schedule/frequency: **TBD — confirm**

## Open items / assumptions
- Full validation rules & product-category list: **TBD**
- Acceptance criteria / test cases per endpoint: **TBD**

# Enterprise Data Hub & Configurable Workflow Engine

A .NET 10, ASP.NET Core Web API, Entity Framework Core, and SQL Server business application featuring **database-driven multi-stage approval routing**, **automated SLA escalation**, **supplier transaction ingestion**, and an **interactive web dashboard**.

---

## Architecture Overview

Unlike traditional approval systems that hardcode `if/else` approval rules in C#, this engine separates **Workflow Definitions** (configurable blueprints stored in SQL Server) from **Workflow Instances** (live requests moving through stages). Administrators can create new approval workflows, adjust Rand thresholds, add executive tiers, and modify escalation SLAs directly from the UI or Admin API without recompiling code.

---

## Key Features

### 1. Configurable Enterprise Workflow Engine
- **Dynamic Threshold Routing:** Evaluates submitted requests against SQL Server stage rules (`WorkflowDefinitions` and `WorkflowStages`) based on amount (ZAR) and sequence order.
  - *Example (`PurchaseOrder` >= R75,000):* `Department Manager` -> `Financial Manager` -> `Director`
  - *Dynamic Extension:* Adding a 4th tier (`CEO >= R150,000`) via the Admin UI or API immediately updates routing for subsequent high-value submissions with zero C# changes.
- **Admin Configuration API (`/api/workflow-admin`):** Create workflow blueprints, add or update approval stages, configure monetary thresholds, and define SLA hours via REST endpoints or the browser dashboard.
- **Automated SLA Escalation (`WorkflowEscalationWorker`):** A .NET `BackgroundService` (`IHostedService`) periodically monitors active approvals against each stage's `EscalationHours` rule, automatically flags overdue items as `Escalated`, and records system audit entries.
- **Chronological Audit Trail (`WorkflowActionLogs`):** Logs every submission, stage approval, rejection, SLA escalation, approver identity, timestamp, and comment.

### 2. Supplier & Transaction Ingestion Pipeline
- **Suppliers API (`/api/suppliers`):** REST endpoints backed by unique SQL Server index constraints on `SupplierCode`.
- **Idempotent Transaction Import (`/api/transactions/import`):** Validates supplier existence and positive Rand amounts while preventing duplicate `(SupplierID, TransactionReference)` imports at both the service and database index levels.

### 3. Interactive Web Dashboard (`wwwroot/index.html`)
- Live KPI summary cards (`Outstanding`, `Escalated`, `Completed`, `Rejected`)
- Dynamic approval request submission form with real-time calculated approval route feedback
- One-click `Approve`, `Reject`, and chronological `History` audit trail modal
- Live SQL Workflow Rules viewer and `+ Add Stage` configuration modal

---

## Tech Stack

- **Backend:** .NET 10, ASP.NET Core Web API, C#
- **ORM & Database:** Entity Framework Core 10, SQL Server
- **Background Processing:** .NET `BackgroundService` (`IHostedService`)
- **Frontend:** HTML5, CSS3, Vanilla JavaScript (zero external build step)

---

## Getting Started

### Prerequisites
- [.NET 10 SDK](https://microsoft.com)
- SQL Server (LocalDB, Express, or Developer Edition)

### Setup & Run
1. **Clone the repository:**
   ```bash
   git clone <your-repository-url>
   cd EnterpriseDataHub
   ```

2. **Configure your SQL Server connection string** in `appsettings.json`:
   ```json
   "ConnectionStrings": {
     "EnterpriseDataHubDB": "Server=localhost;Database=EnterpriseDataHubDB;Trusted_Connection=True;TrustServerCertificate=True;"
   }
   ```

3. **Run the application:**
   ```bash
   dotnet run
   ```
   *In Development mode, `DatabaseInitializer` automatically applies all EF Core migrations and seeds default suppliers and the Purchase Order approval workflow on first startup.*

4. **Open the Dashboard:**
   Navigate to `https://localhost:7205/index.html` in your browser.

---

## Core API Endpoints

| Method | Endpoint | Description |
| :--- | :--- | :--- |
| `GET` | `/api/workflows/dashboard` | Returns KPI summary counts, active queue, and full audit logs |
| `POST` | `/api/workflows/submit` | Submits a request and calculates its dynamic approval route |
| `POST` | `/api/workflows/{id}/approve` | Approves the current stage and advances to the next approver |
| `POST` | `/api/workflows/{id}/reject` | Rejects the workflow and logs the decision |
| `GET` | `/api/workflow-admin/definitions` | Lists all configured workflow blueprints and threshold stages |
| `POST` | `/api/workflow-admin/definitions` | Creates a new workflow blueprint |
| `POST` | `/api/workflow-admin/stages` | Adds a new threshold stage to an existing workflow |
| `POST` | `/api/transactions/import` | Validates and imports a supplier transaction |
| `GET` | `/api/suppliers` | Lists all registered suppliers |
| `POST` | `/api/suppliers` | Registers a new supplier |


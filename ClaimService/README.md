# ClaimsProcessor Interview Exercise

This repository contains a full-stack claims settlement exercise for a 10-15 minute pull request desk review.

## Review Task

Review the open pull request against `main`. The pull request proposes claim submission and settlement behavior in the backend and a live claims-search panel in the Angular frontend.

Inspect the diff as you would inspect a production pull request. Identify correctness, maintainability, and test coverage issues. For each finding, explain the defect and the production consequence. Do not implement fixes during the review.

## Repository Layout

- `backend/ClaimService.Api`: .NET 8 Minimal API claim producer
- `backend/ClaimService.Worker`: claim settlement consumer
- `backend/ClaimService.Contracts`: claim event contracts
- `backend/ClaimService.Infrastructure`: EF Core entities and in-memory database
- `frontend/ClaimAgentApp`: Angular 17+ standalone agent application

## Local Build

```bash
dotnet build ClaimService.sln
cd frontend/ClaimAgentApp
npm install
npm run build
```

No live Azure Service Bus or database connection is required. The exercise uses in-memory infrastructure and local frontend stubs.

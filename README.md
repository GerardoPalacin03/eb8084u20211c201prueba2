# Luz del Sur Grid Operations API

## Overview

RESTful API that manages the operational state of the electric distribution feeders and the dispatch
of outage attention orders of Luz del Sur. Built with C#, .NET 10, ASP.NET Core, Entity Framework Core
and MySQL, following Domain-Driven Design and CQRS.

## Authorship

Palacin Lazo Gerardo Valentin (u20211c201), NRC 8084.

Repository: https://github.com/GerardoPalacin03/eb8084u20211c201prueba2

## Bounded contexts

| Context | Content |
|---------|---------|
| `Substations` | `DistributionFeeder` aggregate and the handler of `OutageDispatchStartedEvent` |
| `Outages` | `OutageDispatchOrder` aggregate and `OutageDispatchStartedEvent` |
| `Shared` | Base elements: repositories, unit of work, result, events, persistence and localization |

## Endpoints

| Method | URL | Success |
|--------|-----|---------|
| POST | `/api/v1/outage-dispatch-orders` | 201 |
| GET | `/api/v1/distribution-feeders` | 200 |

## Run

1. Install the .NET 10 SDK and MySQL 8.
2. Set your MySQL password in `LuzDelSur.GridOperations.u20211c201prueba2/appsettings.json`.
3. Drop the `luzdelsur_ops` schema if it already exists from another project.
4. Run the `http` profile. The schema and the initial feeders are created on startup.
5. Open `/scalar/v1`.

## Assumptions

- `EOrderStatus` values are `Pending`, `InProgress`, `Completed` and `Cancelled`.
- Each order has a `DispatchOrderId` (GUID), the value stored in `ActiveDispatchOrderId`.
- A feeder with an active dispatch order rejects new orders (409).
- `reportedAt` is interpreted as UTC
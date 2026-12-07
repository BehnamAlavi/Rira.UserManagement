
# User Management System
## Clean Architecture | Event Sourcing | CQRS

A User Management module designed using Clean Architecture, Event Sourcing (ES), and Command Query Responsibility Segregation (CQRS) principles.

The system separates business logic, command processing, query processing, and infrastructure concerns to provide a maintainable, scalable, and extensible architecture.

---

## Table of Contents

- [Overview](#overview)
- [Architecture](#architecture)
- [Project Structure](#project-structure)
- [Domain Layer](#domain-layer)
- [Command Side](#command-side-write-model)
- [Query Side](#query-side-read-model)
- [Event Sourcing](#event-sourcing)
- [Event Store and Projections](#event-store-and-projections)
- [Consistency and Concurrency](#consistency-and-concurrency)
- [Error Handling](#error-handling)
- [Testing Strategy](#testing-strategy)
- [Design Principles](#design-principles)

---

## Overview

The User Management module follows a domain-centric architecture in which business rules are encapsulated within the Domain Layer.

The architecture combines three main concepts:

- **Clean Architecture:** Separates business logic from external frameworks and infrastructure.
- **Event Sourcing (ES):** Persists state changes as an immutable sequence of domain events.
- **CQRS:** Separates write operations (Commands) from read operations (Queries).

### Key Features

- Domain-driven business logic.
- Event-based state management.
- Independent Command and Query models.
- Immutable domain events.
- Aggregate-based consistency.
- Event-driven read model projections.
- Optimistic concurrency control.
- Extensible and testable architecture.

---

## Architecture

The solution follows a layered architecture with a clear dependency direction toward the Domain Layer.

```text
                    API Layer
                        |
                        v
                Application Layer
                  /           \
                 v             v
          Command Side     Query Side
                 |             |
                 v             v
            Domain Layer    Read Models
                 |             ^
                 v             |
             Event Store       |
                 |             |
                 v             |
          Event Dispatcher ----+
                 |
                 v
             Projections
                 |
                 v
             Read Database
```

### Architectural Responsibilities

| Layer | Responsibility |
|---|---|
| API | Exposes application endpoints |
| Application | Coordinates application use cases |
| Domain | Contains business rules and domain events |
| Command Side | Handles state-changing operations |
| Query Side | Handles read operations |
| Infrastructure | Implements persistence and integrations |
| Event Store | Persists immutable domain events |
| Projections | Transform events into read models |
| Read Database | Stores optimized query data |

---

## Project Structure

Suggested solution structure:

```text
src/
├── UserManagement.API/
│   ├── Controllers/
│   ├── Middleware/
│   └── Program.cs
│
├── UserManagement.Application/
│   ├── Commands/
│   │   ├── CreateUser/
│   │   ├── UpdateUser/
│   │   ├── ActivateUser/
│   │   ├── DeactivateUser/
│   │   └── DeleteUser/
│   │
│   ├── Queries/
│   │   ├── GetUserById/
│   │   ├── GetAllUsers/
│   │   └── SearchUsers/
│   │
│   ├── Interfaces/
│   └── Behaviors/
│
├── UserManagement.Domain/
│   ├── Aggregates/
│   ├── Entities/
│   ├── ValueObjects/
│   ├── Events/
│   ├── Exceptions/
│   └── Specifications/
│
├── UserManagement.Infrastructure/
│   ├── EventStore/
│   ├── Persistence/
│   ├── Repositories/
│   ├── Messaging/
│   └── Projections/
│
└── UserManagement.ReadModel/
    ├── Models/
    ├── Queries/
    └── Persistence/

tests/
├── UserManagement.UnitTests/
├── UserManagement.IntegrationTests/
└── UserManagement.ArchitectureTests/
```

---

## Domain Layer

The Domain Layer represents the core of the User Management module.

It encapsulates business rules and ensures that user state transitions are valid.

### User Aggregate

The User Aggregate is responsible for maintaining the consistency of user-related operations.

Typical responsibilities include:

- Creating users.
- Updating user information.
- Activating users.
- Deactivating users.
- Deleting users.

### Domain Events

Business state transitions are represented through domain events.

| Event | Description |
|---|---|
| UserCreated | A new user has been created |
| UserUpdated | User information has been updated |
| UserActivated | A user has been activated |
| UserDeactivated | A user has been deactivated |
| UserDeleted | A user has been deleted |

---

## Command Side (Write Model)

The Command Side handles all operations that modify user state.

Commands express the intention to perform a business operation.

### Available Commands

```text
CreateUserCommand
UpdateUserCommand
ActivateUserCommand
DeactivateUserCommand
DeleteUserCommand
```

### Command Processing Flow

```text
        Command
           |
           v
     Command Handler
           |
           v
     Load Aggregate
           |
           v
    Execute Business Rules
           |
           v
     Generate Events
           |
           v
       Event Store
```

### Command Responsibilities

1. Receive and validate commands.
2. Load the corresponding aggregate.
3. Execute domain operations.
4. Enforce business invariants.
5. Generate domain events.
6. Persist events.
7. Make events available for downstream processing.

Commands must not directly update the read database.

---

## Query Side (Read Model)

The Query Side handles data retrieval without modifying application state.

It uses read models optimized for querying and reporting.

### Available Queries

```text
GetUserByIdQuery
GetAllUsersQuery
SearchUsersQuery
GetActiveUsersQuery
```

### Example Read Model

```json
{
  "id": "user-001",
  "firstName": "John",
  "lastName": "Doe",
  "email": "john@example.com",
  "status": "Active",
  "createdAt": "2026-01-01T10:00:00Z"
}
```

### Query Processing Flow

```text
       Query
          |
          v
     Query Handler
          |
          v
     Read Database
          |
          v
       User DTO
          |
          v
     API Response
```

The Query Side does not need to reconstruct aggregates from the Event Store for normal read operations.

---

## Event Sourcing

Event Sourcing is used to persist the history of user state changes.

Instead of storing only the latest state, the system stores the sequence of events that produced that state.

### Example Event Sequence

```text
UserCreated
     |
     v
UserProfileUpdated
     |
     v
UserActivated
     |
     v
UserDeactivated
```

The current state of the User Aggregate can be reconstructed by replaying its events.

### Example Event Structure

```json
{
  "eventId": "evt-001",
  "aggregateId": "user-001",
  "eventType": "UserCreated",
  "eventVersion": 1,
  "aggregateVersion": 1,
  "occurredAt": "2026-01-01T10:00:00Z",
  "data": {
    "firstName": "John",
    "lastName": "Doe",
    "email": "john@example.com"
  }
}
```

### Event Metadata

Each event should contain relevant metadata:

- Event ID
- Aggregate ID
- Event Type
- Event Version
- Aggregate Version
- Timestamp
- Event Payload

Events should be immutable after persistence.

---

## Event Store and Projections

The Event Store is responsible for persisting domain events.

Projections consume these events and transform them into read models.

### Projection Flow

```text
        Event Store
             |
             v
        Domain Events
             |
             v
      Event Dispatcher
             |
             v
      Projection Handler
             |
             v
       Read Database
             |
             v
         Read Model
```

### Projection Responsibilities

- Consume relevant events.
- Transform events into read-model data.
- Maintain query-oriented representations.
- Handle duplicate event delivery safely.
- Support projection rebuilding when necessary.

Projection handlers should be idempotent.

---

## Consistency and Concurrency

The system follows eventual consistency between the Event Store and the read database.

When a command succeeds, its events are persisted first. The read model is subsequently updated through event processing.

Therefore, a query immediately following a successful command may temporarily return an older state.

### Important Considerations

- Optimistic concurrency control.
- Aggregate version validation.
- Idempotent event processing.
- Event retry mechanisms.
- Failed projection handling.
- Event processing monitoring.
- Reliable event publishing using an Outbox Pattern when required.

---

## Error Handling

The application distinguishes between validation, domain, and infrastructure errors.

| Error Category | Example |
|---|---|
| Validation Error | Invalid email address |
| Business Rule Violation | Invalid user state transition |
| Not Found | User does not exist |
| Concurrency Conflict | Aggregate version mismatch |
| Infrastructure Error | Event Store unavailable |

Domain exceptions should be translated into appropriate application-level or API-level responses.

---

## Testing Strategy

The solution supports multiple testing levels.

### Unit Tests

- Aggregate business rules.
- Command validation.
- Domain event generation.
- Event replay.
- Projection logic.

### Integration Tests

- Event Store persistence.
- Command processing.
- Event dispatching.
- Projection execution.
- Read database synchronization.

### Architecture Tests

- Domain independence from infrastructure.
- Dependency direction enforcement.
- Separation of Command and Query responsibilities.

---

## Design Principles

The architecture follows these principles:

1. **Separation of Concerns:** Each layer has a clearly defined responsibility.
2. **Dependency Inversion:** Inner layers do not depend on infrastructure implementations.
3. **Domain Independence:** Business logic remains independent of external frameworks.
4. **CQRS:** Write and read responsibilities are separated.
5. **Event Sourcing:** State changes are represented through immutable events.
6. **Single Responsibility:** Components focus on specific application responsibilities.
7. **Eventual Consistency:** Read models are updated through event processing.
8. **Testability:** Domain behavior can be tested independently.

---

## Future Enhancements

The architecture can be extended to support:

- Role and Permission Management.
- User Authentication and Authorization.
- Audit Logging.
- User Profile Management.
- External Identity Provider Integration.
- Notification Management.
- Advanced User Search and Filtering.

---

## Conclusion

The User Management module combines Clean Architecture, Event Sourcing, and CQRS to establish a maintainable and extensible foundation.

By separating domain logic, write operations, read operations, and infrastructure concerns, the solution supports independent component evolution while preserving the complete history of user state changes.

The architecture provides a solid foundation for building reliable, scalable, and domain-oriented applications.

# Financial Application - Event Sourcing & CQRS with .NET 8

This project is a production-ready implementation of a Simple Financial Account system using Domain-Driven Design (DDD), Event Sourcing, and CQRS patterns.

## Features
- **Event Sourcing**: All state changes are persisted as a sequence of events.
- **CQRS**: Separated command (write) and query (read) models.
- **DDD**: Rich domain model with Aggregate Roots and Value Objects.
- **Concurrency**: Optimistic concurrency control in the Event Store.
- **Projections**: Real-time read model updates using MediatR notifications.

## Prerequisites
- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

## Installation & Running

1. Clone or extract the project files into a folder.
2. Open a terminal in that folder.
3. Restore dependencies:
    dotnet restore
4. Run the application:
    dotnet run

The application will start, and the Swagger UI will be available at:
`http://localhost:5000/swagger` or `https://localhost:5001/swagger`

## API Usage Examples

### 1. Open a New Account
`POST /api/accounts`
    {
      "owner": "John Doe",
      "currency": "USD",
      "initialBalance": 1000
    }

### 2. Deposit Funds
`POST /api/accounts/{id}/deposit`
    500.00

### 3. Withdraw Funds
`POST /api/accounts/{id}/withdraw`
    200.00

### 4. Get Account Status (Query Model)
`GET /api/accounts/{id}`

## Project Structure
- `Domain/`: Core business logic, Aggregate Roots, Value Objects, and Event definitions.
- `Application/`: MediatR Commands and Command Handlers.
- `Infrastructure/`: 
  - `EventStore/`: Implementation of the event persistence logic.
  - `Projections/`: Logic for building and storing the Read Model (Query side).
- `API/`: REST Controllers.

## Troubleshooting
- **400 Bad Request**: This usually occurs if you try to withdraw more than the available balance or provide negative amounts.
- **404 Not Found**: Ensure the GUID provided in the URL for Deposit/Withdraw matches the ID returned from the Open Account call.
- **Concurrency Errors**: If two requests update the same account simultaneously, the version check will trigger a ConcurrencyException.

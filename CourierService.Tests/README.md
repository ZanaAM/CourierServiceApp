# CourierService.Tests

This project contains xUnit tests for the CourierService application.

## How to run

```bash
dotnet restore
dotnet test
```

> Ensure the main project compiles. If some application files are missing locally, align namespaces and references.

## Structure

- `Handlers/CalculateCostHandlerTests.cs`
- `Handlers/EstimateTimeHandlerTests.cs`

We use **Moq** to mock dependencies and **FluentAssertions** for readable assertions.

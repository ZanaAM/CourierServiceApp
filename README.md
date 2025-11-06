## Courier Service App

A .NET 8 console application to calculate total delivery cost and estimate delivery times for packages, with support for offer codes and basic in-memory persistence.

### Prerequisites

- .NET SDK 8.0+
- (Optional) Docker Desktop if you want to run via Docker

### Repository Structure

- `CourierService` — Console app entrypoint (`Program.cs`)
- `CourierService.Application` — Application layer (handlers, DTOs, interfaces)
- `CourierService.Domain` — Domain layer (entities, services, interfaces)
- `CourierService.Inrfrastructure` — DI and data (EF Core in-memory DB, repositories)
- `CourierService.Tests` — xUnit test suite

### Quick Start

- Restore dependencies:
hell
dotnet restore- Build all projects:
hell
dotnet build- Run the console app:
hell
dotnet run --project .\CourierService\CourierService.Console.csproj- Run tests:
hell
dotnet test### Running from Visual Studio / Rider

- Open the solution: `CourierService\CourierService.sln`
- Set `CourierService` (console) as the startup project
- Press Run/Debug

### How It Works (Interactive Flow)

1) Select a challenge option:
- 1 Total Delivery Cost
- 2 Delivery Time Estimation

2) Enter base delivery cost and number of packages:
- Format: `<baseCost> <packageCount>`
- Example: `100 3`

3) Enter each package on a new line:
- Format: `<PackageID> <WeightKg> <DistanceKm> [OfferCode]`
- Example inputs:
  - `PKG1 50 30 OFR001`
  - `PKG2 75 125 OFR003`
  - `PKG3 175 100` (no offer code; use `NA` or omit)

4) If you selected option 2 (Delivery Time Estimation), enter vehicle info:
- Format: `<numberOfVehicles> <maxSpeedKmPerHr> <maxCarriableWeightKg>`
- Example: `2 70 200`

5) Results are printed as:
- Option 1: `<PackageID> <Discount> <TotalCost>`
- Option 2: `<PackageID> <Discount> <TotalCost> <DeliveryTimeHours>`

Offer codes available:
- `OFR001`: 10% off (< 200km, 70–200kg)
- `OFR002`: 7% off (50–150km, 100–250kg)
- `OFR003`: 5% off (50–250km, 10–150kg)

Notes:
- All numeric values must be valid numbers.
- Weights and distances must be > 0.
- For offer code, `NA` is treated as no code.

### Sample Session

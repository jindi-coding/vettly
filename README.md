# Vettly

Vettly is a .NET-based solution that implements a clean architecture design pattern for managing student and department data. The solution is built using Azure Functions for the API layer and follows best practices for enterprise application development.

## Project Structure

The solution is organized into multiple projects, each with a specific responsibility:

### Core Projects

- **Vettly.Entities**: Contains the domain entities
  - `BaseEntity`: Base class for all entities with common properties
  - `DepartmentEntity`: Represents department information
  - `StudentEntity`: Represents student information
  - `ApplicationUserEntity`: Handles user account data

- **Vettly.Interface**: Defines contracts and interfaces
  - `IRepositoryBase<T>`: Generic repository interface for data operations
  - `IUnitOfWork`: Interface for transaction management

### Infrastructure Projects

- **Vettly.Repository**: Implements data access and persistence
  - Contains repository implementations
  - Handles database operations

- **Vettly.Common**: Shared utilities and common functionality
- **Vettly.Utilities**: Helper classes and utility functions

### Application Layer

- **Vettly.Service**: Business logic implementation
- **Vettly.Dto**: Data Transfer Objects
- **Vettly.Mapping**: Object mapping configurations

### Presentation Layer

- **Vettly.API**: Azure Functions-based API
  - RESTful endpoints
  - HTTP trigger functions
  - Health check endpoints

## Key Features

- Clean Architecture implementation
- Azure Functions serverless architecture
- Entity Framework Core for data access
- Generic Repository Pattern
- Unit of Work Pattern
- Audit trailing (CreatedDate, UpdatedDate, etc.)
- Soft delete functionality (IsActive flag)

## Technical Stack

- .NET Core
- Azure Functions
- Entity Framework Core
- Microsoft.Azure.WebJobs
- Newtonsoft.Json

## Getting Started

### Prerequisites

- .NET SDK
- Visual Studio 2022 or later
- Azure Functions Core Tools
- Azure subscription (for deployment)

### Build and Run

1. Clone the repository
2. Open the solution in Visual Studio
3. Restore NuGet packages:
```powershell
dotnet restore
```

4. Build the solution:
```powershell
dotnet build
```

5. Run the API locally:
```powershell
cd Vettly.API
func start
```

## Project Structure Details

### Entity Framework Models

All entities inherit from `BaseEntity` which includes:
- Id (Primary Key)
- CreatedUser
- UpdatedUser
- CreatedDate
- UpdatedDate
- IsActive (for soft delete)

### Repository Pattern

The `IRepositoryBase<T>` interface provides generic CRUD operations:
- CreateAsync
- AddRangeAsync
- Remove
- RemoveRange
- GetAllAsync
- GetAsync

Each method supports:
- Predicate filtering
- Include navigation properties
- NoTracking queries
- Split queries

## Contributing

1. Fork the repository
2. Create a feature branch
3. Commit your changes
4. Push to the branch
5. Create a Pull Request

## License

This project is licensed under the MIT License - see the LICENSE file for details.

## Contact

Project Owner: NdumisoButhelezi

## Acknowledgments

- Azure Functions documentation
- Entity Framework Core documentation
- Clean Architecture principles by Robert C. Martin

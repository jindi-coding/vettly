---
name: vettly-dotnet-standards
description: Use whenever writing C# code in the Vettly .NET backend. Enforces layer rules, naming conventions, XML docs, security, database standards, and testing patterns per the project spec.
---

# Vettly .NET Coding Standards

Mandatory standards for every C# change in this backend solution.

## Layer Rules

| Project | Allowed | Forbidden |
|---|---|---|
| `Vettly.Web` | Controllers, middleware, filters, DI wiring, OpenAPI | Business logic, direct DB access |
| `Vettly.Service` | Workflow orchestration, business rules, Mapster calls | Returning entities, injecting DbContext |
| `Vettly.Interface` | Service and repository interface definitions | Implementations |
| `Vettly.Repository` | EF Core queries, RepositoryBase implementations | Business rules, branching on business state |
| `Vettly.Data` | DbContext, EF configurations, migrations, seeders | Business logic |
| `Vettly.Entities` | Persistence models, `BaseEntity` subclasses | Logic, service calls |
| `Vettly.Dto` | Plain request and response DTO classes | Logic, EF references |
| `Vettly.Validations` | FluentValidation validators | DB calls, service calls |
| `Vettly.Mapping` | Mapster configuration | Logic |

## Naming Conventions

| Type | Convention | Example |
|---|---|---|
| Classes, interfaces, enums | PascalCase | `WorkerProfileService`, `IHiringService` |
| Methods | PascalCase, verb-first | `GetWorkerProfileAsync`, `SendHireRequestAsync` |
| Parameters, local variables | camelCase | `workerId`, `hiringRequest` |
| Private fields | `_camelCase` | `_unitOfWork`, `_logger` |
| Async methods | Must end in `Async` | `CreateSubscriptionAsync` |
| Request DTOs | `{Action}{Domain}RequestDto` | `CreateHireRequestDto.cs` |
| Response DTOs | `{Domain}ResponseDto` | `WorkerProfileResponseDto.cs` |
| Validators | `{RequestDtoName}Validator` | `CreateHireRequestDtoValidator.cs` |
| Entities | `{Domain}Entity` | `ProfileEntity.cs` |

## Method Documentation

Every `public` method on services, repositories, and controllers **must** have XML docs.

### Format

```csharp
/// <summary>
/// [One sentence, present-tense verb, describes WHAT not HOW]
/// </summary>
/// <param name="paramName">[What the value represents]</param>
/// <returns>[What is returned; state when null is possible]</returns>
/// <exception cref="UnauthorizedAccessException">[When this is thrown]</exception>
```

### Examples

**Service method:**
```csharp
/// <summary>
/// Searches for verified workers matching the provided filters and returns a paged result.
/// </summary>
/// <param name="request">Search criteria including occupation, location radius, availability, and pagination.</param>
/// <param name="employerId">The employer performing the search; controls which profiles are marked as unlocked.</param>
/// <returns>A paged collection of worker summaries ordered by demand score descending.</returns>
Task<PagedResult<WorkerSearchResultResponseDto>> SearchWorkersAsync(
    WorkerSearchRequestDto request, Guid employerId);
```

**Repository method:**
```csharp
/// <summary>
/// Returns the hire request with the given identifier, including its current status history.
/// </summary>
/// <param name="hireRequestId">The unique identifier of the hire request.</param>
/// <returns>The hire request entity, or null if no record exists with the given ID.</returns>
Task<HireRequestEntity?> GetWithStatusHistoryAsync(Guid hireRequestId);
```

**Controller action:**
```csharp
/// <summary>
/// Submits a new hire request from the authenticated employer to the specified worker.
/// </summary>
/// <param name="request">The hire request details including worker ID, occupation, and start date.</param>
/// <returns>The created hire request with its initial status.</returns>
/// <response code="201">Hire request created successfully.</response>
/// <response code="400">Validation failed or worker is not available.</response>
[HttpPost]
[ProducesResponseType(typeof(HireRequestResponseDto), StatusCodes.Status201Created)]
[ProducesResponseType(StatusCodes.Status400BadRequest)]
public async Task<ActionResult<HireRequestResponseDto>> CreateHireRequestAsync(
    [FromBody] CreateHireRequestDto request)
```

## Controller Standards

- One service dependency per controller
- Extract caller identity from JWT claims via extension methods on `ClaimsPrincipal` — never from request body
- Use `RouteConstants` for all route strings
- Use `AuthPolicyConstants` for all policy names
- Return `ActionResult<T>` — never raw objects

```csharp
[ApiController]
[Route(RouteConstants.WorkerBase)]
[Authorize(Policy = AuthPolicyConstants.WorkerPolicy)]
public class WorkerController : ControllerBase
{
    private readonly IWorkerProfileService _workerProfileService;

    public WorkerController(IWorkerProfileService workerProfileService)
    {
        _workerProfileService = workerProfileService;
    }

    [HttpGet]
    public async Task<ActionResult<WorkerProfileResponseDto>> GetProfileAsync()
    {
        var workerId = User.GetWorkerId(); // extension method on ClaimsPrincipal
        var result = await _workerProfileService.GetProfileAsync(workerId);
        return result is null ? NotFound() : Ok(result);
    }
}
```

## Service Standards

- Implement the interface from `Vettly.Interface/Services`
- Use `/// <inheritdoc />` when the interface already has the full XML doc
- Inject `IUnitOfWork`, never `VettlyContext` or individual repositories directly
- Always `async Task<T>` — never `.Result` or `.Wait()`
- Map with Mapster — never `new ResponseDto { ... }` inline
- Throw typed exceptions (`UnauthorizedAccessException`, `KeyNotFoundException`) — never return null to signal failure when the caller cannot distinguish null-not-found from null-no-access

## Repository Standards

- Extend `RepositoryBase<T>` and implement the matching interface
- Return `null` (not throw) when a record is not found — let the service decide
- Always filter `IsActive == true` unless specifically querying deleted records
- Use `.AsNoTracking()` for read-only queries
- No business logic — a repository method that checks subscription status is a violation

## DTO Standards

- DTOs are POCOs — no logic, no service references
- Never reuse a request DTO as a response DTO
- Use nullable types (`string?`, `Guid?`) for optional fields
- Initialize string properties to `string.Empty` (not null) in response DTOs
- Never expose entity internal state (`IsActive`, `CreatedUser`) in response DTOs unless deliberate admin endpoint

## Validator Standards

- One validator per request DTO, named `{DtoName}Validator`
- Validators must be pure — no database calls, no service calls
- Always include `.WithMessage(...)` on every rule
- Use `.When(...)` for conditional rules — never `if` blocks in the constructor
- Validators are auto-registered via `FluentValidationActionFilter`

```csharp
public class CreateHireRequestDtoValidator : AbstractValidator<CreateHireRequestDto>
{
    public CreateHireRequestDtoValidator()
    {
        RuleFor(x => x.WorkerId)
            .NotEmpty().WithMessage("Worker ID is required.");

        RuleFor(x => x.RequestedStartDate)
            .GreaterThan(DateTime.UtcNow).WithMessage("Start date must be in the future.");

        RuleFor(x => x.Message)
            .MaximumLength(500).WithMessage("Message must not exceed 500 characters.")
            .When(x => x.Message is not null);
    }
}
```

## Entity Standards

- Always inherit `BaseEntity` (`Id`, `CreatedDate`, `UpdatedDate`, `CreatedUser`, `UpdatedUser`, `IsActive`)
- Configure all relationships in `OnModelCreation.cs` using Fluent API — no `[ForeignKey]` or `[Required]` data annotations
- Navigation property back-references should be `null!` to satisfy the compiler
- Collections initialize to `new List<T>()`
- Entities are never returned from services — always map to a DTO

## Mapping Standards

- Mapster only — never AutoMapper, never manual mapping in services
- Register all custom maps in `Vettly.Mapping/Extensions/MappingServiceExtension.cs`
- For simple entity-to-DTO maps with matching property names, convention-based mapping is acceptable
- Projection to DTOs at query time (`.ProjectToType<T>()`) is preferred for large list endpoints

```csharp
TypeAdapterConfig<HireRequestEntity, HireRequestResponseDto>
    .NewConfig()
    .Map(dest => dest.WorkerFullName,
         src => $"{src.WorkerProfile.FirstName} {src.WorkerProfile.LastName}");
```

## Security Standards

- Always use `[Authorize(Policy = AuthPolicyConstants.XxxPolicy)]`
- Validate resource ownership inside the service using the caller's ID from JWT claims — never from request body
- Never expose passwords, tokens, `CreatedUser`, or internal flags in response DTOs
- Never trust IDs from the request body for security decisions

## Database Standards

- All EF configuration in `OnModelCreation.cs` — no data annotations
- Add indexes for all FKs and columns used in `WHERE`/`ORDER BY`
- Soft delete via `IsActive = false` — never hard-delete user data
- Auditing via `CreatedDate`, `UpdatedDate`, `CreatedUser`, `UpdatedUser` via `SaveChanges` override
- Use explicit `.Include()` — never lazy loading
- Project to DTOs using `.Select()` or `.ProjectToType<T>()` for list queries
- Use `IUnitOfWork.SaveChangesAsync()` — never call `context.SaveChangesAsync()` directly from services

## Dependency Standards

- Pin NuGet package versions explicitly; never use wildcard versions such as `Version="*"` because they can resolve to a framework-major version newer than the solution target.
- Keep Microsoft.Extensions and ASP.NET Core package major versions aligned with the solution target framework.

## Testing Standards

Every feature must include tests in `Vettly.Test`:

- **Unit tests:** Test service methods with mocked `IUnitOfWork` and repository interfaces. Test file naming: `{ServiceName}Tests.cs`. Method naming: `MethodName_Scenario_ExpectedResult`
- **Integration tests:** Test endpoint → service → repository → real (in-memory or SQLite) database
- **Authorization tests:** Verify 401 for unauthenticated, 403 for wrong role or ownership violation

```csharp
[Fact]
public async Task CreateHireRequestAsync_WhenWorkerIsUnavailable_ThrowsInvalidOperationException()
{
    // Arrange
    // Act
    // Assert
}
```

## Anti-Pattern Reference

| Anti-Pattern | Correct Approach |
|---|---|
| Business logic in a controller | Move to the service layer |
| Returning an entity from a service | Map to a response DTO with Mapster |
| Calling `VettlyContext` in a service | Use `IUnitOfWork` and repository interfaces |
| Validator calling the database | Keep validators pure |
| God service spanning multiple domains | Split into focused services per domain |
| Manual `new ResponseDto { Prop = entity.Prop }` mapping | Register a Mapster map and call `.Adapt<T>()` |
| CQRS / MediatR | Not in this codebase — use the service layer |
| AutoMapper | Mapster only |
| `.Result` or `.Wait()` on async calls | `await` every async call |

## What "done" looks like

- `dotnet build` and `dotnet test` pass.
- No public method missing XML docs.
- No layer violations (business logic in controllers, entities returned from services, etc.).
- All anti-patterns from this reference are absent.

## Improve This Skill

After using this skill, reflect on the outcome. If you learned something worth improving — a missing rule, an outdated or incorrect instruction, a recurring mistake this skill failed to prevent, or a clearer example — update this SKILL.md immediately as part of the same task. Keep edits small and specific, preserve the existing structure, and never remove rules unless they are provably wrong.

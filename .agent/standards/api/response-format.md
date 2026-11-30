# API Response Format

All responses wrapped in a dedicated Response class matching the Request class name.

## Naming
- `GetDeviceRequest` -> `GetDeviceResponse`
- `GetInstitutionsRequest` -> `GetInstitutionsResponse`

## List Response
```csharp
public class GetInstitutionsResponse
{
    public required IEnumerable<InstitutionDto> Institutions { get; init; }
}
```

## Single Object Response
```csharp
public class GetDeviceResponse
{
    public required DeviceDto Device { get; init; }
}
```

## Rules
- Use `required` properties and `init` setters
- Enable nullable reference types
- Use `[BindFrom]` for FastEndpoints parameter binding
- Contracts are packable as a separate NuGet package for frontend consumption
- Never return Repository DTO objects through endpoints; use Contract DTOs

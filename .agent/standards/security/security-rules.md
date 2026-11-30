# Security

## Authentication
- All endpoints require authorization by default
- API key auth via `Directorate.Health.Library.ApikeyAuthentication`
- Claims-based authorization configured per endpoint

## Logging
- Never log PII: NationalId, full name, address
- Never log secrets: passwords, tokens, JWTs, session identifiers, seeds
- PII in non-production logs must be noted but is permitted

## Configuration
- All config in `appsettings.json`, never hardcoded
- Must support `appsettings.override.json` from Vault
- CORS configurable via appsettings.json, never hardcoded, no localhost values
- No secrets in config files committed to source control

## Code
- Parameterized queries only, never string concatenation for SQL
- Resilient communication with external databases and APIs
- No dead code branches or unreachable code
- Explicit formatting for locale-sensitive types: DateTime, DateTimeOffset, Decimal, float, currency

## Extension Methods
- Do not apply specialized extensions to base types (string, int, long)
- Restrict extension scope to specific types

## Awareness
- OWASP Top 10 2025
- CWE Top 25 Most Dangerous Software Weaknesses

# SQL Conventions

## Script Organization
Numbered for execution order in `SQL/` folder:
- `1-create-db.sql` - Database with `Icelandic_CI_AS` collation
- `2-create-tables.sql` - Tables, constraints, keys, indexes
- `3-create-views.sql` - Denormalized views for complex queries
- `4-roles-and-grants.sql` - Least-privilege permissions
- `80-initialize-configuration-data.sql` - Required config data
- `81-initialize-static-data.sql` - Reference data
- `99-create-demo-data.sql` - Dev/test only, never production

## Naming
- Singular table names: `User`, `Role`, `Application`
- PascalCase columns
- Views prefixed: `vUserApplicationRole`

## Column Types
- `NVARCHAR` for text (Unicode support, never `VARCHAR` for non-ASCII)
- `DATETIMEOFFSET` for timestamps
- Audit columns: `Created`, `CreatedBy`, `Modified`, `ModifiedBy`

## Rules
- Use `IF NOT EXISTS` for idempotency
- Never include sensitive data in scripts
- Never grant excessive permissions
- Scripts run manually or via migration tools, not at runtime

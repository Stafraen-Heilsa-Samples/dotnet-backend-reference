# SQL

The SQL folder contains database initialization and migration scripts for the service. These scripts define the database schema, create tables, views, stored procedures, and seed initial data. In the Onion Architecture, database scripts are part of the Infrastructure layer, providing the concrete implementation of data persistence.

This folder contains all the SQL scripts needed to set up the database from scratch. Scripts are numbered to indicate execution order and are designed to be idempotent where possible. The scripts support both development and production environments.

## Relationship to Other Layers

The SQL folder provides the database schema that the Repositories layer interacts with. The database models in `Repositories/*/Models/` map directly to the tables defined in these scripts. Changes to the database schema should be coordinated with changes to the repository models.

The scripts are not executed by the application at runtime; they are run manually or through database migration tools during deployment. The application assumes the database schema is already in place.

## Structure

SQL scripts are organized by purpose and numbered to indicate execution order:

**1-create-db.sql** creates the database with the appropriate collation settings. This script should be run first and only once per environment. It typically creates the database with `Icelandic_CI_AS` collation for proper Icelandic character handling.

**2-create-tables.sql** creates all tables with their columns, constraints, primary keys, foreign keys, and indexes. Tables follow naming conventions with singular names (e.g., `User`, `Role`, `Application`).

**3-create-views.sql** creates database views that provide denormalized access to data. Views are used for complex queries that join multiple tables (e.g., `vUserApplicationRole`).

**4-roles-and-grants.sql** creates database roles with appropriate permissions and grants access to tables. This implements the principle of least privilege by creating service accounts with minimal required permissions.

**80-initialize-configuration-data.sql** seeds configuration data that the application requires to function. This includes lookup tables, default settings, and system configuration.

**81-initialize-static-data.sql** seeds static reference data such as predefined roles, applications, or other lookup values.

**99-create-demo-data.sql** creates sample data for development and testing environments. This script should not be run in production.

### Multiple Databases

Some services require multiple databases (e.g., a main database and an API keys database). In this case, scripts may be organized into subfolders by database name, or scripts may be prefixed with the database name.

### Script Conventions

Scripts follow these conventions:

- Use `IF NOT EXISTS` checks to make scripts idempotent where possible
- Include comments explaining the purpose of each object
- Use consistent naming conventions (singular table names, PascalCase for columns)
- Define appropriate indexes for query performance
- Include audit columns (`Created`, `CreatedBy`, `Modified`, `ModifiedBy`) on tables that require audit trails
- Use `NVARCHAR` for text columns to support Unicode characters
- Use `DATETIMEOFFSET` for timestamp columns to preserve timezone information

### Security Model

The scripts implement a security model with:

- A service account (e.g., `your_service_login`) with minimal permissions for application access
- Administrative accounts with `db_owner` role for schema changes
- Database roles (e.g., `Your_Database_Writer`) that group permissions
- Separation of operational and administrative access

## Do's and Don'ts

### Do's

- Number scripts to indicate execution order
- Make scripts idempotent where possible using `IF NOT EXISTS` checks
- Include comments explaining the purpose of each object
- Create appropriate indexes for query performance
- Use consistent naming conventions throughout
- Include audit columns on tables that require audit trails
- Create separate scripts for demo data that should not run in production
- Use parameterized scripts for environment-specific values

### Don'ts

- Do not include sensitive data (passwords, connection strings) in scripts
- Do not run demo data scripts in production environments
- Do not modify existing migration scripts after they have been deployed; create new scripts instead
- Do not skip creating indexes; they are essential for query performance
- Do not use `VARCHAR` for text that may contain non-ASCII characters; use `NVARCHAR`
- Do not grant excessive permissions to service accounts; follow the principle of least privilege
- Do not create circular foreign key dependencies

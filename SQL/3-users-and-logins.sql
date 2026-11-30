/************************************************************/
/************************************************************/
use [master]

CREATE LOGIN audit_service_login
	WITH PASSWORD = '<set-password>'
GO

/*
-- ONLY FOR AZURE
-- Users should be created on the MASTER level for Azure SQL
CREATE USER audit_service_user
	FOR LOGIN audit_service_login
	WITH DEFAULT_SCHEMA = dbo
GO
*/

/************************************************************/
/************************************************************/
USE [Audit_Entries]
GO

/* Create default users */
CREATE USER [<DOMAIN>\<ad-group>] FOR LOGIN [<DOMAIN>\<ad-group>] WITH DEFAULT_SCHEMA = dbo
CREATE USER [<DOMAIN>\<ad-group>] FOR LOGIN [<DOMAIN>\<ad-group>] WITH DEFAULT_SCHEMA = dbo
ALTER ROLE [db_owner] ADD MEMBER [<DOMAIN>\<ad-group>]
ALTER ROLE [db_owner] ADD MEMBER [<DOMAIN>\<ad-group>]

CREATE USER audit_service_user
	FOR LOGIN audit_service_login
	WITH DEFAULT_SCHEMA = dbo
GO

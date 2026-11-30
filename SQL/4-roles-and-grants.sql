/************************************************************/
/************************************************************/

USE [Audit_Entries]
GO

CREATE ROLE Audit_Entries_Writer AUTHORIZATION [dbo]
GO

GRANT DELETE, REFERENCES, EXECUTE, INSERT, SELECT, UPDATE, VIEW DEFINITION ON SCHEMA::dbo TO [Audit_Entries_Writer]
GRANT DELETE, REFERENCES, INSERT, SELECT, UPDATE, VIEW DEFINITION ON [dbo].[AuditEntry] TO [Audit_Entries_Writer]

/* Add roles to users */
ALTER ROLE [Audit_Entries_Writer] add member audit_service_user;

/************************************************************/
/*    REVIEW OBJECT GRANTS AND PERMISSIONS                  */
/************************************************************/
/*SELECT
    class_desc
     , CASE WHEN class = 0 THEN DB_NAME()
            WHEN class = 1 THEN OBJECT_NAME(major_id)
            WHEN class = 3 THEN SCHEMA_NAME(major_id)
            WHEN class = 6 THEN (select name from sys.types where user_type_id = major_id)
    END [Securable]
  , USER_NAME(grantee_principal_id) [User]
  , permission_name
  , state_desc
FROM sys.database_permissions
ORDER BY [User]*/

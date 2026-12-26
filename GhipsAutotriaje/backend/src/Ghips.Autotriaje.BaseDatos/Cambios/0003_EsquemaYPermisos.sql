-- Los procedimientos viven en su propio esquema. La API usa un usuario con el rol ghips_api, que solo puede
-- ejecutarlos: no lee ni modifica las tablas directamente.

IF SCHEMA_ID(N'autotriaje') IS NULL
    EXEC (N'CREATE SCHEMA autotriaje AUTHORIZATION dbo;');
GO

IF DATABASE_PRINCIPAL_ID(N'ghips_api') IS NULL
    CREATE ROLE ghips_api;
GO

GRANT EXECUTE ON SCHEMA::autotriaje TO ghips_api;
GO

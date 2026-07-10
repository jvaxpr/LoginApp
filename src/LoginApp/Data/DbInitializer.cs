using System;
using System.Threading;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;

namespace LoginApp.Data
{
    /// <summary>
    /// Verifies/creates the database, the Usuarios table, and the seed data
    /// on startup. This is what lets the project run on ANY machine with a
    /// single "docker compose up", without having to manually execute the
    /// 01_CreateUsersTable.sql script.
    ///
    /// Includes retries because, in Docker, the SQL Server container takes
    /// a few seconds to be ready to accept connections after "docker
    /// compose" has already marked it as started.
    /// </summary>
    public static class DbInitializer
    {
        public static void Initialize(string connectionString, ILogger logger)
        {
            var builder = new SqlConnectionStringBuilder(connectionString);
            string databaseName = builder.InitialCatalog;
            builder.InitialCatalog = "master";
            string masterConnectionString = builder.ConnectionString;

            const int maxAttempts = 20;
            const int waitMs = 5000;

            for (int attempt = 1; attempt <= maxAttempts; attempt++)
            {
                try
                {
                    // 1) Create the database if it doesn't exist (connecting to "master")
                    using (var connection = new SqlConnection(masterConnectionString))
                    {
                        connection.Open();
                        using var command = new SqlCommand(
                            $@"IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = '{databaseName}')
                               CREATE DATABASE [{databaseName}];", connection);
                        command.ExecuteNonQuery();
                    }

                    // 2) Create the Usuarios table + seed data if they don't exist
                    using (var connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        using var command = new SqlCommand(TableAndSeedScript, connection);
                        command.ExecuteNonQuery();
                    }

                    logger.LogInformation("Database '{Db}' verified/created successfully.", databaseName);
                    return;
                }
                catch (Exception ex)
                {
                    logger.LogWarning(
                        "Attempt {Attempt}/{Max} to connect to the database failed: {Message}",
                        attempt, maxAttempts, ex.Message);
                    Thread.Sleep(waitMs);
                }
            }

            throw new InvalidOperationException(
                "Could not connect to the database after several attempts. " +
                "Check that the SQL Server container is running.");
        }

        // Same content as Database/01_CreateUsersTable.sql, but without the
        // CREATE DATABASE (already handled above) and wrapped in an IF so
        // it's safe to run every time the container starts. The Spanish
        // column names match the existing database schema — see
        // Repositories/UserRepository.cs for the mapping to the English
        // domain model.
        private const string TableAndSeedScript = @"
IF OBJECT_ID('dbo.Usuarios', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Usuarios (
        Id                  INT             IDENTITY(1,1) PRIMARY KEY,
        TipoDocumento       VARCHAR(10)     NOT NULL,
        NumeroDocumento     VARCHAR(20)     NOT NULL,
        NombreUsuario       VARCHAR(50)     NOT NULL,
        PasswordHash        VARCHAR(255)    NOT NULL,
        Nombres             VARCHAR(100)    NOT NULL,
        PrimerApellido      VARCHAR(100)    NOT NULL,
        SegundoApellido     VARCHAR(100)    NULL,
        FechaNacimiento     DATE            NULL,
        Nacionalidad        VARCHAR(50)     NULL,
        Sexo                VARCHAR(20)     NULL,
        CorreoPrincipal     VARCHAR(150)    NOT NULL,
        CorreoSecundario    VARCHAR(150)    NULL,
        TelefonoMovil       VARCHAR(20)     NULL,
        TelefonoSecundario  VARCHAR(20)     NULL,
        Cargo               VARCHAR(100)    NULL,
        Entidad             VARCHAR(150)    NULL,
        TipoContratacion    VARCHAR(50)     NULL,
        FechaContratacion   DATE            NULL,
        Estado              VARCHAR(20)     NOT NULL DEFAULT 'Activo',
        CuentaActivada      BIT             NOT NULL DEFAULT 0,
        IntentosLogueo      INT             NOT NULL DEFAULT 0,
        EstaBloqueado       BIT             NOT NULL DEFAULT 0,
        FechaBloqueo        DATETIME        NULL,
        FechaCreacion       DATETIME        NOT NULL DEFAULT GETDATE(),
        CONSTRAINT UQ_Usuarios_NumeroDocumento UNIQUE (NumeroDocumento),
        CONSTRAINT UQ_Usuarios_NombreUsuario UNIQUE (NombreUsuario)
    );

    INSERT INTO dbo.Usuarios (
        TipoDocumento, NumeroDocumento, NombreUsuario, PasswordHash,
        Nombres, PrimerApellido, SegundoApellido, FechaNacimiento, Nacionalidad, Sexo,
        CorreoPrincipal, TelefonoMovil, Cargo, Entidad, TipoContratacion, FechaContratacion,
        Estado, CuentaActivada, IntentosLogueo, EstaBloqueado
    )
    VALUES (
        'DNI', '46844596', '46844596',
        '7fdaeb8aec4e09d8b624badadd4b75068189ba5e6a5a026dcf91d6f521d0465f',
        'July Camila', 'Mendoza', 'Quispe', '1944-04-01', 'Peruana', 'Femenino',
        'test@minsa.gob.pe', '+51999999999', 'Administrador de Recursos', '011 Ministerio de Salud', 'CAS', '2015-03-09',
        'Activo', 1, 0, 0
    );

    INSERT INTO dbo.Usuarios (
        TipoDocumento, NumeroDocumento, NombreUsuario, PasswordHash,
        Nombres, PrimerApellido, SegundoApellido,
        CorreoPrincipal, Cargo, Entidad,
        Estado, CuentaActivada, IntentosLogueo, EstaBloqueado
    )
    VALUES (
        'DNI', '70012345', '70012345',
        '7fdaeb8aec4e09d8b624badadd4b75068189ba5e6a5a026dcf91d6f521d0465f',
        'Adriana', 'Osorio', 'Montes',
        'adriana.osorio@ceplan.gob.pe', 'Operador', 'CEPLAN',
        'Activo', 0, 0, 0
    );
END
";
    }
}

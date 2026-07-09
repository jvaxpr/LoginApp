using System;
using System.Threading;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;

namespace LoginApp.Data
{
    /// <summary>
    /// Verifica/crea la base de datos, la tabla Usuarios y los datos semilla
    /// al arrancar la aplicación. Esto es lo que permite levantar el proyecto
    /// en CUALQUIER máquina con "docker compose up", sin tener que ejecutar
    /// manualmente el script 01_CreateUsuariosTable.sql.
    ///
    /// Incluye reintentos porque, en Docker, el contenedor de SQL Server
    /// tarda unos segundos en estar listo para aceptar conexiones después
    /// de que "docker compose" ya lo marcó como iniciado.
    /// </summary>
    public static class DbInitializer
    {
        public static void Inicializar(string connectionString, ILogger logger)
        {
            var builder = new SqlConnectionStringBuilder(connectionString);
            string nombreBaseDatos = builder.InitialCatalog;
            builder.InitialCatalog = "master";
            string connectionStringMaster = builder.ConnectionString;

            const int maxIntentos = 20;
            const int esperaMs = 5000;

            for (int intento = 1; intento <= maxIntentos; intento++)
            {
                try
                {
                    // 1) Crear la base de datos si no existe (conectando a "master")
                    using (var conn = new SqlConnection(connectionStringMaster))
                    {
                        conn.Open();
                        using var cmd = new SqlCommand(
                            $@"IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = '{nombreBaseDatos}')
                               CREATE DATABASE [{nombreBaseDatos}];", conn);
                        cmd.ExecuteNonQuery();
                    }

                    // 2) Crear la tabla Usuarios + datos semilla si no existen
                    using (var conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        using var cmd = new SqlCommand(SCRIPT_TABLA_Y_SEED, conn);
                        cmd.ExecuteNonQuery();
                    }

                    logger.LogInformation("Base de datos '{Db}' verificada/creada correctamente.", nombreBaseDatos);
                    return;
                }
                catch (Exception ex)
                {
                    logger.LogWarning(
                        "Intento {Intento}/{Max} de conexión a la base de datos falló: {Mensaje}",
                        intento, maxIntentos, ex.Message);
                    Thread.Sleep(esperaMs);
                }
            }

            throw new InvalidOperationException(
                "No se pudo conectar a la base de datos tras varios intentos. " +
                "Verifica que el contenedor de SQL Server esté corriendo.");
        }

        // Mismo contenido que Database/01_CreateUsuariosTable.sql, pero sin el
        // CREATE DATABASE (ya se maneja arriba) y envuelto en un IF para que
        // sea seguro ejecutarlo cada vez que arranca el contenedor.
        private const string SCRIPT_TABLA_Y_SEED = @"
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

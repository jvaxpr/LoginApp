-- =========================================================
-- Script de creación de base de datos y tabla Usuarios
-- Prueba Técnica - Programador Web
-- Motor: SQL Server
--
-- Este script vive en /database, fuera del proyecto .NET (/src/LoginApp),
-- porque no es código de la aplicación sino un artefacto de infraestructura.
--
-- NOTA sobre nomenclatura: el resto del código (modelos, servicios,
-- controladores) usa inglés, siguiendo la convención estándar de C#. Las
-- columnas de esta tabla se dejaron intencionalmente en español, ya que
-- cambiar el esquema de la base de datos implicaría una migración fuera
-- del alcance de este ajuste. El mapeo explícito entre estas columnas y
-- las propiedades en inglés del modelo vive en
-- src/LoginApp/Repositories/UserRepository.cs — es el único lugar del
-- proyecto que necesita conocer ambos nombres.
-- =========================================================

IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'GestionUsuariosDB')
BEGIN
    CREATE DATABASE GestionUsuariosDB;
END
GO

USE GestionUsuariosDB;
GO

IF OBJECT_ID('dbo.Usuarios', 'U') IS NOT NULL
    DROP TABLE dbo.Usuarios;
GO

CREATE TABLE dbo.Usuarios (
    Id                  INT             IDENTITY(1,1) PRIMARY KEY,

    -- Datos de acceso
    TipoDocumento       VARCHAR(10)     NOT NULL,               -- 'DNI' o 'CE'
    NumeroDocumento     VARCHAR(20)     NOT NULL,
    NombreUsuario       VARCHAR(50)     NOT NULL,
    PasswordHash        VARCHAR(255)    NOT NULL,               -- SHA-256 (ver Helpers/PasswordHasher.cs)

    -- Datos personales (pantalla "Perfil de usuario")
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
    Cargo               VARCHAR(100)    NULL,                  -- Ej: Administrador de Recursos
    Entidad             VARCHAR(150)    NULL,                   -- Ej: 011 Ministerio de Salud
    TipoContratacion    VARCHAR(50)     NULL,                   -- Ej: CAS
    FechaContratacion   DATE            NULL,

    -- Estado / activación de cuenta
    Estado              VARCHAR(20)     NOT NULL DEFAULT 'Activo',   -- Activo / Inactivo
    CuentaActivada      BIT             NOT NULL DEFAULT 0,

    -- Control de intentos de login y bloqueo (reglas de negocio del flujo)
    IntentosLogueo      INT             NOT NULL DEFAULT 0,     -- CVF: Contador de Validaciones Fallidas
    EstaBloqueado       BIT             NOT NULL DEFAULT 0,
    FechaBloqueo        DATETIME        NULL,

    FechaCreacion       DATETIME        NOT NULL DEFAULT GETDATE(),

    CONSTRAINT UQ_Usuarios_NumeroDocumento UNIQUE (NumeroDocumento),
    CONSTRAINT UQ_Usuarios_NombreUsuario UNIQUE (NombreUsuario)
);
GO

-- =========================================================
-- Datos de prueba (según diseño Figma: "July Camila Mendoza Quispe")
-- Usuario   : 46844596
-- Contraseña: Ceplan2026*
-- (hash SHA-256 en hexadecimal, generado con Helpers/PasswordHasher.Hash)
-- =========================================================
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
GO

-- Segundo usuario de prueba, PENDIENTE de activar (para probar el flujo de "Activación de cuenta")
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
GO

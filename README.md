# Sistema de Gestión de Usuarios — Versión Docker

> 🐳 Estás en la rama **`docker`**. Levanta todo el proyecto (app + base de
> datos) con un solo comando, sin instalar SQL Server ni .NET SDK.
>
> ¿Buscas la versión sin contenedores? Está en la rama
> [`main`](../../tree/main) de este mismo repositorio.

---

## 1. Requisitos

- [Docker Desktop](https://www.docker.com/products/docker-desktop/) instalado y corriendo

Nada más. No necesitas SQL Server, ni el SDK de .NET, ni ejecutar ningún script manualmente.

## 2. Estructura del repositorio

```
LoginApp/
├── docker/              ← Dockerfile y docker-compose.yml
├── src/LoginApp/         ← el proyecto .NET (código fuente)
├── database/             ← script SQL de referencia
├── docs/                 ← documentación de apoyo
└── README.md
```

## 3. Cómo levantarlo

```bash
git clone <url-de-este-repositorio>
cd LoginApp
git checkout docker
cd docker
docker compose up --build
```

La primera vez tarda unos minutos (descarga las imágenes base y compila el
proyecto). La propia aplicación crea la base de datos, la tabla y los
usuarios de prueba automáticamente al arrancar.

Cuando la consola muestre:
```
loginapp-web  | info: Program[0]
loginapp-web  |       Database 'GestionUsuariosDB' verified/created successfully.
```

Abre: **http://localhost:5000**

## 4. Usuario de prueba

| Campo | Valor |
|---|---|
| Usuario | `46844596` |
| Contraseña | `Ceplan2026*` |

También existe un segundo usuario (`70012345`) sin activar, para probar el
flujo de activación en `http://localhost:5000/Account/ActivateAccount/2`.

## 5. Comandos útiles

Ejecutados desde la carpeta `docker/`:

```bash
docker compose down       # apaga los contenedores (conserva los datos)
docker compose up         # los vuelve a levantar sin recompilar
docker compose down -v    # apaga y borra también los datos de SQL Server
```

---

## 6. Arquitectura del proyecto (patrón MVC + capas)

```
Controllers  →  Services  →  Repositories  →  SQL Server
   (HTTP)      (reglas de       (acceso a
              negocio)            datos)
```

| Capa | Ejemplo | Responsabilidad |
|---|---|---|
| **Controllers** | `AccountController.cs` | Traduce peticiones HTTP a llamadas de servicio; maneja la sesión |
| **Services** | `AuthService.cs` | Reglas de negocio: credenciales, intentos fallidos, bloqueo temporal |
| **Repositories** | `UserRepository.cs` | Único punto de acceso a datos (ADO.NET) |
| **Models** | `ApplicationUser.cs` | Representa los datos del usuario |

## 7. Convenciones de nombres

Todo el código (clases, métodos, variables, ids y clases HTML/CSS) usa
**inglés**. El texto visible para el usuario final permanece en **español**.

Única excepción intencional: las columnas de la base de datos
(`TipoDocumento`, `NombreUsuario`, etc.) siguen en español para no requerir
una migración de esquema. El mapeo vive en
`src/LoginApp/Repositories/UserRepository.cs`.

## 8. Estructura completa de archivos

```
LoginApp/
├── README.md
├── .gitignore
├── database/
│   └── 01_CreateUsersTable.sql
├── docs/
│   ├── guion-video.md
│   ├── resumen-tecnico.md
│   └── INSTRUCCIONES-DOCKER.md
├── docker/
│   ├── Dockerfile
│   └── docker-compose.yml
└── src/LoginApp/
    ├── Program.cs
    ├── appsettings.json
    ├── LoginApp.csproj
    ├── .dockerignore
    ├── Models/
    │   ├── ApplicationUser.cs
    │   └── LoginViewModel.cs
    ├── Repositories/
    │   ├── IUserRepository.cs
    │   └── UserRepository.cs
    ├── Services/
    │   ├── IAuthService.cs
    │   ├── AuthService.cs
    │   └── LoginAttemptResult.cs
    ├── Helpers/
    │   └── PasswordHasher.cs
    ├── Data/
    │   └── DbInitializer.cs
    ├── Controllers/
    │   ├── AccountController.cs
    │   └── UserController.cs
    ├── Views/
    │   ├── Shared/
    │   ├── Account/
    │   └── User/
    └── wwwroot/
        ├── css/site-custom.css
        └── js/
```

## 9. Reglas de negocio implementadas

| Regla | Implementación |
|---|---|
| 1º–2º intento fallido | Mensaje simple "Contraseña incorrecta" |
| 3º y 4º intento fallido | Alerta de advertencia indicando los intentos restantes |
| 5º intento fallido | Cuenta bloqueada 15 minutos, redirige a `AccountLocked` |
| Inactividad | `Session.IdleTimeout = 20 min` + temporizador en `session-manager.js` |
| Activación de cuenta | `GET /Account/ActivateAccount/{id}` |

## 10. Diferencias técnicas frente a la rama `main`

| Aspecto | Rama `main` | Rama `docker` |
|---|---|---|
| Base de datos | SQL Server instalado localmente | Contenedor `mcr.microsoft.com/mssql/server:2022-latest` |
| Creación de tablas | Ejecutar `database/01_CreateUsersTable.sql` manualmente | Automática, vía `Data/DbInitializer.cs` |
| Cadena de conexión | `appsettings.json` editado a mano | Variable de entorno en `docker/docker-compose.yml` |
| HTTPS | Habilitado | Deshabilitado (HTTP simple en el puerto 8080; en producción real se recomienda un reverse proxy con TLS) |

## 11. Supuestos técnicos tomados

- Duración del aviso de expiración de sesión: 60 segundos.
- Envío de correo al bloquear la cuenta (nota "N2" del diagrama original):
  queda un `TODO` en `Services/AuthService.cs`; no se implementó SMTP real.
- Hashing de contraseña con SHA-256 simple (sin salt); en producción real se
  recomienda ASP.NET Core Identity o BCrypt.Net.
- La contraseña del usuario `sa` de SQL Server está escrita directamente en
  `docker-compose.yml` por simplicidad de la prueba técnica.

## 12. Historial de cambios

- **v1** — Entrega inicial con soporte Docker.
- **v2** — Refactor de nomenclatura y arquitectura (inglés consistente,
  capas Repository/Service).
- **v3** — Reorganización del repositorio por capas de responsabilidad
  (`src/`, `database/`, `docker/`, `docs/`). Sin cambios de comportamiento.

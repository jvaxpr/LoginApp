# Prueba Técnica – Gestión de Usuarios (Login, Activación, Bloqueo, Sesión)

Proyecto ASP.NET Core MVC que implementa el flujo de autenticación diseñado en Figma:
activación de cuenta → login con DNI/CE → control de intentos fallidos → bloqueo temporal
→ perfil de usuario → control de inactividad (20 min).

## 1. Stack

- ASP.NET Core MVC (.NET 9)
- Vistas Razor (`.cshtml`) + Bootstrap 5 + Bootstrap Icons (vía CDN)
- SQL Server (ADO.NET puro con `Microsoft.Data.SqlClient`, sin ORM)
- JavaScript vanilla para las interacciones de cliente

## 2. Estructura del repositorio

El repositorio separa el código de la aplicación de los artefactos de
infraestructura y documentación:

```
LoginApp/
├── src/LoginApp/       ← el proyecto .NET (todo el código fuente)
├── database/           ← scripts SQL, fuera del proyecto
├── docs/               ← documentación de apoyo
└── README.md
```

`Views/` y `wwwroot/` permanecen **dentro** de `src/LoginApp/` porque son
parte del proyecto .NET en sí: ASP.NET Core las busca automáticamente
relativas a la carpeta del `.csproj`, y moverlas fuera requeriría
reconfigurar manualmente el motor de vistas y el servidor de archivos
estáticos, sin ningún beneficio real para un proyecto de un solo módulo
como este.

## 3. Arquitectura interna (dentro de `src/LoginApp`)

```
Controllers  →  Services  →  Repositories  →  SQL Server
   (HTTP)      (reglas de       (acceso a
              negocio)            datos)
```

- **Controllers/** — solo traducen peticiones HTTP a llamadas de servicio y
  manejan la sesión. No contienen SQL ni reglas de negocio.
- **Services/** — `AuthService` concentra toda la lógica de intentos
  fallidos y bloqueo temporal (antes vivía mezclada dentro del controlador).
- **Repositories/** — `UserRepository` es el único lugar del proyecto con
  código ADO.NET. Antes esta lógica estaba duplicada entre `LoginController`
  y `UsuarioController`; ahora hay una sola fuente de verdad.
- **Models/** — `ApplicationUser` y `LoginViewModel`, con propiedades en
  inglés (ver sección de convenciones más abajo).

## 4. Convenciones de nombres

Todo el código (clases, métodos, variables, ids y clases HTML/CSS) usa
**inglés**, siguiendo la convención estándar de C#/.NET. El texto que ve el
usuario final (labels, mensajes, botones) permanece en **español**, porque
es el idioma real de la aplicación.

La única excepción intencional son las columnas de la base de datos
(`TipoDocumento`, `NombreUsuario`, etc.), que se dejaron en español para no
requerir una migración de esquema. El mapeo entre esas columnas y las
propiedades en inglés del modelo vive exclusivamente en
`src/LoginApp/Repositories/UserRepository.cs`.

## 5. Cómo montarlo en Visual Studio Code

1. Instala el paquete de acceso a datos, parado dentro de `src/LoginApp`:
   ```
   cd src/LoginApp
   dotnet add package Microsoft.Data.SqlClient
   ```
2. Ajusta la cadena de conexión en `src/LoginApp/appsettings.json` según tu
   instancia local de SQL Server.
3. Ejecuta el script `database/01_CreateUsersTable.sql` en SQL Server
   Management Studio (o la extensión `mssql` de VS Code) para crear la base
   de datos `GestionUsuariosDB`, la tabla `Usuarios` y los 2 usuarios de
   prueba.
4. Desde `src/LoginApp`:
   ```
   dotnet run
   ```
5. Abre `https://localhost:xxxx/Account`.

### Usuario de prueba (cuenta ya activada)

| Campo         | Valor         |
|---------------|---------------|
| Usuario       | `46844596`    |
| Contraseña    | `Ceplan2026*` |

### Usuario de prueba (cuenta pendiente de activar)

Visita `/Account/ActivateAccount/2` para simular el flujo de activación
(usuario `70012345`, misma contraseña `Ceplan2026*`).

## 6. Reglas de negocio implementadas

| Regla | Implementación |
|---|---|
| 1º–2º intento fallido | Mensaje simple "Contraseña incorrecta" |
| 3º y 4º intento fallido | Alerta de advertencia indicando los intentos restantes |
| 5º intento fallido | `EstaBloqueado = 1`, `FechaBloqueo = GETDATE()`, redirige a `AccountLocked` |
| Bloqueo temporal | 15 minutos desde `FechaBloqueo`; al vencer, se libera automáticamente en el siguiente intento de login |
| Inactividad | `Session.IdleTimeout = 20 min` en servidor + temporizador en `session-manager.js` en cliente |
| Aviso antes de expirar | Modal con cuenta regresiva de 60 segundos, con botón "Extender sesión" |
| Activación de cuenta | `GET /Account/ActivateAccount/{id}` marca `CuentaActivada = 1` y muestra la bienvenida |

Toda esta lógica vive en `src/LoginApp/Services/AuthService.cs`, no en el controlador.

## 7. Supuestos tomados (no explícitos en las capturas)

- **Duración del aviso de expiración de sesión**: se fijó en 60 segundos
  (la captura mostraba un momento intermedio de la cuenta regresiva, "49 segundos").
- **Envío de correo al bloquear la cuenta** (nota "N2" vista en el diagrama):
  se dejó un comentario `TODO` en `Services/AuthService.cs` en el punto exacto donde
  debería dispararse ese correo (no se implementó el envío real de SMTP porque
  no se especificó proveedor/plantilla).
- El hashing de contraseña usa SHA-256 simple (sin salt) para no depender de
  paquetes NuGet adicionales. **En un entorno productivo real se recomienda
  ASP.NET Core Identity o BCrypt.Net.**
- Las columnas de la base de datos permanecen en español (ver sección 4).

## 8. Estructura completa de archivos

```
LoginApp/
├── README.md
├── .gitignore
├── database/
│   └── 01_CreateUsersTable.sql
├── docs/
│   ├── guion-video.md
│   └── resumen-tecnico.md
└── src/LoginApp/
    ├── Program.cs
    ├── appsettings.json
    ├── LoginApp.csproj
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
    ├── Controllers/
    │   ├── AccountController.cs
    │   └── UserController.cs
    ├── Views/
    │   ├── Shared/
    │   │   ├── _AuthLayout.cshtml
    │   │   ├── _MainLayout.cshtml
    │   │   └── _SessionExpiringModal.cshtml
    │   ├── Account/
    │   │   ├── Index.cshtml
    │   │   ├── ActivateAccount.cshtml
    │   │   └── AccountLocked.cshtml
    │   └── User/
    │       └── Profile.cshtml
    └── wwwroot/
        ├── css/site-custom.css
        ├── js/login.js
        └── js/session-manager.js
```

## 9. Historial de cambios

- **v1** — Entrega inicial de la prueba técnica.
- **v2** — Refactor de nomenclatura y arquitectura: modelos/controladores
  renombrados a inglés de forma consistente, lógica de negocio extraída a
  `Services/AuthService`, acceso a datos centralizado en
  `Repositories/UserRepository`.
- **v3** — Reorganización del repositorio por capas de responsabilidad:
  código fuente movido a `src/LoginApp/`, scripts de base de datos a
  `database/`, documentación a `docs/`. Sin cambios de comportamiento ni de
  diseño visual.

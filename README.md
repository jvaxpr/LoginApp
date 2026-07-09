# Prueba Técnica – Gestión de Usuarios (Login, Activación, Bloqueo, Sesión)

Proyecto ASP.NET Core MVC que implementa el flujo de autenticación diseñado en Figma:
activación de cuenta → login con DNI/CE → control de intentos fallidos → bloqueo temporal
→ perfil de usuario → control de inactividad (20 min).

## 1. Stack

- ASP.NET Core MVC (.NET 6/7/8 — cualquiera de estas versiones funciona sin cambios)
- Vistas Razor (`.cshtml`) + Bootstrap 5 + Bootstrap Icons (vía CDN)
- SQL Server (ADO.NET puro con `Microsoft.Data.SqlClient`, sin ORM)
- JavaScript vanilla para las interacciones de cliente

## 2. Cómo montarlo en Visual Studio Code

1. Crea un proyecto vacío:
   ```
   dotnet new mvc -n LoginApp
   ```
2. Copia todos los archivos de este paquete dentro del proyecto generado,
   reemplazando `Program.cs` y `appsettings.json` por los incluidos aquí
   (o fusiona manualmente la sección de `Session` si ya tienes tu propio `Program.cs`).
3. Instala el paquete de acceso a datos:
   ```
   dotnet add package Microsoft.Data.SqlClient
   ```
4. Ajusta la cadena de conexión en `appsettings.json` según tu instancia local de SQL Server.
5. Ejecuta el script `Database/01_CreateUsuariosTable.sql` en SQL Server Management Studio
   (o `sqlcmd`) para crear la base de datos `GestionUsuariosDB`, la tabla `Usuarios`
   y los 2 usuarios de prueba.
6. `dotnet run` y abre `https://localhost:xxxx/Login`.

### Usuario de prueba (cuenta ya activada)

| Campo         | Valor         |
|---------------|---------------|
| Usuario       | `46844596`    |
| Contraseña    | `Ceplan2026*` |

### Usuario de prueba (cuenta pendiente de activar)

Visita `/Login/ActivarCuenta/2` para simular el flujo de activación
(usuario `70012345`, misma contraseña `Ceplan2026*`).

## 3. Reglas de negocio implementadas

| Regla | Implementación |
|---|---|
| 1º–2º intento fallido | Mensaje simple "Contraseña incorrecta" |
| 3º y 4º intento fallido | Alerta de advertencia indicando los intentos restantes |
| 5º intento fallido | `EstaBloqueado = 1`, `FechaBloqueo = GETDATE()`, redirige a `CuentaBloqueada` |
| Bloqueo temporal | 15 minutos desde `FechaBloqueo`; al vencer, se libera automáticamente en el siguiente intento de login |
| Inactividad | `Session.IdleTimeout = 20 min` en servidor + temporizador en `session-manager.js` en cliente |
| Aviso antes de expirar | Modal con cuenta regresiva de 60 segundos, con botón "Extender sesión" |
| Activación de cuenta | `GET /Login/ActivarCuenta/{id}` marca `CuentaActivada = 1` y muestra la bienvenida |

## 4. Supuestos tomados (no explícitos en las capturas)

Estos valores no estaban escritos literalmente en todas las capturas y se
tomaron como supuestos razonables; son fácilmente ajustables cambiando las
constantes en `LoginController.cs` y `session-manager.js`:

- **Duración del aviso de expiración de sesión**: se fijó en 60 segundos
  (la captura mostraba un momento intermedio de la cuenta regresiva, "49 segundos").
- **Envío de correo al bloquear la cuenta** (nota "N2" vista en el diagrama):
  se dejó un comentario `TODO` en `LoginController.cs` en el punto exacto donde
  debería dispararse ese correo (no se implementó el envío real de SMTP porque
  no se especificó proveedor/plantilla).
- El hashing de contraseña usa SHA-256 simple (sin salt) para no depender de
  paquetes NuGet adicionales. **En un entorno productivo real se recomienda
  ASP.NET Core Identity o BCrypt.Net.**

## 5. Estructura de archivos

```
LoginApp/
├── Program.cs
├── appsettings.json
├── Database/01_CreateUsuariosTable.sql
├── Models/
│   ├── Usuario.cs
│   └── LoginViewModel.cs
├── Helpers/PasswordHelper.cs
├── Controllers/
│   ├── LoginController.cs
│   └── UsuarioController.cs
├── Views/
│   ├── Shared/_AuthLayout.cshtml
│   ├── Shared/_MainLayout.cshtml
│   ├── Shared/_SesionExpirandoModal.cshtml
│   ├── Login/Index.cshtml
│   ├── Login/ActivarCuenta.cshtml
│   ├── Login/CuentaBloqueada.cshtml
│   └── Usuario/Perfil.cshtml
├── wwwroot/css/site-custom.css
├── wwwroot/js/login.js
├── wwwroot/js/session-manager.js
└── docs/
    ├── guion-video.md
    └── resumen-tecnico.md
```

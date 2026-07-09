# Sistema de Gestión de Usuarios — Versión Docker

> 🐳 Estás en la rama **`docker`**. Levanta todo el proyecto (app + base de
> datos) con un solo comando, sin instalar SQL Server ni .NET SDK.
>
> ¿Buscas la versión sin contenedores (para correr con Visual Studio /
> `dotnet run` directamente)? Está en la rama
> [`main`](../../tree/main) de este mismo repositorio.

---

## 1. Requisitos

- [Docker Desktop](https://www.docker.com/products/docker-desktop/) instalado y corriendo (Windows, Mac o Linux)

Nada más. No necesitas SQL Server, ni el SDK de .NET, ni ejecutar ningún script manualmente.

## 2. Cómo levantarlo

```bash
git clone <url-de-este-repositorio>
cd LoginApp
git checkout docker
docker compose up --build
```

La primera vez tarda unos minutos (descarga las imágenes base y compila el
proyecto). Vas a ver en la consola algunos reintentos de conexión mientras el
contenedor de SQL Server termina de arrancar — es normal, apenas esté listo
la propia aplicación crea la base de datos, la tabla y los usuarios de
prueba automáticamente.

Cuando la consola muestre:
```
loginapp-web  | info: Program[0]
loginapp-web  |       Base de datos 'GestionUsuariosDB' verificada/creada correctamente.
```

Abre: **http://localhost:5000**

## 3. Usuario de prueba

| Campo | Valor |
|---|---|
| Usuario | `46844596` |
| Contraseña | `Ceplan2026*` |

También existe un segundo usuario (`70012345`) sin activar, para probar el
flujo de activación de cuenta en `http://localhost:5000/Login/ActivarCuenta/2`.

## 4. Comandos útiles

```bash
docker compose down       # apaga los contenedores (conserva los datos)
docker compose up         # los vuelve a levantar sin recompilar
docker compose down -v    # apaga y borra también los datos de SQL Server
```

---

## 5. Arquitectura del proyecto (patrón MVC)

El proyecto sigue el patrón **Model-View-Controller**, que separa
responsabilidades en 3 capas:

| Capa | Ejemplo | Responsabilidad |
|---|---|---|
| **Model** | `Models/Usuario.cs` | Representa los datos: qué es un usuario |
| **Controller** | `Controllers/LoginController.cs` | Contiene la lógica de negocio: qué pasa al hacer login |
| **View** | `Views/Login/Index.cshtml` | Lo que ve el usuario: HTML + Bootstrap (Razor) |

## 6. Estructura de archivos y qué hace cada uno

```
LoginApp/
├── Dockerfile                     # Build multi-etapa de la imagen de la app
├── docker-compose.yml             # Orquesta el contenedor de la app + SQL Server
├── Program.cs                     # Arranque de la app: servicios, sesión, rutas
│                                     e inicialización automática de la BD
├── Database/
│   └── 01_CreateUsuariosTable.sql # Script SQL de referencia (equivalente
│                                     a lo que hace DbInitializer.cs en Docker)
├── Data/
│   └── DbInitializer.cs           # Crea la BD/tabla/usuarios semilla al
│                                     arrancar el contenedor, con reintentos
├── Models/
│   ├── Usuario.cs                 # Entidad que representa una fila de Usuarios
│   └── LoginViewModel.cs          # Datos que viajan desde el formulario de login
├── Helpers/
│   └── PasswordHelper.cs          # Hashing y verificación de contraseñas (SHA-256)
├── Controllers/
│   ├── LoginController.cs         # Árbol de decisión completo del login:
│   │                                 bloqueo → credenciales → intentos fallidos
│   └── UsuarioController.cs       # Página protegida "Perfil de usuario"
├── Views/
│   ├── Shared/
│   │   ├── _AuthLayout.cshtml         # Layout para Login/Activación/Bloqueo
│   │   ├── _MainLayout.cshtml         # Layout para páginas con sesión iniciada
│   │   └── _SesionExpirandoModal.cshtml # Modal de aviso de expiración de sesión
│   ├── Login/
│   │   ├── Index.cshtml               # Formulario de login (DNI/CE, usuario, password)
│   │   ├── ActivarCuenta.cshtml        # Pantalla de bienvenida (activación)
│   │   └── CuentaBloqueada.cshtml       # Pantalla de bloqueo temporal
│   └── Usuario/
│       └── Perfil.cshtml               # Datos del usuario autenticado
├── wwwroot/
│   ├── css/site-custom.css         # Paleta y estilos fieles al diseño de Figma
│   └── js/
│       ├── login.js                # Mostrar/ocultar password, tabs DNI/CE
│       └── session-manager.js      # Control de inactividad + modal de expiración
└── appsettings.json                 # Cadena de conexión (sobrescrita por Docker
                                        vía variable de entorno, ver docker-compose.yml)
```

**Cómo fluye todo junto:** el navegador pide una vista → el `Controller`
correspondiente consulta o actualiza la base de datos a través de sus
métodos privados (ADO.NET puro, sin ORM) → arma los datos y se los pasa a la
`View` → la vista los pinta con Razor + Bootstrap → el JavaScript en
`wwwroot` maneja lo que pasa después sin recargar la página (mostrar/ocultar
contraseña, cuenta regresiva de sesión).

## 7. Reglas de negocio implementadas

| Regla | Implementación |
|---|---|
| 1º–2º intento fallido | Mensaje simple "Contraseña incorrecta" |
| 3º y 4º intento fallido | Alerta de advertencia indicando los intentos restantes |
| 5º intento fallido | `EstaBloqueado = 1`, `FechaBloqueo = GETDATE()`, redirige a `CuentaBloqueada` |
| Bloqueo temporal | 15 minutos desde `FechaBloqueo`; al vencer, se libera automáticamente en el siguiente intento de login |
| Inactividad | `Session.IdleTimeout = 20 min` en servidor + temporizador en `session-manager.js` en cliente |
| Aviso antes de expirar | Modal con cuenta regresiva de 60 segundos, con botón "Extender sesión" |
| Activación de cuenta | `GET /Login/ActivarCuenta/{id}` marca `CuentaActivada = 1` y muestra la bienvenida |

## 8. Diferencias técnicas frente a la rama `main`

| Aspecto | Rama `main` | Rama `docker` |
|---|---|---|
| Base de datos | SQL Server instalado localmente | Contenedor `mcr.microsoft.com/mssql/server:2022-latest` |
| Creación de tablas | Ejecutar `01_CreateUsuariosTable.sql` manualmente | Automática, vía `Data/DbInitializer.cs` al arrancar |
| Cadena de conexión | `appsettings.json` (editada a mano por el desarrollador) | Variable de entorno en `docker-compose.yml` |
| HTTPS | Habilitado (`UseHttpsRedirection`) | Deshabilitado — el contenedor expone HTTP simple en el puerto 8080 (para producción real se recomienda un reverse proxy con TLS delante) |

## 9. Supuestos técnicos tomados

- **Duración del aviso de expiración de sesión**: se fijó en 60 segundos.
- **Envío de correo al bloquear la cuenta** (nota "N2" del diagrama original):
  queda un `TODO` en `LoginController.cs`; no se implementó SMTP real porque
  no se especificó proveedor ni plantilla.
- El hashing de contraseña usa **SHA-256 simple (sin salt)** para no
  depender de paquetes NuGet adicionales. En un entorno productivo real se
  recomienda ASP.NET Core Identity o BCrypt.Net.
- La contraseña del usuario `sa` de SQL Server está escrita directamente en
  `docker-compose.yml` por simplicidad de la prueba técnica; en un proyecto
  real iría en un archivo `.env` excluido del control de versiones.

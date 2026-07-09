# Resumen técnico (para el formulario de entrega)

Desarrollé el flujo de "Gestión de Usuarios" definido en el diseño de Figma
usando ASP.NET Core MVC, vistas Razor con Bootstrap y SQL Server con ADO.NET.
La tabla `Usuarios` controla tanto los datos del perfil como las reglas de
seguridad: un contador de intentos fallidos (`IntentosLogueo`) que muestra
advertencias en el 3er y 4to intento y bloquea la cuenta 15 minutos al llegar
al 5to intento fallido (`EstaBloqueado` / `FechaBloqueo`). La sesión expira
tras 20 minutos de inactividad mediante `Session.IdleTimeout` en el servidor,
complementado con un temporizador en JavaScript que avisa al usuario 60
segundos antes de expirar y permite extender la sesión sin recargar la
página. También implementé el flujo de activación de cuenta para usuarios
nuevos. La interfaz replica la paleta y estructura del diseño original
(header institucional, formulario centrado, footer con logos), y dejé
documentados en el README los supuestos tomados en los puntos donde el
diseño no especificaba un valor exacto.

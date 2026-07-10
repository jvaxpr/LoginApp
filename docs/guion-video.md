# Guion para el video (≈2 minutos)

**0:00 – 0:20 — Introducción**
"Hola, en este video presento la solución a la prueba técnica de Programador
Web. Implementé el flujo de gestión de usuarios diseñado en Figma: activación
de cuenta, login con control de intentos fallidos, bloqueo temporal y control
de inactividad de sesión, usando ASP.NET Core MVC, Razor + Bootstrap y SQL
Server."

**0:20 – 0:45 — Base de datos**
"Empecé por el modelo de datos. La tabla `Usuarios` centraliza tanto los
datos personales del perfil como los campos de control del flujo de
seguridad: `IntentosLogueo` funciona como el CVF (Contador de Validaciones
Fallidas) del diagrama, y `EstaBloqueado` + `FechaBloqueo` permiten calcular
si el bloqueo de 15 minutos sigue vigente."

**0:45 – 1:15 — Lógica de login**
"En el `AccountController`, el método POST delega en `AuthService` la
validación completa del árbol de decisión del Figma: primero revisa si la
cuenta está bloqueada, luego si las credenciales son correctas, y si no lo
son, incrementa el contador. Al 3er y 4to intento muestro una advertencia, y
al 5to bloqueo la cuenta y redirijo a la pantalla de bloqueo, igual que en el
diseño."

**1:15 – 1:40 — Control de sesión**
"Para la inactividad, configuré `IdleTimeout` de 20 minutos en el servidor y,
del lado del cliente, un script en JavaScript que muestra el modal de aviso
60 segundos antes de expirar, con la opción de extender la sesión vía AJAX
o dejar que expire y regrese al login con el mensaje correspondiente."

**1:40 – 2:00 — Cierre**
"Todas las vistas usan Bootstrap y respetan la paleta y estructura del diseño
original: header institucional, tarjeta centrada y footer con los logos.
Dejé documentados en el README los supuestos que tomé donde el diseño no
especificaba un valor exacto. Gracias por la revisión."

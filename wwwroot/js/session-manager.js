/**
 * Control de inactividad de sesión (regla de negocio: 20 minutos).
 *
 * - Tiempo total de inactividad permitido: 20 minutos, igual que
 *   options.IdleTimeout configurado en Program.cs para la sesión de servidor.
 * - 60 segundos antes de expirar se muestra el modal de advertencia
 *   con una cuenta regresiva (ver _SesionExpirandoModal.cshtml).
 * - "Extender sesión" hace un POST a /Login/ExtenderSesion, lo que
 *   mantiene viva la sesión en el servidor y reinicia el temporizador
 *   del cliente.
 * - Si el usuario no responde antes de que el conteo llegue a 0, se
 *   envía el formulario oculto "formCerrarSesion" y se redirige al
 *   login con el mensaje de "sesión expirada".
 */
(function () {
    const MINUTOS_INACTIVIDAD = 20;
    const SEGUNDOS_ADVERTENCIA = 60; // ventana de aviso antes de expirar

    const TIEMPO_TOTAL_MS = MINUTOS_INACTIVIDAD * 60 * 1000;
    const TIEMPO_AVISO_MS = TIEMPO_TOTAL_MS - (SEGUNDOS_ADVERTENCIA * 1000);

    const modalEl = document.getElementById('modalSesionExpirando');
    if (!modalEl) return; // esta vista no requiere control de sesión (ej. pantallas públicas)

    const modal = new bootstrap.Modal(modalEl);
    const spanSegundos = document.getElementById('segundosRestantes');
    const btnExtender = document.getElementById('btnExtenderSesion');
    const formCerrarSesion = document.getElementById('formCerrarSesion');

    let timerAviso = null;
    let timerExpiracion = null;
    let intervaloCuentaRegresiva = null;
    let segundosRestantes = SEGUNDOS_ADVERTENCIA;

    function reiniciarTemporizadores() {
        clearTimeout(timerAviso);
        clearTimeout(timerExpiracion);
        clearInterval(intervaloCuentaRegresiva);

        timerAviso = setTimeout(mostrarAdvertencia, TIEMPO_AVISO_MS);
    }

    function mostrarAdvertencia() {
        segundosRestantes = SEGUNDOS_ADVERTENCIA;
        spanSegundos.textContent = segundosRestantes;
        modal.show();

        intervaloCuentaRegresiva = setInterval(function () {
            segundosRestantes--;
            spanSegundos.textContent = segundosRestantes;
            if (segundosRestantes <= 0) {
                clearInterval(intervaloCuentaRegresiva);
            }
        }, 1000);

        timerExpiracion = setTimeout(expirarSesion, SEGUNDOS_ADVERTENCIA * 1000);
    }

    function expirarSesion() {
        modal.hide();
        if (formCerrarSesion) formCerrarSesion.submit();
    }

    function extenderSesion() {
        fetch('/Login/ExtenderSesion', { method: 'POST' })
            .then(r => r.json())
            .then(function (data) {
                if (data.activa) {
                    modal.hide();
                    reiniciarTemporizadores();
                } else {
                    expirarSesion();
                }
            })
            .catch(expirarSesion);
    }

    btnExtender.addEventListener('click', extenderSesion);

    // Cualquier actividad del usuario (mientras el modal NO esté abierto) reinicia el conteo
    ['mousemove', 'keydown', 'click', 'scroll'].forEach(function (evento) {
        document.addEventListener(evento, function () {
            if (!modalEl.classList.contains('show')) {
                reiniciarTemporizadores();
            }
        });
    });

    reiniciarTemporizadores();
})();

// Interacciones del lado del cliente para la vista de Login:
// - Selector de tipo de documento (DNI / CE)
// - Mostrar / ocultar contraseña
document.addEventListener('DOMContentLoaded', function () {

    const toggleBtn = document.getElementById('togglePassword');
    if (toggleBtn) {
        toggleBtn.addEventListener('click', function () {
            const input = document.getElementById('passwordInput');
            const icon = this.querySelector('i');
            const esPassword = input.type === 'password';

            input.type = esPassword ? 'text' : 'password';
            icon.classList.toggle('bi-eye-fill', !esPassword);
            icon.classList.toggle('bi-eye-slash-fill', esPassword);
        });
    }

    const botonesTab = document.querySelectorAll('#tipoDocTabs .nav-link');
    const inputTipoDoc = document.getElementById('TipoDocumento');

    botonesTab.forEach(function (btn) {
        btn.addEventListener('click', function () {
            botonesTab.forEach(b => b.classList.remove('active'));
            this.classList.add('active');
            if (inputTipoDoc) inputTipoDoc.value = this.dataset.tipo;
        });
    });
});

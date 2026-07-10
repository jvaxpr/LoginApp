// Client-side interactions for the login view:
// - Document type switch (DNI / CE)
// - Show / hide password
document.addEventListener('DOMContentLoaded', function () {

    const toggleBtn = document.getElementById('togglePasswordBtn');
    if (toggleBtn) {
        toggleBtn.addEventListener('click', function () {
            const input = document.getElementById('passwordInput');
            const icon = this.querySelector('i');
            const isPassword = input.type === 'password';

            input.type = isPassword ? 'text' : 'password';
            icon.classList.toggle('bi-eye-fill', !isPassword);
            icon.classList.toggle('bi-eye-slash-fill', isPassword);
        });
    }

    const tabButtons = document.querySelectorAll('#documentTypeTabs .nav-link');
    const documentTypeInput = document.getElementById('documentType');

    tabButtons.forEach(function (btn) {
        btn.addEventListener('click', function () {
            tabButtons.forEach(b => b.classList.remove('active'));
            this.classList.add('active');
            if (documentTypeInput) documentTypeInput.value = this.dataset.type;
        });
    });
});

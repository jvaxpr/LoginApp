/**
 * Session inactivity control (business rule: 20 minutes).
 *
 * - Total allowed idle time: 20 minutes, matching options.IdleTimeout
 *   configured in Program.cs for the server-side session.
 * - 60 seconds before expiring, a warning modal with a countdown appears
 *   (see _SessionExpiringModal.cshtml).
 * - "Extender sesión" does a POST to /Account/ExtendSession, which keeps
 *   the server-side session alive and resets the client timer.
 * - If the user doesn't respond, the hidden "logoutForm" is submitted and
 *   the user is redirected to the login screen with the "session expired"
 *   message.
 */
(function () {
    const IDLE_MINUTES = 20;
    const WARNING_SECONDS = 60; // heads-up window before the session actually expires

    const TOTAL_TIME_MS = IDLE_MINUTES * 60 * 1000;
    const WARNING_TIME_MS = TOTAL_TIME_MS - (WARNING_SECONDS * 1000);

    const modalEl = document.getElementById('sessionExpiringModal');
    if (!modalEl) return; // this view doesn't require session control (e.g. public pages)

    const modal = new bootstrap.Modal(modalEl);
    const secondsSpan = document.getElementById('secondsRemaining');
    const extendBtn = document.getElementById('extendSessionBtn');
    const logoutForm = document.getElementById('logoutForm');

    let warningTimer = null;
    let expirationTimer = null;
    let countdownInterval = null;
    let secondsLeft = WARNING_SECONDS;

    function resetTimers() {
        clearTimeout(warningTimer);
        clearTimeout(expirationTimer);
        clearInterval(countdownInterval);

        warningTimer = setTimeout(showWarning, WARNING_TIME_MS);
    }

    function showWarning() {
        secondsLeft = WARNING_SECONDS;
        secondsSpan.textContent = secondsLeft;
        modal.show();

        countdownInterval = setInterval(function () {
            secondsLeft--;
            secondsSpan.textContent = secondsLeft;
            if (secondsLeft <= 0) {
                clearInterval(countdownInterval);
            }
        }, 1000);

        expirationTimer = setTimeout(expireSession, WARNING_SECONDS * 1000);
    }

    function expireSession() {
        modal.hide();
        if (logoutForm) logoutForm.submit();
    }

    function extendSession() {
        fetch('/Account/ExtendSession', { method: 'POST' })
            .then(r => r.json())
            .then(function (data) {
                if (data.active) {
                    modal.hide();
                    resetTimers();
                } else {
                    expireSession();
                }
            })
            .catch(expireSession);
    }

    extendBtn.addEventListener('click', extendSession);

    // Any user activity (while the modal is NOT open) resets the countdown
    ['mousemove', 'keydown', 'click', 'scroll'].forEach(function (evt) {
        document.addEventListener(evt, function () {
            if (!modalEl.classList.contains('show')) {
                resetTimers();
            }
        });
    });

    resetTimers();
})();

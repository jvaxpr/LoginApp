using System;
using LoginApp.Helpers;
using LoginApp.Repositories;

namespace LoginApp.Services
{
    /// <summary>
    /// Encapsulates the login business rules from the Figma flow: credential
    /// validation, failed-attempt counting, and temporary lockout. It knows
    /// nothing about HTTP or Session — that's the controller's job, which
    /// only consumes the LoginAttemptResult returned here.
    ///
    /// Before this refactor, all of this logic (plus the raw SQL calls)
    /// lived directly inside LoginController, mixed with HTTP concerns.
    /// </summary>
    public class AuthService : IAuthService
    {
        private const int MaxFailedAttempts = 5;
        private const int LockoutMinutes = 15;

        private readonly IUserRepository _userRepository;

        public AuthService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public LoginAttemptResult ValidateLogin(string username, string password)
        {
            var user = _userRepository.GetByUsername(username);

            if (user == null)
                return new LoginAttemptResult { Outcome = LoginOutcome.UserNotFound };

            if (user.IsLocked)
            {
                bool stillLocked = user.LockedAt.HasValue &&
                    DateTime.Now < user.LockedAt.Value.AddMinutes(LockoutMinutes);

                if (stillLocked)
                    return new LoginAttemptResult { Outcome = LoginOutcome.AccountLocked, User = user };

                // The lockout window already passed: auto-unlock before continuing
                _userRepository.UnlockAccount(user.Id);
                user.IsLocked = false;
                user.FailedLoginAttempts = 0;
            }

            bool validPassword = PasswordHasher.Verify(password, user.PasswordHash);

            if (validPassword)
            {
                _userRepository.ResetFailedAttempts(user.Id);
                return new LoginAttemptResult { Outcome = LoginOutcome.Success, User = user };
            }

            int attempts = _userRepository.IncrementFailedAttempts(user.Id);

            if (attempts >= MaxFailedAttempts)
            {
                _userRepository.LockAccount(user.Id);
                // TODO (regla N2 del flujo original): enviar correo notificando el bloqueo temporal
                return new LoginAttemptResult { Outcome = LoginOutcome.AccountJustLocked, User = user };
            }

            if (attempts == 3 || attempts == 4)
            {
                return new LoginAttemptResult
                {
                    Outcome = LoginOutcome.InvalidPasswordWithWarning,
                    User = user,
                    RemainingAttempts = MaxFailedAttempts - attempts
                };
            }

            return new LoginAttemptResult { Outcome = LoginOutcome.InvalidPassword, User = user };
        }
    }
}

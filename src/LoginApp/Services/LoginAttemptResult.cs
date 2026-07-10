using LoginApp.Models;

namespace LoginApp.Services
{
    public enum LoginOutcome
    {
        Success,
        UserNotFound,
        AccountLocked,
        AccountJustLocked,
        InvalidPassword,
        InvalidPasswordWithWarning
    }

    public class LoginAttemptResult
    {
        public LoginOutcome Outcome { get; set; }
        public ApplicationUser? User { get; set; }
        public int RemainingAttempts { get; set; }
    }
}

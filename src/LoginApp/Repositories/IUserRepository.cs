using LoginApp.Models;

namespace LoginApp.Repositories
{
    /// <summary>
    /// Data-access contract for ApplicationUser. Kept as an interface so the
    /// controllers/services depend on an abstraction, not on ADO.NET
    /// directly — this is what makes it possible to unit test AuthService
    /// with a fake repository, without touching a real database.
    /// </summary>
    public interface IUserRepository
    {
        ApplicationUser? GetByUsername(string username);
        ApplicationUser? GetById(int id);
        int IncrementFailedAttempts(int userId);
        void ResetFailedAttempts(int userId);
        void LockAccount(int userId);
        void UnlockAccount(int userId);
        void ActivateAccount(int userId);
    }
}

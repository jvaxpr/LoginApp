namespace LoginApp.Services
{
    public interface IAuthService
    {
        LoginAttemptResult ValidateLogin(string username, string password);
    }
}

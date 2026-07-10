using LoginApp.Models;
using LoginApp.Repositories;
using LoginApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace LoginApp.Controllers
{
    // Renamed from LoginController. Handles the whole authentication flow:
    // login, account activation, the locked-account screen, and session
    // lifecycle (extend/check/logout). All business logic and data access
    // now live in IAuthService / IUserRepository — this class only
    // translates HTTP requests into calls to those, and calls into Session.
    public class AccountController : Controller
    {
        private readonly IAuthService _authService;
        private readonly IUserRepository _userRepository;

        public AccountController(IAuthService authService, IUserRepository userRepository)
        {
            _authService = authService;
            _userRepository = userRepository;
        }

        // GET: /Account
        [HttpGet]
        public IActionResult Index(bool expired = false)
        {
            if (HttpContext.Session.GetInt32("UserId") != null)
                return RedirectToAction("Profile", "User");

            if (expired)
            {
                ViewBag.SessionExpiredMessage =
                    "Su sesión ha expirado debido a inactividad. Por favor, inicie sesión nuevamente.";
            }

            return View(new LoginViewModel());
        }

        // POST: /Account
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Index(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = _authService.ValidateLogin(model.Username, model.Password);

            switch (result.Outcome)
            {
                case LoginOutcome.UserNotFound:
                    ViewBag.UsernameError = "Usuario incorrecto";
                    return View(model);

                case LoginOutcome.AccountLocked:
                case LoginOutcome.AccountJustLocked:
                    return RedirectToAction("AccountLocked");

                case LoginOutcome.Success:
                    var user = result.User!;
                    HttpContext.Session.SetInt32("UserId", user.Id);
                    HttpContext.Session.SetString("FullName", $"{user.PaternalSurname} {user.MaternalSurname}, {user.FirstName}");
                    HttpContext.Session.SetString("JobTitle", user.JobTitle ?? string.Empty);
                    return RedirectToAction("Profile", "User");

                case LoginOutcome.InvalidPasswordWithWarning:
                    ViewBag.WarningMessage =
                        $"Contraseña incorrecta. Le queda(n) {result.RemainingAttempts} intento(s) " +
                        "antes de que su cuenta sea bloqueada.";
                    return View(model);

                default: // InvalidPassword
                    ViewBag.PasswordError = "Contraseña incorrecta";
                    return View(model);
            }
        }

        // GET: /Account/AccountLocked
        [HttpGet]
        public IActionResult AccountLocked()
        {
            return View();
        }

        // GET: /Account/ActivateAccount/5
        [HttpGet]
        public IActionResult ActivateAccount(int id)
        {
            var user = _userRepository.GetById(id);
            if (user == null) return NotFound();

            if (!user.IsAccountActivated)
                _userRepository.ActivateAccount(id);

            ViewBag.FirstNameOnly = user.FirstName.Split(' ')[0];
            return View();
        }

        // POST: /Account/ExtendSession (AJAX - "Extender sesión" button)
        [HttpPost]
        public IActionResult ExtendSession()
        {
            if (HttpContext.Session.GetInt32("UserId") == null)
                return Json(new { active = false });

            // Writing to Session resets the server's sliding IdleTimeout
            HttpContext.Session.SetString("LastActivity", System.DateTime.Now.ToString("o"));
            return Json(new { active = true });
        }

        // GET: /Account/CheckSession (AJAX - optional status ping)
        [HttpGet]
        public IActionResult CheckSession()
        {
            bool active = HttpContext.Session.GetInt32("UserId") != null;
            return Json(new { active });
        }

        // POST: /Account/Logout
        [HttpPost]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", new { expired = true });
        }
    }
}

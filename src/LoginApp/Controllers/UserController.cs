using LoginApp.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace LoginApp.Controllers
{
    // Renamed from UsuarioController. Only responsible for the "Perfil de
    // usuario" screen. The Logout action that used to be duplicated here
    // was removed — session lifecycle now lives exclusively in
    // AccountController, and _SessionExpiringModal.cshtml posts there.
    public class UserController : Controller
    {
        private readonly IUserRepository _userRepository;

        public UserController(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        [HttpGet]
        public IActionResult Profile()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Index", "Account", new { expired = true });

            var user = _userRepository.GetById(userId.Value);
            if (user == null)
            {
                HttpContext.Session.Clear();
                return RedirectToAction("Index", "Account", new { expired = true });
            }

            ViewBag.SessionFullName = HttpContext.Session.GetString("FullName");
            ViewBag.SessionJobTitle = HttpContext.Session.GetString("JobTitle");

            return View(user);
        }
    }
}

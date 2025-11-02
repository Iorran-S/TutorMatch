using Microsoft.AspNetCore.Mvc;
using TutorChat.Models;
using TutorChat.Services;

namespace TutorChat.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserService _userService;

        public AccountController()
        {
            _userService = new UserService();
        }

        [HttpGet]
        public IActionResult Login() => View();

        [HttpPost]
        public IActionResult Login(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                ViewBag.Message = "Preencha todos os campos.";
                return View();
            }

            var user = _userService.Login(username, password);
            if (user == null)
            {
                ViewBag.Message = "Usuário ou senha inválidos";
                return View();
            }

            // Guardar usuário na sessão
            HttpContext.Session.SetString("Username", user.Username ?? "");
            HttpContext.Session.SetString("Role", user.Role ?? "");

            return Redirect("/index.html");

        }

        [HttpGet]
        public IActionResult Register() => View();

        [HttpPost]
        public IActionResult Register(string username, string password, string role)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(role))
            {
                ViewBag.Message = "Preencha todos os campos.";
                return View();
            }

            var success = _userService.Register(new User
            {
                Username = username,
                Password = password,
                Role = role
            });

            if (!success)
            {
                ViewBag.Message = "Usuário já existe";
                return View();
            }

            return RedirectToAction("Login");
        }

        [HttpGet]
        public IActionResult GetSessionUser()
        {
            var username = HttpContext.Session.GetString("Username");
            var role = HttpContext.Session.GetString("Role");

            return Json(new { username, role });
        }

    }
}

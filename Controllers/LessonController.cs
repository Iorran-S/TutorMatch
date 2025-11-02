using Microsoft.AspNetCore.Mvc;
using TutorChat.Models;
using TutorChat.Services;

namespace TutorChat.Controllers
{
    public class LessonController : Controller
    {
        private readonly LessonService _lessonService;

        public LessonController()
        {
            _lessonService = new LessonService();
        }

        // Página principal do calendário com filtro por matéria
        public IActionResult Index(string? subject = null)
        {
            var username = HttpContext.Session.GetString("Username");
            if (string.IsNullOrEmpty(username))
            {
                return RedirectToAction("Login", "Account");
            }

            var lessons = _lessonService.GetLessonsForUser(username);

            if (!string.IsNullOrEmpty(subject))
            {
                lessons = lessons.Where(l => l.Subject == subject).ToList();
            }

            ViewBag.Subject = subject;
            return View("Calendar", lessons);
        }

        // Exibe o formulário de agendamento, com data opcional
        [HttpGet]
        public IActionResult Add(DateTime? date = null)
        {
            var username = HttpContext.Session.GetString("Username");
            if (string.IsNullOrEmpty(username))
            {
                return RedirectToAction("Login", "Account");
            }

            ViewBag.Date = date?.ToString("yyyy-MM-dd");
            return View();
        }

        // Salva o agendamento da aula
        [HttpPost]
        public IActionResult Add(string student, string teacher, DateTime date, string subject)
        {
            if (string.IsNullOrWhiteSpace(student) ||
                string.IsNullOrWhiteSpace(teacher) ||
                string.IsNullOrWhiteSpace(subject))
            {
                ViewBag.Message = "Todos os campos devem ser preenchidos.";
                return View();
            }

            _lessonService.AddLesson(new Lesson
            {
                Student = student,
                Teacher = teacher,
                Date = date,
                Subject = subject
            });

            return RedirectToAction("Index");
        }

        // Confirmação de aula (aceitar ou recusar)
        [HttpPost]
        public IActionResult Confirm(int id, bool accepted)
        {
            _lessonService.ConfirmLesson(id, accepted);
            return RedirectToAction("Index");
        }

        // Página de calendário visual com dias e agendamentos
        public IActionResult Calendar(string? subject = null)
        {
            var username = HttpContext.Session.GetString("Username");
            var role = HttpContext.Session.GetString("Role");

            if (string.IsNullOrEmpty(username))
            {
                return RedirectToAction("Login", "Account");
            }

            var lessons = _lessonService.GetLessonsForUser(username);
            ViewBag.Subject = subject ?? "Todas";
            ViewBag.Role = role;
            ViewBag.Username = username;

            return View(lessons);
        }
    }
}

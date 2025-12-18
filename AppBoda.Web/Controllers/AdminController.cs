using AppBoda.Web.Controllers.ActionFilters;
using AppBoda.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace AppBoda.Web.Controllers
{
    public class AdminController : Controller
    {
        private readonly AppState _appState;

        public AdminController(AppState appState)
        {
            _appState = appState;
        }

        [AdminFilter]
        public IActionResult Index()
        {
            ViewBag.Estado = _appState.Estado;
            return View();
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string user, string password)
        {
            // anonimizado
            if (password == "PLACEHOLDER" && (user == "fulano" || user == "mengano"))
            {
                HttpContext.Session.SetString("user", user);
                return RedirectToAction("Index");
            }
            return View();
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction(nameof(Login));
        }

        [AdminFilter]
        [HttpPost]
        public IActionResult Previa()
        {
            _appState.Estado = State.Previa;
            return RedirectToAction("Index");
        }

        [AdminFilter]
        [HttpPost]
        public IActionResult Normal()
        {
            _appState.Estado = State.Normal;
            return RedirectToAction("Index");
        }

        [AdminFilter]
        [HttpPost]
        public IActionResult Suspender()
        {
            _appState.Estado = State.Suspendida;
            return RedirectToAction("Index");
        }

        [AdminFilter]
        [HttpPost]
        public IActionResult Cancelar()
        {
            _appState.Estado = State.Cancelada;
            return RedirectToAction("Index");
        }
    }
}

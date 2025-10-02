using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using POO_MVC.Models;

namespace POO_MVC.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult Atividade000()
        {
            return View();
        }
        public IActionResult Atividad001()
        {
            return View();
        }

        public IActionResult Atividade002()
        {
            return View();
        }

        public IActionResult Atividade003()
        {
            return View();
        }

        public IActionResult Atividade004()
        {
            return View();
        }

        public IActionResult Atividade005()
        {
            return View();
        }

        public IActionResult Atividade006()
        {
            return View();
        }

        public IActionResult Calculadora(int v1, int v2)
        {
            Calc c = new Calc();
            c.v1 = v1;
            c.v2 = v2;
            c.resultado = v1 + v2;
            c.resultado = v1 - v2;

            return View(c);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}

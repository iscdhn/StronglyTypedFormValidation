using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using StronglyTypedFormValidation.Models;

namespace StronglyTypedFormValidation.Controllers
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
            Student student = new Student();
            return View(student);
        }
        [HttpPost]
        public IActionResult Index(Student student)
        {
            if(ModelState.IsValid)
            {
                return RedirectToAction("Details",student);
            }
            return View(student);
        }
        public IActionResult Details(Student student)
        {
            return View(student);
        }
        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}

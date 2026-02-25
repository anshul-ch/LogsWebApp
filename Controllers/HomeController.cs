using LoggerApp.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace LoggerApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }
        public IActionResult DivideByZeroTest()
        {
            try
            {
                _logger.LogInformation("Attempting divide by zero operation");
                int x = 10;
                int y = 0;

                int result = x / y; // This will throw DivideByZeroException

                return Content($"Result: {result}");
            }
            catch (DivideByZeroException ex)
            {
                _logger.LogError(ex, "Divide by zero error occurred in DivideByZeroTest");
                throw; // Re-throw to see the error page
            }
        }
        public IActionResult Index()
        {
            return View();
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

using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagementSystem.Controllers
{
    public class HomeController : Controller
    {
        [Route("/")]
        public IActionResult Index()
        {
            return View();
        }

        [Route("/About")]
        public IActionResult About()
        {
            return View();
        }


        [Route("/Departments")]
        public IActionResult Departments()
        {
            return View();
        }

        [Route("/Employee")]
        public IActionResult Employee() {
            return View();
        }

        [Route("/Contact")]
        public IActionResult Contacts()
        {
            return View();
        }
    }
}

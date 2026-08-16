using Microsoft.AspNetCore.Mvc;
using ASPNETMVC.Models;

namespace ASPNETMVC.Controllers
{
    public class SICalController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            SI obj = new SI();
            return View(obj);
        }

        [HttpPost]
        public IActionResult Index(SI obj)
        {
            double si = (obj._p * obj._r * obj._t)/ 100;
            ViewBag.result = "Result is " + si;
            return View();
        }

    }
}

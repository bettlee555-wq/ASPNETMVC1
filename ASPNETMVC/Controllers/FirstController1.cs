using Microsoft.AspNetCore.Mvc;

namespace ASPNETMVC.Controllers
{
    public class FirstController1 : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}

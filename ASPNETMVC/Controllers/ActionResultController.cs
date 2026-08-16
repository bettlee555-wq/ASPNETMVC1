using Microsoft.AspNetCore.Mvc;

namespace ASPNETMVC.Controllers
{
    public class ActionResultController : Controller
    {
        public IActionResult What()
        {
            return View();
        }

        public IActionResult Pokemon()
        {

            return PartialView();
        }
    }
}

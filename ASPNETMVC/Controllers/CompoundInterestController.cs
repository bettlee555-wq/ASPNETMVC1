using ASPNETMVC.Models;
using Microsoft.AspNetCore.Mvc;

namespace ASPNETMVC.Controllers
{
    public class CompoundInterestController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            CompoundInterest obj = new CompoundInterest();

            return View(obj);
        }
        [HttpPost]
        public IActionResult Index(CompoundInterest obj)
        {
            if (!ModelState.IsValid)
            {
                return View(obj);
            }

            double amount = obj.Principal *
                            Math.Pow(
                                1 + (obj.Rate / (100 * obj.Frequency)),
                                obj.Frequency * obj.Time
                            );

            double compoundInterest = amount - obj.Principal;

            ViewBag.Amount = amount;
            ViewBag.CompoundInterest = compoundInterest;

            return View(obj);
        
    }
    }
}
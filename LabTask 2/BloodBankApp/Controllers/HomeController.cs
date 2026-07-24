using Microsoft.AspNetCore.Mvc;

namespace BloodBankApp.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Error()
        {
            return View();
        }
    }
}

using Microsoft.AspNetCore.Mvc;

namespace MessagingWebsite.Controllers
{
    public class InputController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}

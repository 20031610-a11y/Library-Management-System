using Microsoft.AspNetCore.Mvc;

namespace Library_Management_System.Controllers
{
    public class ContactController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
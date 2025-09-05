using Microsoft.AspNetCore.Mvc;

namespace NoteJwtMvc.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}

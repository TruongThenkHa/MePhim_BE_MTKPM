using Microsoft.AspNetCore.Mvc;

namespace MePhim_BE_MTKPM.Controllers
{
    public class AuthController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}

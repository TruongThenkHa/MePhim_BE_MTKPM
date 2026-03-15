using Microsoft.AspNetCore.Mvc;

namespace MePhim_BE_MTKPM.Controllers
{
    public class CommentController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}

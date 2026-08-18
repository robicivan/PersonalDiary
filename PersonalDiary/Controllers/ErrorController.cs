using Microsoft.AspNetCore.Mvc;

namespace PersonalDiary.Controllers
{
    public sealed class ErrorController : Controller
    {
        [Route("/Error")]
        public IActionResult Index()
        {
            return Problem();
        }
    }
}

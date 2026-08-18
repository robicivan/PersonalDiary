using Microsoft.AspNetCore.Mvc;

namespace PersonalDiary.Controllers
{
    public sealed class HomeController : Controller
    {
        public IActionResult Index() =>
            User.Identity?.IsAuthenticated == true
                ? Redirect("/diary")
                : Redirect("/login");
    }
}

using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace PersonalDiary.Controllers
{
    public sealed class ErrorController : Controller
    {
        [Route("/Error")]
        public IActionResult Index()
        {
            Response.StatusCode = StatusCodes.Status500InternalServerError;
            return View();
        }

        [Route("/status-code")]
        public IActionResult StatusCodePage()
        {
            var feature = HttpContext.Features.Get<IStatusCodeReExecuteFeature>();
            var statusCode = feature?.OriginalStatusCode ?? StatusCodes.Status500InternalServerError;

            Response.StatusCode = statusCode;
            ViewData["StatusCode"] = statusCode;
            return View("StatusCode");
        }
    }
}

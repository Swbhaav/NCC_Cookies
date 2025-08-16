using Microsoft.AspNetCore.Mvc;

namespace Cookies.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            string userName = Request.Cookies["USName"];
            return View("Index",userName);
        }
        [HttpPost]

        public IActionResult Index(IFormCollection form)
        {
            string userName = form["username"].ToString();

            //set the key value in Cokkie
            CookieOptions option = new CookieOptions();
            option.Expires = DateTime.Now.AddMinutes(10);
            Response.Cookies.Append("USName", userName, option);
            return RedirectToAction(nameof(Index));
        }
        public IActionResult RemoveCookie()
        {
            Response.Cookies.Delete("USName");
            return View("Index");
        }
    }
}

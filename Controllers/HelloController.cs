using Microsoft.AspNetCore.Mvc;

namespace OlomShop.Controllers
{
    public class HelloController : Controller
    {
        // GET: HelloController
        public ActionResult Index(string name="Ahmad")
        {
            ViewData["Name"] = name;
            return View();
        }

    }
}

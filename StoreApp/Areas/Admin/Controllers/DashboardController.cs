using Microsoft.AspNetCore.Mvc;
namespace StoreApp.Areas.Admin.Controllers
{
//tag halperlerin ilgili yönlendirmeyi yapabilmesi için önemli
    [Area("Admin")]   
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
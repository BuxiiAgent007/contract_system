using Microsoft.AspNetCore.Mvc;

namespace contract_system.Controllers
{
    public class DashboardController : Controller
    {
        public IActionResult Index() => View();
    }
}

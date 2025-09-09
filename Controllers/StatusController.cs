using Microsoft.AspNetCore.Mvc;

namespace contract_system.Controllers
{
    public class StatusController : Controller
    {
        public IActionResult Index() => View();
    }
}

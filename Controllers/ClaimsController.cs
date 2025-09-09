using Microsoft.AspNetCore.Mvc;

namespace contract_system.Controllers
{
    public class ClaimsController : Controller
    {
        public IActionResult Index() => View();
    }
}

using Microsoft.AspNetCore.Mvc;

namespace contract_system.Controllers
{
    public class AccountController : Controller
    {
        public IActionResult Register() => View();
        public IActionResult Login() => View();
    }
}

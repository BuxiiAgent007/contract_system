using System.Diagnostics;
using contract_system.Models;
using Microsoft.AspNetCore.Mvc;

namespace contract_system.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index() => View();
    }
}

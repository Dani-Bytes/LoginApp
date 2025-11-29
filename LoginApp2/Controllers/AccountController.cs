using Microsoft.AspNetCore.Mvc;
using LoginApp2.Data;
using System.Linq;

namespace LoginApp2.Controllers
{

    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string username, string password)
        {
            var user = _context.Users.SingleOrDefault(u => u.Username == username && u.Password == password);
            if (user != null)
            {
                return RedirectToAction("Welcome");
            }
            ViewBag.Message = "Invalid credentials";
            return View();
        }

        public IActionResult Welcome()
        {
            return View();
        }
    }

}

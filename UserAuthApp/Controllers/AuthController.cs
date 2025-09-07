using Microsoft.AspNetCore.Mvc;
using UserAuthApp.Models;    
using UserAuthApp.Data;      
using System.Linq;

namespace UserAuthApp.Controllers
{
    public class AuthController : Controller
    {
        private readonly AppDbContext _context;

        public AuthController(AppDbContext context)
        {
            _context = context;
        }

        // GET: /Auth/Register
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        // POST: /Auth/Register
        [HttpPost]
        public IActionResult Register(User user)
        {
            if (ModelState.IsValid)
            {
                bool exists = _context.Users.Any(u => u.Username == user.Username || u.Email == user.Email);
                if (exists)
                {
                    ModelState.AddModelError("", "Username or Email already exists.");
                    return View(user);
                }

                _context.Users.Add(user);
                _context.SaveChanges();

                TempData["Success"] = "Registration successful. You can now log in.";
                return RedirectToAction("Login");
            }
            return View(user);
        }

        // GET: /Auth/Login
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        // POST: /Auth/Login
        [HttpPost]
        public IActionResult Login(string username, string password)
        {
            Console.WriteLine($"Login Attempt: {username}, {password}");

            var user = _context.Users.FirstOrDefault(u => u.Username == username && u.Password == password);

            if (user != null)
            {
                Console.WriteLine("User found. Redirecting to dashboard.");

                HttpContext.Session.SetInt32("UserId", user.Id);
                HttpContext.Session.SetString("Username", user.Username);

                return RedirectToAction("Index", "Dashboard");
            }

            Console.WriteLine("Invalid login attempt.");
            ViewBag.Error = "Invalid username or password.";
            return View();
        }


    }
}

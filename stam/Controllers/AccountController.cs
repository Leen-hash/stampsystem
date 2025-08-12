using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using s.Models;
using stamps_system.Data;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using s.Models;
using stamps_system.Data;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace s.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }

        
        [HttpGet]
        public IActionResult Login() => View();

        [HttpPost]
        public async Task<IActionResult> Login(string username, string password)
        {
            var user = _context.Users.FirstOrDefault(u => u.Username == username && u.Password == password);

            if (user == null)
            {
                ViewBag.Error = "user name or password is uncorrect.";
                return View();
            }

            if (user.Status == "Pending")
            {
                ViewBag.Error = "your requsest dsnt aproved from HR.";
                return View();
            }

            if (user.Status == "Rejected")
            {
                ViewBag.Error = $"your rwqest is rejected reason.: {user.RejectionReason}";
                return View();
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Role, user.Role)
            };

            var identity = new ClaimsIdentity(claims, "MyCookieAuth");
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync("MyCookieAuth", principal);

            return RedirectToAction("Dashboard", "Home"); //  page after log in
        }

        
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync("MyCookieAuth");
            return RedirectToAction("Login");
        }

        public IActionResult AccessDenied()
        {
            return View();
        }

        
        [HttpGet]
        public IActionResult Register()
        {
            var departments = _context.Departments.ToList();
            ViewBag.Departments = departments;
            return View();
        }

        
        [HttpPost]
        public IActionResult Register(ApplicationUser user)
        {
            if (ModelState.IsValid)
            {
                user.Status = "Pending";
                _context.Users.Add(user);
                _context.SaveChanges();
                ViewBag.Message = "done to sendyour eqest waiting  HR.";
                return RedirectToAction("Login");
            }

            return View(user);
        }


        public IActionResult MyStatus()
        {
            var username = User.Identity.Name;
            var user = _context.Users.FirstOrDefault(u => u.Username == username);

            if (user == null)
                return RedirectToAction("Login");

            return View(user);
        }


    }
}
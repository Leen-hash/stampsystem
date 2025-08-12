using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using stamps_system.Data;

using stamps_system.Data;
using s.Models;
using stamps_system.Data;
using System.Linq;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization;

namespace s.Controllers
{
    [Authorize(Roles = "HR")]
    public class UserRequestsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public UserRequestsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var pendingUsers = _context.Users.Where(u => u.Status == "Pending").ToList();
          
            return View(pendingUsers);
        }

        [HttpPost]
        public IActionResult Approve(int id, string role)
        {
            var user = _context.Users.Find(id);
            if (user != null)
            {
                user.Status = "Approved";
                user.Role = role;
              //  user.Unit = unit;
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Reject(int id, string reason)
        {
            var user = _context.Users.Find(id);
            if (user != null)
            {
                user.Status = "Rejected";
                user.RejectionReason = reason;
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }
       
    }
}
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using s.Models;
using stamps_system.Data;
using System;
using System.Linq;

namespace s.Controllers
{
    public class StampRequestsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public StampRequestsController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(StampRequest request)
        {
            var currentUser = _context.Users.FirstOrDefault(u => u.Username == User.Identity.Name);

            if (currentUser == null)
            {
                return RedirectToAction("Login", "Account");
            }

            request.SubmittedBy = currentUser.Username;
            request.SubmittedAt = DateTime.Now;
            request.ReferenceNumber = Guid.NewGuid().ToString().Substring(0, 8);

            // هنا نعالج الحالة بشكل مختلف حسب الدور
            if (currentUser.Role == "DepartmentManager")
            {
                // طلب مدير الإدارة يبدأ مباشرة في الانتظار للموارد البشرية
                request.Status = "Waiting for HR Execution";
                request.TargetApprover = _context.Users.FirstOrDefault(u => u.Role == "HR")?.Username;
            }
            else
            {
                // طلب الموظفين ينتظر موافقة مدير الإدارة أولاً
                request.Status = "waiting approve";

                var departmentManager = _context.Users.FirstOrDefault(
                    u => u.Role == "DepartmentManager" && u.Department == currentUser.Department);

                request.TargetApprover = departmentManager?.Username ?? _context.Users.FirstOrDefault(u => u.Role == "HR")?.Username;
            }

            _context.StampRequests.Add(request);
            _context.SaveChanges();

            ViewBag.Message = $"your requst don.request number: {request.ReferenceNumber}";
            return View();
        }

        // عرض الطلبات التي تنتظر موافقة مدير الإدارة
        [Authorize(Roles = "DepartmentManager")]
        public IActionResult PendingApprovals()
        {
            var currentUser = _context.Users.FirstOrDefault(u => u.Username == User.Identity.Name);

            if (currentUser == null) return RedirectToAction("Login", "Account");

            var pendingRequests = _context.StampRequests
                .Where(r => r.TargetApprover == currentUser.Username && r.Status == "waiting approve")
                .ToList();

            return View(pendingRequests);
        }

        
        [Authorize(Roles = "DepartmentManager")]
        public IActionResult Approve(int id)
        {
            var request = _context.StampRequests.FirstOrDefault(r => r.Id == id);
            if (request == null) return NotFound();
            return View(request);
        }

        // تنفيذ قرار الموافقة أو الرفض
        [Authorize(Roles = "DepartmentManager")]
        [HttpPost]
        public IActionResult ApproveOrReject(int requestId, string decision, string comment)
        {
            var request = _context.StampRequests.FirstOrDefault(r => r.Id == requestId);
            var currentUser = _context.Users.FirstOrDefault(u => u.Username == User.Identity.Name);

            if (request == null || currentUser == null) return NotFound();

            if (decision == "approve")
            {
                // إذا مقدم الطلب هو مدير الإدارة نفسه، نرسل الطلب مباشرة للموارد البشرية
                if (request.SubmittedBy == currentUser.Username)
                {
                    request.Status = "Waiting for HR Execution";
                    request.TargetApprover = _context.Users.FirstOrDefault(u => u.Role == "HR")?.Username;
                }
                else
                {
                    // طلب مقدم من موظف ينتقل للموارد البشرية بعد موافقة مدير الإدارة
                    request.Status = "Waiting for HR Execution";
                    request.TargetApprover = _context.Users.FirstOrDefault(u => u.Role == "HR")?.Username;
                }
            }
            else if (decision == "reject")
            {
                request.Status = "Rejected";

                
            }

            request.Comments = comment;
            _context.SaveChanges();

            return RedirectToAction("PendingApprovals");
        }

        // تنفيذ طلبات الموارد البشرية
        [Authorize(Roles = "HR")]
        public IActionResult RequestsToExecute()
        {
            var requests = _context.StampRequests
                .Where(r => r.Status == "Waiting for HR Execution"
                         || r.Status == "In Progress"
                         || r.Status == "Ready for receipt")
                .ToList();

            return View(requests);
        }

        [Authorize(Roles = "HR")]
        [HttpPost]
        [Authorize(Roles = "HR")]
        [HttpPost]
        public IActionResult UpdateStatus(int id, string newStatus)
        {
            var request = _context.StampRequests.FirstOrDefault(r => r.Id == id);
            if (request == null) return NotFound();

            request.Status = newStatus;

            _context.SaveChanges();
            return RedirectToAction("RequestsToExecute");
        }


        //
        [Authorize]
        public IActionResult MyRequests()
        {
            var currentUser = _context.Users.FirstOrDefault(u => u.Username == User.Identity.Name);

            if (currentUser == null) return RedirectToAction("Login", "Account");

            var requests = _context.StampRequests
                .Where(r => r.SubmittedBy == currentUser.Username)
                .ToList();

            return View(requests);
        }

        [Authorize]
        public IActionResult RequestDetails(int id)
        {
            var request = _context.StampRequests.FirstOrDefault(r => r.Id == id);
            if (request == null) return NotFound();

            return View(request);
        }

       
    }
}

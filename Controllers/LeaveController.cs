using System;
using System.Linq;
using System.Threading.Tasks;
using EmployeeManagementSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagementSystem.Controllers
{
    [Authorize]
    public class LeaveController : Controller
    {
        private readonly ApplicationDbContext _context;

        public LeaveController(ApplicationDbContext context)
        {
            _context = context;
        }

        [Authorize(Roles = "Admin,HR Manager")]
        public async Task<IActionResult> Index()
        {
            var leaves = await _context.LeaveRequests
                .Include(l => l.Employee)
                .Include(l => l.ApprovedByEmployee)
                .OrderByDescending(l => l.AppliedOn)
                .ToListAsync();

            return View(leaves);
        }

        public IActionResult Apply()
        {
            return View(new LeaveRequest { FromDate = DateTime.Today, ToDate = DateTime.Today, LeaveType = "Casual" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Apply([Bind("LeaveType,FromDate,ToDate,Reason")] LeaveRequest leaveRequest)
        {
            if (leaveRequest.ToDate < leaveRequest.FromDate)
            {
                ModelState.AddModelError("ToDate", "To date cannot be earlier than from date.");
            }

            leaveRequest.TotalDays = CountBusinessDays(leaveRequest.FromDate, leaveRequest.ToDate);
            if (leaveRequest.TotalDays < 1)
            {
                ModelState.AddModelError("TotalDays", "Leave request must include at least one working day.");
            }

            if (ModelState.IsValid)
            {
                using (var transaction = _context.Database.BeginTransaction())
                {
                    leaveRequest.EmpId = GetCurrentEmployeeId();
                    leaveRequest.Status = "Pending";
                    _context.Add(leaveRequest);
                    await _context.SaveChangesAsync();
                    transaction.Commit();
                }

                TempData["Message"] = "Leave request submitted.";
                return RedirectToAction(nameof(MyLeaves));
            }

            return View(leaveRequest);
        }

        [Authorize(Roles = "Admin,HR Manager")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Approve(int id)
        {
            return await ChangeStatus(id, "Approved");
        }

        [Authorize(Roles = "Admin,HR Manager")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reject(int id)
        {
            return await ChangeStatus(id, "Rejected");
        }

        public async Task<IActionResult> MyLeaves()
        {
            var empId = GetCurrentEmployeeId();
            var leaves = await _context.LeaveRequests
                .Include(l => l.ApprovedByEmployee)
                .Where(l => l.EmpId == empId)
                .OrderByDescending(l => l.AppliedOn)
                .ToListAsync();

            ViewData["SickBalance"] = 12 - leaves.Where(l => l.LeaveType == "Sick" && l.Status == "Approved").Sum(l => l.TotalDays);
            ViewData["CasualBalance"] = 12 - leaves.Where(l => l.LeaveType == "Casual" && l.Status == "Approved").Sum(l => l.TotalDays);
            ViewData["EarnedBalance"] = 15 - leaves.Where(l => l.LeaveType == "Earned" && l.Status == "Approved").Sum(l => l.TotalDays);

            return View(leaves);
        }

        private async Task<IActionResult> ChangeStatus(int id, string status)
        {
            using (var transaction = _context.Database.BeginTransaction())
            {
                var leave = await _context.LeaveRequests.FindAsync(id);
                if (leave == null)
                {
                    return NotFound();
                }

                leave.Status = status;
                leave.ApprovedBy = GetCurrentEmployeeId();
                await _context.SaveChangesAsync();
                transaction.Commit();
            }

            TempData["Message"] = "Leave request " + status.ToLowerInvariant() + ".";
            return RedirectToAction(nameof(Index));
        }

        private int GetCurrentEmployeeId()
        {
            var claim = User.FindFirst("EmpId");
            return claim == null ? 0 : int.Parse(claim.Value);
        }

        private static int CountBusinessDays(DateTime fromDate, DateTime toDate)
        {
            var days = 0;
            for (var date = fromDate.Date; date <= toDate.Date; date = date.AddDays(1))
            {
                if (date.DayOfWeek != DayOfWeek.Saturday && date.DayOfWeek != DayOfWeek.Sunday)
                {
                    days++;
                }
            }

            return days;
        }
    }
}

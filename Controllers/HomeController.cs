using System;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using EmployeeManagementSystem.Models;
using EmployeeManagementSystem.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagementSystem.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var today = DateTime.Today;
            var dashboard = new DashboardViewModel
            {
                TotalEmployees = await _context.Employees.CountAsync(),
                ActiveEmployees = await _context.Employees.CountAsync(e => e.Status == "Active"),
                DepartmentCount = await _context.Departments.CountAsync(),
                PendingLeaveRequests = await _context.LeaveRequests.CountAsync(l => l.Status == "Pending"),
                RecentPendingLeaves = await _context.LeaveRequests
                    .Include(l => l.Employee)
                    .Where(l => l.Status == "Pending")
                    .OrderByDescending(l => l.AppliedOn)
                    .Take(5)
                    .ToListAsync(),
                TodayAttendance = await _context.Attendances
                    .Include(a => a.Employee)
                    .Where(a => a.AttendanceDate == today)
                    .OrderBy(a => a.Employee.FirstName)
                    .Take(10)
                    .ToListAsync()
            };

            return View(dashboard);
        }

        [AllowAnonymous]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current != null ? Activity.Current.Id : HttpContext.TraceIdentifier });
        }
    }
}

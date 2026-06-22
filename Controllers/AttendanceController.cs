using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EmployeeManagementSystem.Models;
using EmployeeManagementSystem.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagementSystem.Controllers
{
    [Authorize]
    public class AttendanceController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AttendanceController(ApplicationDbContext context)
        {
            _context = context;
        }

        [Authorize(Roles = "Admin,HR Manager")]
        public async Task<IActionResult> Index(DateTime? fromDate, DateTime? toDate)
        {
            var start = fromDate ?? DateTime.Today;
            var end = toDate ?? DateTime.Today;

            ViewData["FromDate"] = start.ToString("yyyy-MM-dd");
            ViewData["ToDate"] = end.ToString("yyyy-MM-dd");
            PopulateEmployees();

            var records = await _context.Attendances
                .Include(a => a.Employee)
                .Where(a => a.AttendanceDate >= start && a.AttendanceDate <= end)
                .OrderByDescending(a => a.AttendanceDate)
                .ThenBy(a => a.Employee.FirstName)
                .ToListAsync();

            return View(records);
        }

        [Authorize(Roles = "Admin,HR Manager")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Mark([Bind("EmpId,AttendanceDate,CheckIn,CheckOut,Status,Remarks")] Attendance attendance)
        {
            if (ModelState.IsValid)
            {
                using (var transaction = _context.Database.BeginTransaction())
                {
                    var existing = await _context.Attendances.FirstOrDefaultAsync(a => a.EmpId == attendance.EmpId && a.AttendanceDate == attendance.AttendanceDate);
                    if (existing == null)
                    {
                        _context.Attendances.Add(attendance);
                    }
                    else
                    {
                        existing.CheckIn = attendance.CheckIn;
                        existing.CheckOut = attendance.CheckOut;
                        existing.Status = attendance.Status;
                        existing.Remarks = attendance.Remarks;
                    }

                    await _context.SaveChangesAsync();
                    transaction.Commit();
                }
            }

            return RedirectToAction(nameof(Index), new { fromDate = attendance.AttendanceDate, toDate = attendance.AttendanceDate });
        }

        public async Task<IActionResult> MyAttendance()
        {
            var empId = GetCurrentEmployeeId();
            var records = await _context.Attendances
                .Where(a => a.EmpId == empId)
                .OrderByDescending(a => a.AttendanceDate)
                .Take(25)
                .ToListAsync();

            return View("My", records);
        }

        public async Task<IActionResult> MonthlySummary(int? year, int? month)
        {
            var targetYear = year ?? DateTime.Today.Year;
            var targetMonth = month ?? DateTime.Today.Month;
            var start = new DateTime(targetYear, targetMonth, 1);
            var end = start.AddMonths(1).AddDays(-1);

            var query = _context.Attendances
                .Include(a => a.Employee)
                .Where(a => a.AttendanceDate >= start && a.AttendanceDate <= end);

            if (User.IsInRole("Employee"))
            {
                var empId = GetCurrentEmployeeId();
                query = query.Where(a => a.EmpId == empId);
            }

            var records = await query.ToListAsync();
            var summary = records
                .GroupBy(a => new { a.EmpId, a.Employee.FullName })
                .Select(g => new AttendanceSummaryViewModel
                {
                    EmpId = g.Key.EmpId,
                    EmployeeName = g.Key.FullName,
                    Year = targetYear,
                    Month = targetMonth,
                    PresentDays = g.Count(a => a.Status == "Present"),
                    AbsentDays = g.Count(a => a.Status == "Absent"),
                    HalfDays = g.Count(a => a.Status == "Half-Day"),
                    LeaveDays = g.Count(a => a.Status == "Leave")
                })
                .OrderBy(s => s.EmployeeName)
                .ToList();

            return View(summary);
        }

        private int GetCurrentEmployeeId()
        {
            var claim = User.FindFirst("EmpId");
            return claim == null ? 0 : int.Parse(claim.Value);
        }

        private void PopulateEmployees()
        {
            ViewData["EmpId"] = new SelectList(_context.Employees.Where(e => e.Status == "Active").OrderBy(e => e.FirstName), "EmpId", "FullName");
        }
    }
}

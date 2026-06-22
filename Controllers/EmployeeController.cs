using System;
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
    [Authorize(Roles = "Admin,HR Manager")]
    public class EmployeeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private const int PageSize = 25;

        public EmployeeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string searchString, string sortOrder, int pageNumber = 1)
        {
            ViewData["NameSortParm"] = string.IsNullOrEmpty(sortOrder) ? "name_desc" : "";
            ViewData["DeptSortParm"] = sortOrder == "dept" ? "dept_desc" : "dept";

            var employees = _context.Employees
                .Include(e => e.Department)
                .Include(e => e.Designation)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchString))
            {
                employees = employees.Where(e =>
                    e.FirstName.Contains(searchString) ||
                    e.LastName.Contains(searchString) ||
                    e.Email.Contains(searchString));
            }

            switch (sortOrder)
            {
                case "name_desc":
                    employees = employees.OrderByDescending(e => e.FirstName).ThenByDescending(e => e.LastName);
                    break;
                case "dept":
                    employees = employees.OrderBy(e => e.Department.DeptName);
                    break;
                case "dept_desc":
                    employees = employees.OrderByDescending(e => e.Department.DeptName);
                    break;
                default:
                    employees = employees.OrderBy(e => e.FirstName).ThenBy(e => e.LastName);
                    break;
            }

            var count = await employees.CountAsync();
            var model = new EmployeeIndexViewModel
            {
                Employees = await employees.Skip((pageNumber - 1) * PageSize).Take(PageSize).ToListAsync(),
                SearchString = searchString,
                SortOrder = sortOrder,
                PageNumber = pageNumber,
                TotalPages = (int)Math.Ceiling(count / (double)PageSize)
            };

            return View(model);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var employee = await _context.Employees
                .Include(e => e.Department)
                .Include(e => e.Designation)
                .FirstOrDefaultAsync(e => e.EmpId == id.Value);

            if (employee == null)
            {
                return NotFound();
            }

            return View(employee);
        }

        public IActionResult Create()
        {
            PopulateLists();
            return View(new Employee { DateOfBirth = DateTime.Today.AddYears(-21), DateOfJoining = DateTime.Today, Status = "Active" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("FirstName,LastName,Email,Phone,DateOfBirth,DateOfJoining,Gender,Address,DeptId,DesigId,Salary,Status")] Employee employee)
        {
            if (ModelState.IsValid)
            {
                using (var transaction = _context.Database.BeginTransaction())
                {
                    _context.Add(employee);
                    await _context.SaveChangesAsync();
                    transaction.Commit();
                }

                return RedirectToAction(nameof(Index));
            }

            PopulateLists(employee.DeptId, employee.DesigId);
            return View(employee);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var employee = await _context.Employees.FindAsync(id.Value);
            if (employee == null)
            {
                return NotFound();
            }

            PopulateLists(employee.DeptId, employee.DesigId);
            return View(employee);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("EmpId,FirstName,LastName,Email,Phone,DateOfBirth,DateOfJoining,Gender,Address,DeptId,DesigId,Salary,Status,CreatedAt")] Employee employee)
        {
            if (id != employee.EmpId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    using (var transaction = _context.Database.BeginTransaction())
                    {
                        employee.UpdatedAt = DateTime.Now;
                        _context.Update(employee);
                        _context.Entry(employee).Property(e => e.CreatedAt).IsModified = false;
                        await _context.SaveChangesAsync();
                        transaction.Commit();
                    }
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await _context.Employees.AnyAsync(e => e.EmpId == employee.EmpId))
                    {
                        return NotFound();
                    }

                    throw;
                }

                return RedirectToAction(nameof(Index));
            }

            PopulateLists(employee.DeptId, employee.DesigId);
            return View(employee);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var employee = await _context.Employees
                .Include(e => e.Department)
                .Include(e => e.Designation)
                .FirstOrDefaultAsync(e => e.EmpId == id.Value);

            if (employee == null)
            {
                return NotFound();
            }

            return View(employee);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null)
            {
                return NotFound();
            }

            using (var transaction = _context.Database.BeginTransaction())
            {
                employee.Status = "Inactive";
                employee.UpdatedAt = DateTime.Now;
                await _context.SaveChangesAsync();
                transaction.Commit();
            }

            return RedirectToAction(nameof(Index));
        }

        private void PopulateLists(int? departmentId = null, int? designationId = null)
        {
            ViewData["DeptId"] = new SelectList(_context.Departments.OrderBy(d => d.DeptName), "DeptId", "DeptName", departmentId);
            ViewData["DesigId"] = new SelectList(_context.Designations.OrderBy(d => d.DesigName), "DesigId", "DesigName", designationId);
        }
    }
}

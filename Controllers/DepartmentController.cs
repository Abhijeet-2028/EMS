using System.Linq;
using System.Threading.Tasks;
using EmployeeManagementSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagementSystem.Controllers
{
    [Authorize(Roles = "Admin")]
    public class DepartmentController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DepartmentController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _context.Departments.Include(d => d.Head).OrderBy(d => d.DeptName).ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var department = await _context.Departments.Include(d => d.Head).FirstOrDefaultAsync(d => d.DeptId == id.Value);
            if (department == null)
            {
                return NotFound();
            }

            return View(department);
        }

        public IActionResult Create()
        {
            PopulateEmployees();
            return View(new Department());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("DeptName,DeptHead")] Department department)
        {
            if (ModelState.IsValid)
            {
                using (var transaction = _context.Database.BeginTransaction())
                {
                    _context.Add(department);
                    await _context.SaveChangesAsync();
                    transaction.Commit();
                }

                return RedirectToAction(nameof(Index));
            }

            PopulateEmployees(department.DeptHead);
            return View(department);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var department = await _context.Departments.FindAsync(id.Value);
            if (department == null)
            {
                return NotFound();
            }

            PopulateEmployees(department.DeptHead);
            return View(department);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("DeptId,DeptName,DeptHead,CreatedAt")] Department department)
        {
            if (id != department.DeptId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                using (var transaction = _context.Database.BeginTransaction())
                {
                    _context.Update(department);
                    _context.Entry(department).Property(d => d.CreatedAt).IsModified = false;
                    await _context.SaveChangesAsync();
                    transaction.Commit();
                }

                return RedirectToAction(nameof(Index));
            }

            PopulateEmployees(department.DeptHead);
            return View(department);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var department = await _context.Departments.Include(d => d.Head).FirstOrDefaultAsync(d => d.DeptId == id.Value);
            if (department == null)
            {
                return NotFound();
            }

            return View(department);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (await _context.Employees.AnyAsync(e => e.DeptId == id && e.Status == "Active"))
            {
                ModelState.AddModelError(string.Empty, "Department cannot be deleted while active employees are assigned.");
                var department = await _context.Departments.Include(d => d.Head).FirstOrDefaultAsync(d => d.DeptId == id);
                return View(department);
            }

            using (var transaction = _context.Database.BeginTransaction())
            {
                var department = await _context.Departments.FindAsync(id);
                if (department != null)
                {
                    _context.Departments.Remove(department);
                    await _context.SaveChangesAsync();
                }
                transaction.Commit();
            }

            return RedirectToAction(nameof(Index));
        }

        private void PopulateEmployees(int? selectedId = null)
        {
            ViewData["DeptHead"] = new SelectList(_context.Employees.Where(e => e.Status == "Active").OrderBy(e => e.FirstName), "EmpId", "FullName", selectedId);
        }
    }
}

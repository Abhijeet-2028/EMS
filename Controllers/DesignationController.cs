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
    public class DesignationController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DesignationController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _context.Designations.Include(d => d.Department).OrderBy(d => d.DesigName).ToListAsync());
        }

        public IActionResult Create()
        {
            PopulateDepartments();
            return View(new Designation());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("DesigName,DeptId")] Designation designation)
        {
            if (ModelState.IsValid)
            {
                using (var transaction = _context.Database.BeginTransaction())
                {
                    _context.Add(designation);
                    await _context.SaveChangesAsync();
                    transaction.Commit();
                }

                return RedirectToAction(nameof(Index));
            }

            PopulateDepartments(designation.DeptId);
            return View(designation);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var designation = await _context.Designations.FindAsync(id.Value);
            if (designation == null)
            {
                return NotFound();
            }

            PopulateDepartments(designation.DeptId);
            return View(designation);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("DesigId,DesigName,DeptId,CreatedAt")] Designation designation)
        {
            if (id != designation.DesigId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                using (var transaction = _context.Database.BeginTransaction())
                {
                    _context.Update(designation);
                    _context.Entry(designation).Property(d => d.CreatedAt).IsModified = false;
                    await _context.SaveChangesAsync();
                    transaction.Commit();
                }

                return RedirectToAction(nameof(Index));
            }

            PopulateDepartments(designation.DeptId);
            return View(designation);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var designation = await _context.Designations.Include(d => d.Department).FirstOrDefaultAsync(d => d.DesigId == id.Value);
            if (designation == null)
            {
                return NotFound();
            }

            return View(designation);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (await _context.Employees.AnyAsync(e => e.DesigId == id && e.Status == "Active"))
            {
                ModelState.AddModelError(string.Empty, "Designation cannot be deleted while active employees are assigned.");
                var designation = await _context.Designations.Include(d => d.Department).FirstOrDefaultAsync(d => d.DesigId == id);
                return View(designation);
            }

            using (var transaction = _context.Database.BeginTransaction())
            {
                var designation = await _context.Designations.FindAsync(id);
                if (designation != null)
                {
                    _context.Designations.Remove(designation);
                    await _context.SaveChangesAsync();
                }
                transaction.Commit();
            }

            return RedirectToAction(nameof(Index));
        }

        private void PopulateDepartments(int? selectedId = null)
        {
            ViewData["DeptId"] = new SelectList(_context.Departments.OrderBy(d => d.DeptName), "DeptId", "DeptName", selectedId);
        }
    }
}

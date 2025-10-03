using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class ProjectsController : Controller
    {
        private readonly ApplicationDbContext _db;
        public ProjectsController(ApplicationDbContext db) => _db = db;

        // GET: /Projects
        public async Task<IActionResult> Index()
        {
            var projects = await _db.Projects
                .AsNoTracking()
                .ToListAsync();
            return View(projects);
        }

        // GET: /Projects/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var project = await _db.Projects
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == id);
            if (project == null) return NotFound();
            return View(project);
        }

        // GET: /Projects/Create
        [HttpGet]
        public IActionResult Create()
        {
            return View(new Project());
        }

        // POST: /Projects/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,Description,Status,StartDate,EndDate")] Project project)
        {
            if (!ModelState.IsValid) return View(project);

            if (project.StartDate.HasValue)
                project.StartDate = DateTime.SpecifyKind(project.StartDate.Value, DateTimeKind.Utc);
            if (project.EndDate.HasValue)
                project.EndDate = DateTime.SpecifyKind(project.EndDate.Value, DateTimeKind.Utc);

            _db.Add(project);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: /Projects/Edit/5
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var project = await _db.Projects.FindAsync(id);
            if (project == null) return NotFound();
            return View(project);
        }

        // POST: /Projects/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Description,Status,StartDate,EndDate")] Project project)
        {
            if (id != project.Id) return BadRequest();
            if (!ModelState.IsValid) return View(project);

            if (project.StartDate.HasValue)
                project.StartDate = DateTime.SpecifyKind(project.StartDate.Value, DateTimeKind.Utc);
            if (project.EndDate.HasValue)
                project.EndDate = DateTime.SpecifyKind(project.EndDate.Value, DateTimeKind.Utc);

            try
            {
                _db.Update(project);
                await _db.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _db.Projects.AnyAsync(p => p.Id == id)) return NotFound();
                else throw;
            }
            return RedirectToAction(nameof(Index));
        }

        // GET: /Projects/Delete/5
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var project = await _db.Projects.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);
            if (project == null) return NotFound();
            return View(project);
        }

        // POST: /Projects/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var project = await _db.Projects.FindAsync(id);
            if (project != null)
            {
                _db.Projects.Remove(project);
                await _db.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}

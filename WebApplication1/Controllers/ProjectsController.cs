using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;     // <-- was YourApp.Data
using WebApplication1.Models;   // <-- add this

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
                .Include(p => p.Tasks)
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == id);

            if (project == null) return NotFound();
            return View(project);
        }

        // GET: /Projects/Create
        [HttpGet]
        public IActionResult Create() => View(new Project());

        // POST: /Projects/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name,Description,Status")] Project project)
        {
            if (!ModelState.IsValid) return View(project);
            _db.Projects.Add(project);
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
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Description,Status")] Project project)
        {
            if (id != project.Id) return BadRequest();
            if (!ModelState.IsValid) return View(project);

            _db.Update(project);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: /Projects/Delete/5
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var project = await _db.Projects
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == id);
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

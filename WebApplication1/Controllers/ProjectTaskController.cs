using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class ProjectTaskController : Controller
    {
        private readonly ApplicationDbContext _context;
        public ProjectTaskController(ApplicationDbContext context) => _context = context;

        // /ProjectTask/Index?projectId=#
        public async Task<IActionResult> Index(int projectId)
        {
            var tasks = await _context.ProjectTasks
                .Where(t => t.ProjectId == projectId)
                .Include(t => t.Project)
                .ToListAsync();
            ViewBag.ProjectId = projectId;
            return View(tasks);
        }

        public async Task<IActionResult> Details(int id)
        {
            var task = await _context.ProjectTasks.Include(t => t.Project)
                .FirstOrDefaultAsync(t => t.ProjectTaskId == id);
            return task == null ? NotFound() : View(task);
        }

        public IActionResult Create(int projectId) => View(new ProjectTask { ProjectId = projectId });

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProjectTask task)
        {
            if (!ModelState.IsValid) return View(task);
            _context.Add(task);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index), new { projectId = task.ProjectId });
        }

        public async Task<IActionResult> Edit(int id)
        {
            var task = await _context.ProjectTasks.FindAsync(id);
            return task == null ? NotFound() : View(task);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ProjectTask task)
        {
            if (id != task.ProjectTaskId) return BadRequest();
            if (!ModelState.IsValid) return View(task);

            _context.Update(task);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index), new { projectId = task.ProjectId });
        }

        public async Task<IActionResult> Delete(int id)
        {
            var task = await _context.ProjectTasks.Include(t => t.Project)
                .FirstOrDefaultAsync(t => t.ProjectTaskId == id);
            return task == null ? NotFound() : View(task);
        }

        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var task = await _context.ProjectTasks.FindAsync(id);
            if (task == null) return NotFound();
            var projectId = task.ProjectId;
            _context.ProjectTasks.Remove(task);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index), new { projectId });
        }
    }
}

using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;
using System.Collections.Generic;
using System.Linq;

namespace WebApplication1.Controllers
{
    public class ProjectsController : Controller
    {
        private static readonly List<Project> _projects = new()
        {
            new Project { Id = 1, Name = "Sample Project", Description = "Test project", Status = "Active" }
        };

        public IActionResult Index()
        {
            return View(_projects);
        }

        public IActionResult Details(int id)
        {
            var proj = _projects.FirstOrDefault(p => p.Id == id);
            if (proj == null) return NotFound();
            return View(proj);
        }

        public IActionResult Create()
        {
            return View(new Project());
        }

        [HttpPost]
        public IActionResult Create(Project p)
        {
            p.Id = _projects.Max(x => x.Id) + 1;
            _projects.Add(p);
            return RedirectToAction("Index");
        }
    }
}
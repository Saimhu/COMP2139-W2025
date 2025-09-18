using Microsoft.EntityFrameworkCore;
using WebApplication1.Models;  // << change to your project namespace

namespace WebApplication1.Data      // << change to your project namespace
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Project> Projects { get; set; }
        public DbSet<TaskItem> Tasks { get; set; }
    }
}
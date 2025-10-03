using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class ProjectTask
    {
        [Key] public int ProjectTaskId { get; set; }

        [Required, StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [StringLength(2000)]
        public string? Description { get; set; }

        // FK to Project (Project.Id)
        public int ProjectId { get; set; }
        public Project? Project { get; set; }
    }
}
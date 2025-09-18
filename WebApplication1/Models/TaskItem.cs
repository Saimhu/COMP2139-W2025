using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models
{
    public class TaskItem
    {
        public int Id { get; set; }

        [Required, StringLength(120)]
        public string Title { get; set; }

        public bool IsDone { get; set; }
        public DateTime? DueDate { get; set; }

        [ForeignKey(nameof(Project))]
        public int ProjectId { get; set; }
        public Project Project { get; set; }
    }
}
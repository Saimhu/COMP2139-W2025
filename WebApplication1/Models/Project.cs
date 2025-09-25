using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class Project
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Name { get; set; }

        [StringLength(500)]
        public string Description { get; set; }

        [StringLength(50)]
        public string Status { get; set; }   // <-- add this

        public ICollection<TaskItem> Tasks { get; set; } = new List<TaskItem>();
        
            public DateTime? StartDate { get; set; }        // Start date
            public DateTime? EndDate { get; set; }          // End date
        }
    


}
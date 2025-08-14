using EmployeeProjectTracker.Api.Models;
using Microsoft.EntityFrameworkCore.SqlServer;
using System.ComponentModel.DataAnnotations;

namespace EmployeeProjectTrackerCFAPI.Models
{
    public class Project
    {
        [Key]
        public int ProjectId { get; set; }

        [Required]
        [StringLength(10)]
        public string ProjectCode { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string ProjectName { get; set; } = string.Empty;

        [Required]
        public DateTime? StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        [Required]
        public decimal Budget { get; set; }

        // Navigation Property
        public List<Employee> Employees { get; set; } = new();
    }
}

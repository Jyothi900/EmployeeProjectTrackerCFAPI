using EmployeeProjectTrackerCFAPI.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeeProjectTracker.Api.Models
    {
        public class Employee
        {
            [Key]
            public int EmployeeId { get; set; }

            [Required]
            [StringLength(8)]
            public string EmployeeCode { get; set; } = string.Empty;

            [Required]
            [StringLength(150)]
            public string FullName { get; set; } = string.Empty;

            [Required]
            [EmailAddress]
            public string Email { get; set; } = string.Empty;

            [Required]
            [StringLength(50)]
            public string Designation { get; set; } = string.Empty;

            [Required]
            public decimal Salary { get; set; }

            // Foreign Key
            [ForeignKey("Project")]
            public int ProjectId { get; set; }

            // Navigation Property
            public Project? Project { get; set; }
        }
    }



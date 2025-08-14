using EmployeeProjectTracker.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeProjectTrackerCFAPI.Models
{
    
        public class ProjectContext : DbContext
        {
            public ProjectContext(DbContextOptions<ProjectContext> options) : base(options) { }

            public DbSet<Project> Projects { get; set; }
            public DbSet<Employee> Employees { get; set; }

            protected override void OnModelCreating(ModelBuilder modelBuilder)
            {

                modelBuilder.Entity<Project>()
                    .HasIndex(p => p.ProjectCode)
                    .IsUnique();


                modelBuilder.Entity<Employee>()
                    .HasIndex(e => e.EmployeeCode)
                    .IsUnique();

                modelBuilder.Entity<Employee>()
                    .HasIndex(e => e.Email)
                    .IsUnique();


                modelBuilder.Entity<Project>()
                    .HasMany(p => p.Employees)
                    .WithOne(e => e.Project)
                    .HasForeignKey(e => e.ProjectId)
                    .OnDelete(DeleteBehavior.Cascade);


                modelBuilder.Entity<Project>()
                    .Property(p => p.Budget)
                    .HasPrecision(18, 2);

                modelBuilder.Entity<Employee>()
                    .Property(e => e.Salary)
                    .HasPrecision(18, 2);

                modelBuilder.Entity<Project>().HasData(
                    new Project
                    {
                        ProjectId = 1,
                        ProjectCode = "PO1",
                        ProjectName = "FitTrack",
                        StartDate = new DateTime(2025, 11, 8),
                        EndDate = null,
                        Budget = 120000
                    },
                    new Project
                    {
                        ProjectId = 2,
                        ProjectCode = "PO2",
                        ProjectName = "MealMeat",
                        StartDate = new DateTime(2023, 2, 1),
                        EndDate = null,
                        Budget = 150000
                    }
                );

                modelBuilder.Entity<Employee>().HasData(
                    new Employee
                    {
                        EmployeeId = 1,
                        EmployeeCode = "EMP1",
                        FullName = "Jyothi",
                        Email = "Jyothi@gmail.com",
                        Designation = "Software Engineer",
                        Salary = 140000,
                        ProjectId = 1
                    },
                    new Employee
                    {
                        EmployeeId = 2,
                        EmployeeCode = "EMP2",
                        FullName = "Eniya",
                        Email = "Eniya@gmail.com",
                        Designation = "Backend Developer",
                        Salary = 65000,
                        ProjectId = 1
                    },
                    new Employee
                    {
                        EmployeeId = 3,
                        EmployeeCode = "EMP3",
                        FullName = "Mounika",
                        Email = "Mounika@gmail.com",
                        Designation = "Frontend Developer",
                        Salary = 590000,
                        ProjectId = 2
                    }
                );
            }
        }
    
}


     

using Microsoft.EntityFrameworkCore;
using StudentRecordsMVC.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
namespace StudentRecordsMVC.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Student> Students { get; set; } = null!;
        public DbSet<Course> Courses { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Course>().HasData(
                new Course { Id = 1, CourseName = "Applications Development" },
                new Course { Id = 2, CourseName = "Software Development" },
                new Course { Id = 3, CourseName = "Networking" },
                new Course { Id = 4, CourseName = "Business Analysis" }
            );
        }
    }
}
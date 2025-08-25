using C44_G00_EF03.Database.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C44_G00_EF03
{
    internal class School:DbContext
    {
        public DbSet<Student> Students => Set<Student>();
        public DbSet<Instructor> Instructors => Set<Instructor>();
        public DbSet<Department> Departments => Set<Department>();
        public DbSet<Topic> Topic => Set<Topic>();
        public DbSet<Course> Courses => Set<Course>();
        public DbSet<Stud_Course> StudCourses => Set<Stud_Course>();
        public DbSet<Course_Inst> CourseInsts => Set<Course_Inst>();
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.;Database=School;Trusted_Connection=True;TrustServerCertificate=True;");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Topic>()
                .HasIndex(t => t.Name)
                .IsUnique();
            
            ///////////////////////////
            
            modelBuilder.Entity<Course>()
                .HasIndex(c => c.Name)
                .IsUnique();
            
            ///////////////////////////////
           
            modelBuilder.Entity<Department>()
          .HasIndex(d => d.Name)
          .IsUnique();
            modelBuilder.Entity<Department>()
          .HasCheckConstraint("CK_Employee_HiringDate", "HiringDate <= GETDATE()");
        }
    }
}

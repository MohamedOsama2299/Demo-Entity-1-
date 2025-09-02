using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo_Entity_1_.Contexts
{
   
    internal class AppDbContext : DbContext
    {
        public AppDbContext() : base()
        {
            
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("server=.\\SQLEXPRESS03;DataBase=Assignment1;Trusted_Connection=True;TrustServerCertificate=True");
        }
        public DbSet<Entites.Student> Students { get; set; }
        public DbSet<Entites.Course_Inst> Course_Insts { get; set; }
        public DbSet<Entites.Course> Courses { get; set; }
        public DbSet<Entites.Stud_Course> Stud_Courses { get; set; }
        public DbSet<Entites.Topic> Topics { get; set; }
        public DbSet<Entites.Instructor> Instructors { get; set; }
        public DbSet<Entites.Department> Departments { get; set; }
       override protected void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Entites.Stud_Course>().HasKey(sc => new { sc.StudentID, sc.CourseID });
            modelBuilder.Entity<Entites.Course_Inst>().HasKey(ci => new { ci.CourseID, ci.InstructorID });
        }
    }
}

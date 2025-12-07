using Microsoft.EntityFrameworkCore;
using StudentSystem_efcodeFirst.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace StudentSystem_efcodeFirst.Data
{
    internal class ApplicationDbContext : DbContext
    {
        public DbSet<Student> Students { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Resource> Resources { get; set; }
        public DbSet<Homework> Homeworks { get; set; }
        public DbSet<StudentCourse> StudentCourses { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                @"Data Source=localhost;
                  Initial Catalog=StudentSystemEf;
                  Integrated Security=True;
                  Trust Server Certificate=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Student>()
                .Property(e => e.Name)
                .HasMaxLength(100)
                .IsUnicode(true)
                .IsRequired(true);
            modelBuilder.Entity<Student>()
                .Property(e => e.PhoneNumber)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsRequired(false);
            modelBuilder.Entity<Student>()
                .Property(e => e.Birthday)
                .IsRequired(false);

            modelBuilder.Entity<Course>()
                .Property(e => e.Name)
                .HasMaxLength(80)
                .IsUnicode(true);
            modelBuilder.Entity<Course>()
                .Property(e => e.Description)
                .IsUnicode(true)
                .IsRequired(false);
 
            modelBuilder.Entity<Resource>()
                .Property(e => e.Name)
                .HasMaxLength(50)
                .IsUnicode(true);
            modelBuilder.Entity<Resource>()
                .Property(e => e.Url)
                .IsUnicode(false);

            modelBuilder.Entity<Homework>()
                .Property(e => e.Content)
                .IsUnicode(false);

            modelBuilder.Entity<StudentCourse>()
                .HasKey(sc => new { sc.StudentId, sc.CourseId });


        }
    }
}


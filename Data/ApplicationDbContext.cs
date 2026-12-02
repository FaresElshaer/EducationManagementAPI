
using ApiTutorials.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiTutorials.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Course> Courses { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<CourseRegistration> CourseRegistrations { get; set; }
        public DbSet<ApplicationUser> ApplicationUsers { get; set; }
        public DbSet<Teacher> Teachers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<ApplicationUser>(entity =>
            {
                entity.HasKey(u => u.UserId);
                entity.Property(u => u.UserName).IsRequired().HasMaxLength(100);
                entity.Property(u => u.Password).IsRequired().HasMaxLength(100);
                entity.Property(u => u.Email).IsRequired().HasMaxLength(100);
                entity.Property(u => u.Role).IsRequired();
            });

            modelBuilder.Entity<Student>(entity =>
            {
                entity.HasKey(u => u.StudentId);
                entity.Property(u => u.StudentName).IsRequired().HasMaxLength(100);
            });

            modelBuilder.Entity<Course>(entity =>
            {
                entity.HasKey(c => c.CourseId);
                entity.Property(c => c.CourseName).IsRequired().HasMaxLength(100);
            });

            modelBuilder.Entity<CourseRegistration>(entity =>
            {
                entity.HasKey(cr => new { cr.StudentId, cr.CourseId });

                entity.HasOne(cr => cr.Student)
                    .WithMany(s => s.CourseRegistrations)
                    .HasForeignKey(cr => cr.StudentId);

                entity.HasOne(cr => cr.Course)
                    .WithMany(c => c.CourseRegistrations)
                    .HasForeignKey(cr => cr.CourseId);
            });

            modelBuilder.Entity<Teacher>(entity =>
            {
                entity.HasKey(t => t.TeacherId);

                entity.Property(t => t.TeacherName)
                    .IsRequired()
                    .HasMaxLength(50);
            });
        }
    }
}

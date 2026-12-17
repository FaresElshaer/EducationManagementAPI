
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

                entity.Property(u => u.UserName)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(u => u.Password)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(u => u.Email)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(u => u.Role)
                    .IsRequired();
            });

            modelBuilder.Entity<Student>(entity =>
            {
                entity.HasKey(s => s.StudentId);

                entity.Property(s => s.StudentName)
                    .IsRequired()
                    .HasMaxLength(100);
            });

            modelBuilder.Entity<Teacher>(entity =>
            {
                entity.HasKey(t => t.TeacherId);

                entity.Property(t => t.TeacherName)
                    .IsRequired()
                    .HasMaxLength(50);
            });

            modelBuilder.Entity<Course>(entity =>
            {
                entity.HasKey(c => c.CourseId);

                entity.Property(c => c.CourseName)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.HasOne(c => c.Teacher)
                    .WithMany(t => t.Courses)
                    .HasForeignKey(c => c.TeacherId)
                    .IsRequired(false)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<CourseRegistration>(entity =>
            {
                entity.HasKey(cr => cr.CourseRegistrationId);

                entity.HasOne(cr => cr.Student)
                    .WithMany(s => s.CourseRegistrations)
                    .HasForeignKey(cr => cr.StudentId);

                entity.HasOne(cr => cr.Course)
                    .WithMany(c => c.CourseRegistrations)
                    .HasForeignKey(cr => cr.CourseId);

                entity.HasIndex(cr => new
                {
                    cr.StudentId,
                    cr.CourseId
                }).IsUnique();
            });
        }
    }
}
